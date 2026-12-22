namespace IKP.Client.Updates.Models.Responses
{
    /// <summary>
    /// A product of the catalogue of the updates with the latest published version.
    /// </summary>
    public sealed class AvailableUpdateResponse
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

        /// <summary>
        /// Gets or sets the identifier of the product icon in common storage.
        /// </summary>
        public Guid? ProductIconFileId { get; set; }

        /// <summary>
        /// Gets or sets the code of the category of the product.
        /// </summary>
        public string CategoryCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the code of the platform of the product.
        /// </summary>
        public string? PlatformCode { get; set; }

        /// <summary>
        /// Gets or sets the codes of the libraries that are installed with the product.
        /// </summary>
        public List<string> Libraries { get; set; } = [];

        /// <summary>
        /// Gets or sets the latest published version of the product.
        /// </summary>
        public AvailableUpdateVersionResponse? Version { get; set; }
    }
}
