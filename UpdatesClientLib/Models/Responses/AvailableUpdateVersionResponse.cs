namespace IKP.Client.Updates.Models.Responses
{
    /// <summary>
    /// A published version of a product of the catalogue of the updates.
    /// </summary>
    public sealed class AvailableUpdateVersionResponse
    {
        /// <summary>
        /// Gets or sets the identifier of the version.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the number of the version.
        /// </summary>
        public string Version { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the size of the package of the version in bytes.
        /// </summary>
        public long? Size { get; set; }

        /// <summary>
        /// Gets or sets the control sum of the package of the version.
        /// </summary>
        public string? ContentHash { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the version is required.
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// Gets or sets the moment of the release of the version.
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
        /// Gets or sets the identifier of the file with the package of the version.
        /// </summary>
        public Guid? FileId { get; set; }

        /// <summary>
        /// Gets or sets the release notes published with this version.
        /// </summary>
        public List<AvailableUpdateReleaseNoteResponse> ReleaseNotes { get; set; } = [];
    }
}
