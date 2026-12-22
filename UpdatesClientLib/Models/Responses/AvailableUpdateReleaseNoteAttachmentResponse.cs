namespace IKP.Client.Updates.Models.Responses;

/// <summary>
/// File attached to a release note.
/// </summary>
public sealed class AvailableUpdateReleaseNoteAttachmentResponse
{
    /// <summary>Gets or sets the attachment identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the stored file identifier.</summary>
    public Guid FileId { get; set; }

    /// <summary>Gets or sets the display order inside the release note.</summary>
    public int SortOrder { get; set; }
}
