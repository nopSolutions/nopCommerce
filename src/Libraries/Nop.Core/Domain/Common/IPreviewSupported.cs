namespace Nop.Core.Domain.Common;

/// <summary>
/// Represents an entity which supports preview
/// </summary>
public partial interface IPreviewSupported
{
    /// <summary>
    /// Gets or sets the preview token
    /// </summary>
    public string PreviewToken { get; set; }
}