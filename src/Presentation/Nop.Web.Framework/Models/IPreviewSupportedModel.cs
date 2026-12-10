using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Web.Framework.Models;

/// <summary>
/// Represents a model which supports preview
/// </summary>
public partial interface IPreviewSupportedModel
{
    #region Fields

    protected static bool _isAdvancedSetting = true;

    #endregion

    #region Properties

    [NopResourceDisplayName("Admin.IPreviewSupportedModel.Fields.PreviewToken")]
    public string PreviewToken { get; set; }

    /// <summary>
    /// Gets or sets the value indicating whether the model is an advanced setting
    /// </summary>
    public bool IsAdvancedSetting
    {
        get => _isAdvancedSetting;
        set => _isAdvancedSetting = value;
    }

    #endregion
}