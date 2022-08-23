using Schnitzel.Data.Model;

namespace Schnitzel.Controllers.Dto;

public record GameStatus(List<GameStatus.PlaceCaptureDto> Found, List<GameStatus.PlaceDto> NotFound)
{
    public record PlaceDto(string Name, string Description)
    {
        public PlaceDto(Place place) : this(place.Name, place.Description)
        {
        }
    }

    public record PlaceCaptureDto(string Name, string Description, int Points, Coordinates? Coordinates, DateTime Date)
    {
        public PlaceCaptureDto(PlaceCapture capture) : this(capture.Place.Name, capture.Place.Description,
            capture.Points, capture.Place.Coordinates, capture.UpdateObjectDateTime)
        {
        }
    }

    public GameStatus(IEnumerable<PlaceCapture> found, IEnumerable<Place> notFound) : this(
        found.Select(x => new PlaceCaptureDto(x)).ToList(),
        notFound.Select(x => new PlaceDto(x)).ToList()
    )
    {
    }
}