namespace NZWalks.API.Models.Domain
{
    public class Walk
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string LengthInkm { get; set; }
        public string? WalkImageurl { get; set; }

        public Guid DifficultyId { get; set; } //mapping difficulty and region model

        public Guid RegionId {get; set; }

        public Difficulty Difficulty { get; set; } //telling that we have a difficulty model property
        public Region Region { get; set; }
    }
}
