using System.ComponentModel.DataAnnotations;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a store information settings model
/// </summary>
public partial record StoreInformationSettingsModel : BaseNopModel, ISettingsModel
{
    #region Ctor

    public StoreInformationSettingsModel()
    {
        AvailableStoreThemes = new List<ThemeModel>();
    }

    #endregion

    #region Properties

    public int ActiveStoreScopeConfiguration { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.StoreClosed")]
    public bool StoreClosed { get; set; }
    public bool StoreClosed_OverrideForStore { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.DefaultStoreTheme")]
    public string DefaultStoreTheme { get; set; }
    public bool DefaultStoreTheme_OverrideForStore { get; set; }
    public IList<ThemeModel> AvailableStoreThemes { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.AllowCustomerToSelectTheme")]
    public bool AllowCustomerToSelectTheme { get; set; }
    public bool AllowCustomerToSelectTheme_OverrideForStore { get; set; }

    [UIHint("Picture")]
    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.Logo")]
    public int LogoPictureId { get; set; }
    public bool LogoPictureId_OverrideForStore { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.DisplayEuCookieLawWarning")]
    public bool DisplayEuCookieLawWarning { get; set; }
    public bool DisplayEuCookieLawWarning_OverrideForStore { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.FacebookLink")]
    public string FacebookLink { get; set; }
    public bool FacebookLink_OverrideForStore { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.XLink")]
    public string XLink { get; set; }
    public bool XLink_OverrideForStore { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.YoutubeLink")]
    public string YoutubeLink { get; set; }
    public bool YoutubeLink_OverrideForStore { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.InstagramLink")]
    public string InstagramLink { get; set; }
    public bool InstagramLink_OverrideForStore { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.TikTokLink")]
    public string TikTokLink { get; set; }
    public bool TikTokLink_OverrideForStore { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.SnapchatLink")]
    public string SnapchatLink { get; set; }
    public bool SnapchatLink_OverrideForStore { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.PinterestLink")]
    public string PinterestLink { get; set; }
    public bool PinterestLink_OverrideForStore { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.TumblrLink")]
    public string TumblrLink { get; set; }
    public bool TumblrLink_OverrideForStore { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.LinkedInLink")]
    public string LinkedInLink { get; set; }
    public bool LinkedInLink_OverrideForStore { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.SubjectFieldOnContactUsForm")]
    public bool SubjectFieldOnContactUsForm { get; set; }
    public bool SubjectFieldOnContactUsForm_OverrideForStore { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.UseSystemEmailForContactUsForm")]
    public bool UseSystemEmailForContactUsForm { get; set; }
    public bool UseSystemEmailForContactUsForm_OverrideForStore { get; set; }

    [NopResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.PopupForTermsOfServiceLinks")]
    public bool PopupForTermsOfServiceLinks { get; set; }
    public bool PopupForTermsOfServiceLinks_OverrideForStore { get; set; }

    #endregion

    #region Nested classes

    public partial record ThemeModel
    {
        public string SystemName { get; set; }
        public string FriendlyName { get; set; }
        public string PreviewImageUrl { get; set; }
        public string PreviewText { get; set; }
        public bool SupportRtl { get; set; }
        public bool Selected { get; set; }
    }

    #endregion
}