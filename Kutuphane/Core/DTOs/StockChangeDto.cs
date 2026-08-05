public class StockChangeDto
{
    public int Operation { get; set; } // 2: Insert, 4: Update
    public int BookId { get; set; }
    public string Title { get; set; }
    public int Stock { get; set; }
}