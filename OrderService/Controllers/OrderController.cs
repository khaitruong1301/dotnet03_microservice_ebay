using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Confluent.Kafka;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Kafka;
using OrderService.Models;
//using OrderService.Models;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private HttpClient _httpClient;
        private readonly IKafkaProducer _kafkaProducer;

        public OrderController(OrderContext context, IHttpClientFactory httpClientFactory, IKafkaProducer kafkaProducer)
        {
            _context = context;
            _httpClient = httpClientFactory.CreateClient("GateWayApiUser");
            _kafkaProducer = kafkaProducer;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            var models = await _context.Orders.ToListAsync();
            return Ok(models);
        }

        [HttpPost("Order")]
        [Authorize]
        public async Task<ActionResult> Order([FromBody] OrderDTO order)
        {
            try
            {
                var token = Request.Headers["Authorization"].ToString(); //Lấy token từ header blazor app gửi lên
                //Tạo request gọi đến api user gửi token đi
                _httpClient.DefaultRequestHeaders.Add("Authorization", token);

                var response = await _httpClient.PostAsync("User/GetUserId", null);
                var userId = await response.Content.ReadAsStringAsync();
                int userIdInt = int.Parse(userId);//Lấy được user id
                //Thêm đơn hàng 
                Order newOrder = new Order();
                newOrder.UserId = userIdInt;
                newOrder.CreatedAt = DateTime.Now;
                newOrder.Total = order.OrderItems.Sum(x => x.Quantity * x.UnitPrice);
                foreach (var item in order.OrderItems)
                {
                    OrderItem orderItemDb = new OrderItem();
                    orderItemDb.ProductId = item.ProductId;
                    orderItemDb.Quantity = item.Quantity;
                    orderItemDb.UnitPrice = item.UnitPrice;
                    newOrder.OrderItems.Add(orderItemDb);
                }
                await _context.Orders.AddAsync(newOrder);
               
                //Bắn MQ qua bên hệ thống product bằng kafka
                await _kafkaProducer.ProduceAsync("order-topic", new Message<string, string>
                {
                    Key = newOrder.Id.ToString(),
                    Value = JsonSerializer.Serialize(order.OrderItems)
                });

                 await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            //lấy userId từ token

            // int userId = 

            
            return Ok("ok");
        }



      


    }
}