using FluentValidation;
using Nop.Plugin.Widgets.StoreLocations.Models;
using Nop.Services.Localization;
using Nop.Web.Framework.Validators;

namespace Nop.Plugin.Widgets.StoreLocations.Validators;

/// <summary>
/// Represents a store location model validator
/// </summary>
public class StoreLocationValidator : BaseNopValidator<StoreLocationModel>
{
    public StoreLocationValidator(ILocalizationService localizationService)
    {
        RuleFor(model => model.Name)
            .NotEmpty()
            .WithMessageAwait(localizationService.GetResourceAsync("Plugins.Widgets.StoreLocations.Fields.Name.Required"));

        RuleFor(model => model.Latitude)
            .NotNull()
            .WithMessageAwait(localizationService.GetResourceAsync("Plugins.Widgets.StoreLocations.Fields.Location.Required"));
        RuleFor(model => model.Latitude)
            .InclusiveBetween(-90, 90)
            .WithMessageAwait(localizationService.GetResourceAsync("Plugins.Widgets.StoreLocations.Fields.Latitude.InvalidRange"))
            .When(model => model.Latitude.HasValue);

        RuleFor(model => model.Longitude)
            .NotNull()
            .WithMessageAwait(localizationService.GetResourceAsync("Plugins.Widgets.StoreLocations.Fields.Location.Required"));
        RuleFor(model => model.Longitude)
            .InclusiveBetween(-180, 180)
            .WithMessageAwait(localizationService.GetResourceAsync("Plugins.Widgets.StoreLocations.Fields.Longitude.InvalidRange"))
            .When(model => model.Longitude.HasValue);

        RuleFor(model => model.Email)
            .IsEmailAddress()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Common.WrongEmail"))
            .When(model => !string.IsNullOrEmpty(model.Email));
    }
}
