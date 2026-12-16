namespace IKP.Client.Updates.Models;

/// <summary>
/// Compares the versions of the products of the catalogue of the updates.
/// </summary>
/// <remarks>
/// The versions of the catalogue are written by the publisher of the product, and the versions of
/// the client are taken from the build of the assembly, so the parts of the version are compared
/// as numbers: the version 1.0.0.1 of the build is newer than the version 1.0.0 of the catalogue.
/// </remarks>
public static class ProductVersion
{
    /// <summary>
    /// Compares two versions of the products.
    /// </summary>
    /// <param name="left">The first version.</param>
    /// <param name="right">The second version.</param>
    /// <returns>
    /// A negative number when the first version is older, zero when the versions are equal and
    /// a positive number when the first version is newer.
    /// </returns>
    public static int Compare(string? left, string? right)
    {
        int[] first = Parse(left);
        int[] second = Parse(right);
        int length = Math.Max(first.Length, second.Length);

        for (int index = 0; index < length; index++)
        {
            int leftPart = index < first.Length ? first[index] : 0;
            int rightPart = index < second.Length ? second[index] : 0;

            if (leftPart != rightPart) return leftPart.CompareTo(rightPart);
        }

        return 0;
    }

    /// <summary>
    /// Checks that the first version is newer than the second one.
    /// </summary>
    /// <param name="version">The checked version.</param>
    /// <param name="other">The version that is compared with.</param>
    /// <returns><c>true</c> when the checked version is newer.</returns>
    public static bool IsNewer(string? version, string? other) => Compare(version, other) > 0;

    private static int[] Parse(string? version)
    {
        if (string.IsNullOrWhiteSpace(version)) return [];

        string[] parts = version.Trim().Split('.', StringSplitOptions.RemoveEmptyEntries);
        List<int> numbers = [];

        foreach (string part in parts)
        {
            string digits = new(part.TakeWhile(char.IsDigit).ToArray());

            numbers.Add(digits.Length > 0 && int.TryParse(digits, out int value) ? value : 0);
        }

        return numbers.ToArray();
    }
}
