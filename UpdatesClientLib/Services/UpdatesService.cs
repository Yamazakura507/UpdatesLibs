using IKP.Client.Updates.Interfaces;
using IKP.Client.Updates.Models;
using IKP.Client.Updates.Models.Responses;
using System.Text;

namespace IKP.Client.Updates.Services;

/// <summary>
/// Checks the updates of the client and of its libraries, downloads their packages and prepares the installation.
/// </summary>
public sealed class UpdatesService
{
    private readonly UpdatesApi api;
    private readonly IUpdateStateStore stateStore;
    private readonly UpdateServiceOptions options;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatesService"/> class.
    /// </summary>
    /// <param name="api">The catalogue of the updates.</param>
    /// <param name="stateStore">The storage of the state of the updates.</param>
    /// <param name="options">The options of the updates.</param>
    public UpdatesService(UpdatesApi api, IUpdateStateStore stateStore, UpdateServiceOptions options)
    {
        this.api = api;
        this.stateStore = stateStore;
        this.options = options;

        State = stateStore.Load();
    }

    /// <summary>
    /// Gets the options of the updates.
    /// </summary>
    public UpdateServiceOptions Options => options;

    /// <summary>
    /// Gets the state of the updates of the client.
    /// </summary>
    public ClientUpdateState State { get; private set; }

    /// <summary>
    /// The event that is raised after every check of the updates.
    /// </summary>
    public event EventHandler<UpdateCheckResult>? Checked;

    /// <summary>
    /// Gets a value indicating whether the client waits for the installation of an update.
    /// </summary>
    public bool HasPendingUpdate => !string.IsNullOrWhiteSpace(State.PendingProductCode);

    /// <summary>
    /// Reads the installed version of the product.
    /// </summary>
    /// <param name="productCode">The code of the product.</param>
    /// <returns>The installed version or an empty string.</returns>
    public string GetInstalledVersion(string productCode) => State.GetInstalledVersion(Normalize(productCode));

    /// <summary>
    /// Remembers the version of the product that is installed on the device.
    /// </summary>
    /// <param name="productCode">The code of the product.</param>
    /// <param name="version">The installed version.</param>
    public void RegisterInstalledProduct(string productCode, string version)
    {
        string code = Normalize(productCode);

        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(version)) return;
        if (string.Equals(State.GetInstalledVersion(code), version, StringComparison.OrdinalIgnoreCase)) return;

        State.SetInstalledVersion(code, version);
        stateStore.Save(State);
    }

    /// <summary>
    /// Checks the versions that the server offers for the client and for its libraries.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The products with the state of their versions.</returns>
    public async Task<UpdateCheckResult> CheckAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AvailableUpdateResponse> available = await api.GetAvailableAsync(cancellationToken).ConfigureAwait(false);

        string clientCode = Normalize(options.ClientProductCode);
        AvailableUpdateResponse? clientProduct = available.FirstOrDefault(product =>
            string.Equals(Normalize(product.Code), clientCode, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(product.CategoryCode, options.ClientCategoryCode, StringComparison.OrdinalIgnoreCase));

        HashSet<string> dependencyCodes = (clientProduct?.Libraries ?? [])
            .Select(Normalize)
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        List<UpdateDescriptor> items = new();

        foreach (AvailableUpdateResponse product in available)
        {
            bool isClient = string.Equals(product.CategoryCode, options.ClientCategoryCode, StringComparison.OrdinalIgnoreCase);
            bool isLibrary = string.Equals(product.CategoryCode, options.LibraryCategoryCode, StringComparison.OrdinalIgnoreCase);
            if (!isClient && !isLibrary) continue;

            string code = Normalize(product.Code);
            if (isClient && !string.Equals(code, clientCode, StringComparison.OrdinalIgnoreCase)) continue;
            if (isLibrary && !dependencyCodes.Contains(code)) continue;

            // A declared dependency that is not installed yet is also an available update.
            // ProductVersion.IsNewer treats an empty installed version as an initial install.
            AvailableUpdateVersionResponse? version = product.Version;
            if (version is null) continue;

            UpdateDescriptor descriptor = new()
            {
                ProductId = product.Id,
                ProductCode = code,
                ProductName = product.NameKey,
                ProductIconFileId = product.ProductIconFileId,
                ReleaseNotes = version.ReleaseNotes,
                IsClient = isClient,
                InstalledVersion = State.GetInstalledVersion(code),
                AvailableVersion = version.Version,
                VersionId = version.Id,
                ContentHash = version.ContentHash,
                IsRequired = version.IsRequired,
                Size = version.Size,
                ReleaseAt = version.ReleaseAt,
                CreatedAt = version.CreatedAt,
                UpdatedAt = version.UpdatedAt
            };

            if (descriptor.IsUpdateAvailable)
                items.Add(descriptor);
        }

        List<UpdateDescriptor> sorted = items
            .OrderByDescending(item => item.CreatedAt)
            .ThenBy(item => item.IsClient ? 0 : 1)
            .ThenBy(item => item.ProductName, StringComparer.OrdinalIgnoreCase)
            .ToList();

        UpdateCheckResult result = new(sorted, options.ClientProductCode);

        State.CheckedAt = DateTime.UtcNow;
        stateStore.Save(State);
        Checked?.Invoke(this, result);

        return result;
    }

    /// <summary>
    /// Downloads the package of the version of the product and checks its control sum.
    /// </summary>
    /// <param name="item">The product with the offered version.</param>
    /// <param name="progress">The progress of the download.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The path of the downloaded package.</returns>
    public async Task<string> DownloadAsync(UpdateDescriptor item, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        if (item.VersionId == Guid.Empty) throw new InvalidOperationException("The product '" + item.ProductCode + "' has no published version.");

        string directory = Path.Combine(options.WorkDirectory, item.ProductCode);

        Directory.CreateDirectory(directory);

        string packagePath = Path.Combine(directory, Sanitize(item.AvailableVersion) + ".zip");

        await api.DownloadVersionAsync(item.VersionId, packagePath, progress, cancellationToken).ConfigureAwait(false);

        if (!UpdatePackageInstaller.VerifyHash(packagePath, item.ContentHash))
        {
            File.Delete(packagePath);

            throw new InvalidOperationException("The downloaded package of the update is damaged.");
        }

        return packagePath;
    }

    /// <summary>
    /// Prepares the installation of the downloaded package of the update.
    /// </summary>
    /// <param name="item">The product with the offered version.</param>
    /// <param name="packagePath">The path of the downloaded package.</param>
    /// <returns>The result of the preparation of the installation.</returns>
    public UpdateInstallResult Install(UpdateDescriptor item, string packagePath)
    {
        UpdateInstallResult result = new()
        {
            ProductCode = item.ProductCode,
            Version = item.AvailableVersion
        };

        if (!File.Exists(packagePath))
        {
            result.Message = "The package of the update is not found.";

            return result;
        }

        string scriptPath = UpdateRestartScript.Create(options, item.ProductCode, item.AvailableVersion, packagePath);

        State.PendingProductCode = item.ProductCode;
        State.PendingVersion = item.AvailableVersion;
        State.PendingPackagePath = packagePath;
        State.IsDeferred = false;

        stateStore.Save(State);

        result.IsSuccess = true;
        result.RequiresRestart = true;
        result.ScriptPath = scriptPath;
        result.Message = "The update is prepared. The client is restarted to complete the installation.";

        return result;
    }

    /// <summary>
    /// Postpones the installation of the update of the product.
    /// </summary>
    /// <param name="item">The product with the offered version.</param>
    public void Defer(UpdateDescriptor item)
    {
        State.PendingProductCode = item.ProductCode;
        State.PendingVersion = item.AvailableVersion;
        State.IsDeferred = true;

        stateStore.Save(State);
    }

    /// <summary>
    /// Marks the pending update as installed when the script of the update has applied its package.
    /// </summary>
    /// <returns><c>true</c> when the pending update was applied.</returns>
    public bool ApplyPending()
    {
        if (string.IsNullOrWhiteSpace(State.PendingProductCode)) return false;

        string code = State.PendingProductCode;
        string version = State.PendingVersion ?? string.Empty;

        if (!UpdateRestartScript.IsApplied(options, code, version)) return false;

        State.SetInstalledVersion(code, version);
        State.PendingProductCode = null;
        State.PendingVersion = null;
        State.PendingPackagePath = null;
        State.IsDeferred = false;

        stateStore.Save(State);

        return true;
    }

    private static string Normalize(string productCode) => productCode.Trim().ToUpperInvariant();

    private static string Sanitize(string version)
    {
        StringBuilder builder = new();

        foreach (char character in version)
        {
            builder.Append(char.IsLetterOrDigit(character) || character is '.' or '-' or '_' ? character : '_');
        }

        return builder.Length == 0 ? "version" : builder.ToString();
    }
}
