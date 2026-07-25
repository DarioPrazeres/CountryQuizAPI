namespace CountryQuiz.Domain.Entities
{
    public class CountryBorder
    {
        public int CountryId { get; set; }
        public Country Country { get; set; }

        public int NeighborId { get; set; }
        public Country Neighbor { get; set; }
    }
}
