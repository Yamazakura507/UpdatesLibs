using System.IO.Compression;
using System.Security.Cryptography;

namespace IKP.Client.Updates.Services;

/// <summary>
/// Unpacks the packages of the updates and checks their control sums.
/// </summary>
public sealed class UpdatePackageInstaller
{
    /// <summary>
    /// Unpacks the package of the update into the target directory.
    /// </summary>
    /// <param name="packagePath">The path of the package.</param>
    /// <param name="targetDirectory">The target directory.</param>
    /// <returns>The names of the files that are busy and are not replaced.</returns>
    public IReadOnlyList<string> Extract(string packagePath, string targetDirectory)
    {
        List<string> skipped = [];
        string root = Path.GetFullPath(targetDirectory);

        Directory.CreateDirectory(root);

        using ZipArchive archive = ZipFile.OpenRead(packagePath);

        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            if (string.IsNullOrEmpty(entry.Name)) continue;

            string destination = Path.GetFullPath(Path.Combine(root, entry.FullName));

            if (!destination.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("The package of the update contains an unsafe path.");
            }

            string? directory = Path.GetDirectoryName(destination);

            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

            try
            {
                entry.ExtractToFile(destination, true);
            }
            catch (IOException)
            {
                skipped.Add(entry.FullName);
            }
            catch (UnauthorizedAccessException)
            {
                skipped.Add(entry.FullName);
            }
        }

        return skipped;
    }

    /// <summary>
    /// Checks the control sum of the package of the update.
    /// </summary>
    /// <param name="packagePath">The path of the package.</param>
    /// <param name="expectedHash">The expected control sum.</param>
    /// <returns><c>true</c> when the package is intact or the control sum is not known.</returns>
    public static bool VerifyHash(string packagePath, string? expectedHash)
    {
        if (string.IsNullOrWhiteSpace(expectedHash)) return true;

        string expected = expectedHash.Trim();

        if (expected.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)) expected = expected[7..];

        using FileStream stream = File.OpenRead(packagePath);
        string actual = Convert.ToHexString(SHA256.HashData(stream));

        return string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);
    }
}
