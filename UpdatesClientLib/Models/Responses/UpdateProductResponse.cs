namespace IKP.Client.Updates.Models.Responses
{
    /// <summary>
    /// A product of the catalogue of the updates. A product is a client or a library of a client.
    /// </summary>
    public sealed class UpdateProductResponse
    {
        /// <summary>
        /// Gets or sets the identifier of the product.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the code of the product.
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the key of the name of the product.
        /// </summary>
        public string NameKey { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the key of the description of the product.
        /// </summary>
        public string? DescriptionKey { get; set; }
    }
}
