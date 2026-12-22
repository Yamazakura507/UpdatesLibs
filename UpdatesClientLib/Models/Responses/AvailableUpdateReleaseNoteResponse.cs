namespace IKP.Client.Updates.Models.Responses;

/// <summary>
/// Release note data carried by an available published update.
/// </summary>
public sealed class AvailableUpdateReleaseNoteResponse
{
    /// <summary>Gets or sets the release-note identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the display order of the release note.</summary>
    public int SortOrder { get; set; }

    /// <summary>Gets or sets the release-note title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the release-note description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets a value indicating whether the item is planned rather than released.</summary>
    public bool IsPlanned { get; set; }

    /// <summary>Gets or sets a value indicating whether the description contains HTML markup.</summary>
    public bool IsHtmlDescription { get; set; }

    /// <summary>Gets or sets the ordered files attached to the release note.</summary>
    public List<AvailableUpdateReleaseNoteAttachmentResponse> Attachments { get; set; } = [];
}
