namespace IKP.Client.Updates.Services;

/// <summary>
/// Prepares the script that applies the downloaded package of the update after the exit of the client.
/// </summary>
public static class UpdateRestartScript
{
    /// <summary>
    /// Creates the script that unpacks the package of the update and starts the client again.
    /// </summary>
    /// <param name="options">The options of the updates.</param>
    /// <param name="productCode">The code of the updated product.</param>
    /// <param name="version">The installed version of the product.</param>
    /// <param name="packagePath">The path of the package of the update.</param>
    /// <returns>The path of the script.</returns>
    public static string Create(UpdateServiceOptions options, string productCode, string version, string packagePath)
    {
        string directory = Path.Combine(options.WorkDirectory, "apply");

        Directory.CreateDirectory(directory);

        string scriptPath = Path.Combine(directory, "apply-" + productCode + ".cmd");
        string command =
            "while (Get-Process -Id " + options.ProcessId + " -ErrorAction SilentlyContinue) { Start-Sleep -Milliseconds 500 }; " +
            "Expand-Archive -LiteralPath '" + packagePath + "' -DestinationPath '" + options.InstallDirectory + "' -Force; " +
            "Set-Content -LiteralPath '" + MarkerPath(options, productCode, version) + "' -Value 'applied'; " +
            "Start-Process -FilePath '" + options.ExecutablePath + "'";
        string content = "@echo off" + Environment.NewLine +
                         "powershell -NoProfile -ExecutionPolicy Bypass -Command \"" + command + "\"" + Environment.NewLine;

        File.WriteAllText(scriptPath, content);

        return scriptPath;
    }

    /// <summary>
    /// Reads the path of the marker that the script leaves after the successful installation of the update.
    /// </summary>
    /// <param name="options">The options of the updates.</param>
    /// <param name="productCode">The code of the updated product.</param>
    /// <param name="version">The installed version of the product.</param>
    /// <returns>The path of the marker.</returns>
    public static string MarkerPath(UpdateServiceOptions options, string productCode, string version) =>
        Path.Combine(options.WorkDirectory, "applied-" + productCode + "-" + version + ".marker");

    /// <summary>
    /// Checks that the script of the update has installed the package.
    /// </summary>
    /// <param name="options">The options of the updates.</param>
    /// <param name="productCode">The code of the updated product.</param>
    /// <param name="version">The installed version of the product.</param>
    /// <returns><c>true</c> when the package is installed.</returns>
    public static bool IsApplied(UpdateServiceOptions options, string productCode, string version) =>
        File.Exists(MarkerPath(options, productCode, version));
}
