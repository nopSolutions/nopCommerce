namespace Nop.Plugin.Widgets.StoreLocations.Models;

/// <summary>
/// Represents the store locations shown in the public store
/// </summary>
public record PublicInfoModel
{
    public List<LocationModel> Locations { get; set; } = new();

    public record LocationModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string OpeningHours { get; set; }

        public string Description { get; set; }

        public decimal Latitude { get; set; }

        public decimal Longitude { get; set; }
    }
}
