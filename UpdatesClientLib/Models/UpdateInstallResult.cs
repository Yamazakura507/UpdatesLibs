namespace IKP.Client.Updates.Models;

/// <summary>
/// The result of the installation of the update of the product.
/// </summary>
public sealed class UpdateInstallResult
{
    /// <summary>
    /// Gets or sets the code of the product that is updated.
    /// </summary>
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the installed version of the product.
    /// </summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the update is prepared.
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the client has to be restarted to complete the installation.
    /// </summary>
    public bool RequiresRestart { get; set; }

    /// <summary>
    /// Gets or sets the path of the script that applies the update after the exit of the client.
    /// </summary>
    public string? ScriptPath { get; set; }

    /// <summary>
    /// Gets or sets the message of the result for the user.
    /// </summary>
    public string? Message { get; set; }
}
