using IKP.Client.Updates.Models.Responses;

namespace IKP.Client.Updates.Models;

/// <summary>
/// Describes one product of the catalogue of the updates and the state of its version.
/// </summary>
public sealed class UpdateDescriptor
{
    /// <summary>
    /// Gets or sets the identifier of the product.
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Gets or sets the code of the product.
    /// </summary>
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the name of the product.
    /// </summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the product icon in common storage.
    /// </summary>
    public Guid? ProductIconFileId { get; set; }

    /// <summary>
    /// Gets or sets the release notes for the offered version.
    /// </summary>
    public List<AvailableUpdateReleaseNoteResponse> ReleaseNotes { get; set; } = [];

    /// <summary>
    /// Gets or sets a value indicating whether the product is the client itself.
    /// </summary>
    public bool IsClient { get; set; }

    /// <summary>
    /// Gets or sets the version that is installed on the device.
    /// </summary>
    public string InstalledVersion { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the version that the server offers.
    /// </summary>
    public string AvailableVersion { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the offered version.
    /// </summary>
    public Guid VersionId { get; set; }

    /// <summary>
    /// Gets or sets the control sum of the package of the offered version.
    /// </summary>
    public string? ContentHash { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the offered version is required.
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// Gets or sets the size of the package of the offered version in bytes.
    /// </summary>
    public long? Size { get; set; }

    /// <summary>
    /// Gets or sets the moment of the release of the offered version.
    /// </summary>
    public DateTime? ReleaseAt { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the version record was added.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the version record was last modified.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Gets a value indicating whether the client has to update the product.
    /// </summary>
    public bool IsUpdateAvailable =>
        !string.IsNullOrWhiteSpace(AvailableVersion) && ProductVersion.IsNewer(AvailableVersion, InstalledVersion);
}
