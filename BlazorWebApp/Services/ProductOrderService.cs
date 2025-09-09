using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Blazored.LocalStorage;


namespace BlazorWebApp.Services;
//blazor state service
public class ProductOrderService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localstorage;


    public ProductOrderService(IHttpClientFactory httpClientFactory, ILocalStorageService localStorageService)
    {
        _httpClient = httpClientFactory.CreateClient("GateWayApiOrder");
        _localstorage = localStorageService;
    }

    public List<OrderItemVM> lstOrderItem = new List<OrderItemVM>()
    {
        new OrderItemVM { ProductId = 1, Quantity = 2, UnitPrice = 100 ,ProductImage = "https://picsum.photos/seed/p1/640/360", ProductName="iPhone 14"},
    };

    public event Action? OnChange;

    private void NotifyStateChanged() => OnChange?.Invoke();

    public async Task addProductToOrder(OrderItemVM newItem)
    {
        var existingItem = lstOrderItem.FirstOrDefault(i => i.ProductId == newItem.ProductId);
        if (existingItem != null)
        {
            existingItem.Quantity += newItem.Quantity;
        }
        else
        {
            lstOrderItem.Add(newItem);
        }
        NotifyStateChanged();
    }
    public async Task removeProductFromOrder(int productId)
    {
        var existingItem = lstOrderItem.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem != null)
        {
            lstOrderItem.Remove(existingItem);
        }
        NotifyStateChanged();
    }
    public async Task updateProductQuantity(int productId, int newQuantity)
    {
        var existingItem = lstOrderItem.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem != null)
        {
            existingItem.Quantity = newQuantity;
        }
        NotifyStateChanged();
    }


    public async Task OrderApi()
    {
        Console.WriteLine($@"{JsonSerializer.Serialize(lstOrderItem)}");
        //Gọi api
        try
        {

            string? token = await _localstorage.GetItemAsync<string>("accessToken");
            if (token == null)
            {
                Console.WriteLine("Token is null");
                return;
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var obOrder = new
            {
                OrderItems = lstOrderItem
            };


            var response = await _httpClient.PostAsJsonAsync("Order/Order", obOrder);

            response.EnsureSuccessStatusCode();


            var result = await response.Content.ReadAsStringAsync();
            Console.WriteLine(result);


        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }



}

