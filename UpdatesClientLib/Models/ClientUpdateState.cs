namespace IKP.Client.Updates.Models;

/// <summary>
/// The state of the updates of the client that is kept between the runs of the client.
/// </summary>
public sealed class ClientUpdateState
{
    /// <summary>
    /// Gets or sets the versions of the products that are installed on the device.
    /// </summary>
    public Dictionary<string, string> InstalledVersions { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Gets or sets the code of the product that waits for the installation.
    /// </summary>
    public string? PendingProductCode { get; set; }

    /// <summary>
    /// Gets or sets the version of the product that waits for the installation.
    /// </summary>
    public string? PendingVersion { get; set; }

    /// <summary>
    /// Gets or sets the path of the downloaded package of the pending update.
    /// </summary>
    public string? PendingPackagePath { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the user postponed the installation of the update.
    /// </summary>
    public bool IsDeferred { get; set; }

    /// <summary>
    /// Gets or sets the moment of the last check of the updates.
    /// </summary>
    public DateTime? CheckedAt { get; set; }

    /// <summary>
    /// Reads the installed version of the product.
    /// </summary>
    /// <param name="productCode">The code of the product.</param>
    /// <returns>The installed version or an empty string when the product is not installed.</returns>
    public string GetInstalledVersion(string productCode) =>
        InstalledVersions.TryGetValue(productCode, out string? version) ? version : string.Empty;

    /// <summary>
    /// Writes the installed version of the product.
    /// </summary>
    /// <param name="productCode">The code of the product.</param>
    /// <param name="version">The installed version.</param>
    public void SetInstalledVersion(string productCode, string version) => InstalledVersions[productCode] = version;
}
