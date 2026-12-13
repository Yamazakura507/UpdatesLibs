namespace IKP.Client.Updates.Models.Responses
{
    /// <summary>
    /// A version of a product of the catalogue of the updates.
    /// </summary>
    public sealed class UpdateVersionResponse
    {
        /// <summary>
        /// Gets or sets the identifier of the version.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the product.
        /// </summary>
        public Guid ProductId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the file with the version.
        /// </summary>
        public Guid? FileId { get; set; }

        /// <summary>
        /// Gets or sets the number of the version.
        /// </summary>
        public string Version { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the version is published.
        /// </summary>
        public bool IsPublished { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the version is required.
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// Gets or sets the moment of the release of the version.
        /// </summary>
        public DateTime? ReleaseAt { get; set; }
    }
}
