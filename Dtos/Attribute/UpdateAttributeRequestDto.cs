namespace Farm.Dtos.Attribute
{
    public class UpdateAttributeRequestDto
    {      
        public string SKU { get; set; }
        public string Unit { get; set; }
        public int Size { get; set; }
        public int StockQuantity { get; set; }
        public decimal? Price { get; set; }     
        public int Status { get; set; }
    }
}
