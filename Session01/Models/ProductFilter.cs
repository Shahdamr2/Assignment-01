namespace Session01.Models
{
    public class ProductFilter
    {
        public string term { get; set; }
        public decimal? minPrice { get; set; }
        public int page { get; set; }
    }
}
