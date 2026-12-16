namespace IKP.Client.Updates.Services;

/// <summary>
/// Configures the work of the client with the updates of the client and its libraries.
/// </summary>
public sealed class UpdateServiceOptions
{
    /// <summary>
    /// Gets or sets the code of the product that is the client itself.
    /// </summary>
    public string ClientProductCode { get; set; } = "HR_BASE";

    /// <summary>
    /// Gets or sets the code of the category of the products that are the clients.
    /// </summary>
    public string ClientCategoryCode { get; set; } = "CLIENT";

    /// <summary>
    /// Gets or sets the code of the category of the products that are the libraries.
    /// </summary>
    public string LibraryCategoryCode { get; set; } = "LIB";

    /// <summary>
    /// Gets or sets the directory of the installation of the client.
    /// </summary>
    public string InstallDirectory { get; set; } = AppContext.BaseDirectory;

    /// <summary>
    /// Gets or sets the directory of the downloaded packages of the updates.
    /// </summary>
    public string WorkDirectory { get; set; } = Path.Combine(Path.GetTempPath(), "ikp-updates");

    /// <summary>
    /// Gets or sets the path of the file with the state of the updates.
    /// </summary>
    public string StateFilePath { get; set; } = Path.Combine(Path.GetTempPath(), "ikp-updates", "state.json");

    /// <summary>
    /// Gets or sets the path of the executable file of the client that is started again after the update.
    /// </summary>
    public string ExecutablePath { get; set; } = Environment.ProcessPath ?? AppContext.BaseDirectory;

    /// <summary>
    /// Gets or sets a value indicating whether the packages of the updates are downloaded in the background.
    /// </summary>
    public bool DownloadAutomatically { get; set; } = true;

    /// <summary>
    /// Gets or sets the identifier of the process that waits for the exit before the update is applied.
    /// </summary>
    public int ProcessId { get; set; } = Environment.ProcessId;
}
