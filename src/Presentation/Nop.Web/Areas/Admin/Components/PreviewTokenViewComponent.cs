using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.Models;

namespace Nop.Web.Areas.Admin.Components;

/// <summary>
/// Represents view component to display field to generate the preview token
/// </summary>
public partial class PreviewTokenViewComponent : NopViewComponent
{
    #region Methods

    public async Task<IViewComponentResult> InvokeAsync(object additionalData)
    {
        if (additionalData is not IPreviewSupportedModel model)
            return Content(string.Empty);

        return await ViewAsync(model);
    }

    #endregion
}