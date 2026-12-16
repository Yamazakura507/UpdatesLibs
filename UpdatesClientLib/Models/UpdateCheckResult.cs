namespace IKP.Client.Updates.Models;

/// <summary>
/// The result of the check of the updates of the client and its libraries.
/// </summary>
public sealed class UpdateCheckResult
{
    private readonly UpdateDescriptor[] items;
    private readonly string clientProductCode;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateCheckResult"/> class.
    /// </summary>
    /// <param name="items">The products that are checked.</param>
    /// <param name="clientProductCode">The code of the product that is the client itself.</param>
    public UpdateCheckResult(IEnumerable<UpdateDescriptor> items, string clientProductCode)
    {
        this.items = items.ToArray();

        this.clientProductCode = clientProductCode;
    }

    /// <summary>
    /// Gets the products that are checked.
    /// </summary>
    public IReadOnlyList<UpdateDescriptor> Items => items;

    /// <summary>
    /// Gets a value indicating whether the client has to update something.
    /// </summary>
    public bool HasUpdates => items.Any(item => item.IsUpdateAvailable);

    /// <summary>
    /// Gets the product that is the client itself.
    /// </summary>
    public UpdateDescriptor? Client => items.FirstOrDefault(item => item.IsClient && string.Equals(item.ProductCode, clientProductCode, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Gets the product that has a required update.
    /// </summary>
    public UpdateDescriptor? Required => items.FirstOrDefault(item => item.IsUpdateAvailable && item.IsRequired);
}
