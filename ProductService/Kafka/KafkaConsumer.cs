using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProductService.Models;

namespace ProductService.Kafka
{
    public class KafkaConsumer(IServiceScopeFactory scopeFactory) : BackgroundService
    {
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            return Task.Run(() =>
            {
                _ = ComsumeAsync("order-topic", stoppingToken);
            }, stoppingToken);
        }

        public async Task ComsumeAsync(string topic, CancellationToken stoppingToken)
        {
            var config = new ConsumerConfig
            {
                GroupId = "your-group-1",
                BootstrapServers = "localhost:9092",
                AutoOffsetReset = AutoOffsetReset.Earliest, // đọc từ đầu khi chưa có offset
                EnableAutoCommit = false // disable automatic commits to commit offsets manually after handling each message
            };

            using var consumer = new ConsumerBuilder<string, string>(config).Build();
            consumer.Subscribe(topic); //Lắng nghe topic cấu hình

            while (!stoppingToken.IsCancellationRequested)
            {
                var consumeResult = consumer.Consume(stoppingToken);
                // Muốn sử dụng db contenxt thì phải tạo scope
                using var scope = scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<ProductDBContext>();

                //Xử lý order id
                var orderId = consumeResult.Message.Key;
                var messageValue = consumeResult.Message.Value;

                // 👇 Change 'YourModel' to your actual model class
                var data = JsonSerializer.Deserialize<List<OrderItemDTO>>(messageValue);
                if (data != null)
                {
                    try
                    {
                        foreach (OrderItemDTO item in data)
                        {
                            var product = dbContext.Products.SingleOrDefault(p => p.Id == item.ProductId);
                            if (product != null)
                            {
                                product.Stock -= item.Quantity;
                                if (product.Stock < 0) product.Stock = 0; // tránh trường hợp âm
                           
                                await dbContext.SaveChangesAsync();
                                consumer.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception (you can use any logging framework)
                        Console.WriteLine($"Error processing message: {ex.Message}");
                        // await dbContext.Database.RollbackTransactionAsync();
                    }

                }

                // TODO: Handle the consumed data here
            }
        }
    }

}




public class OrderItemDTO
{
    // public int Id { get; set; }
    // public string OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}