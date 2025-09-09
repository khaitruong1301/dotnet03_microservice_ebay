public class OrderDTO
{
    // public int Id { get; set; }
    // public int UserId { get; set; }
    // public DateTime CreateDate { get; set; } = DateTime.Now;
    // public decimal Total { get; set; }
    public List<OrderItemDTO> OrderItems { get; set; } = new List<OrderItemDTO>();
}

public class OrderItemDTO
{
    // public int Id { get; set; }
    // public string OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}