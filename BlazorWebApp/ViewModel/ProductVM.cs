// id": 1,
//         "name": "iPhone 14",
//         "price": 999.99,
//         "stock": 37,
//         "categoryId": 1,
//         "createdAt": "2025-04-07T19:32:55.57",
//         "productImages": []

namespace BlazorWebApp.ViewModel;
public class ProductVM
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<ProductImageVM> ProductImages { get; set; } = new List<ProductImageVM>();
}


public  class ProductImageVM
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Url { get; set; }
    
    
}