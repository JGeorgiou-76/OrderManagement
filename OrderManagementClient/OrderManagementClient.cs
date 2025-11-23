using Flurl;
using Flurl.Http;
using OrderManagementAPI.Models;

namespace OrderManagementClient
{
    public class OrderManagementClient
    {
        private readonly string _baseUrl;
        private readonly IFlurlClient _client;

        public OrderManagementClient(string baseUrl)
        { 
            _baseUrl = baseUrl;
            _client = new FlurlClient(_baseUrl);
        }

        // Article Operations
        public async Task<List<Article>> GetAllArticlesAsync()
        {
            return await $"{_baseUrl}/api/articles".GetJsonAsync<List<Article>>();
        }

        public async Task<Article> GetArticleByIdAsync(long id)
        {
            return await $"{_baseUrl}/api/articles/{id}".GetJsonAsync<Article>();
        }

        public async Task<Article> CreateArticleAsync(Article article)
        {
            return await $"{_baseUrl}/api/articles".PostJsonAsync(article).ReceiveJson<Article>();
        }

        public async Task<Article> UpdateArticleAsync(long id, Article article)
        {
            return await $"{_baseUrl}/api/articles/{id}".PutJsonAsync(article).ReceiveJson<Article>();
        }

        public async Task<bool> DeleteArticleAsync(long id)
        {
            var response = await $"{_baseUrl}/api/articles/{id}".DeleteAsync();
            return response.StatusCode == 204;
        }

        // Order Operations
        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await $"{_baseUrl}/api/orders".GetJsonAsync<List<Order>>();
        }

        public async Task<Order> GetOrderByIdAsync(long id)
        {
            return await $"{_baseUrl}/api/orders/{id}".GetJsonAsync<Order>();
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            return await $"{_baseUrl}/api/orders".PostJsonAsync(order).ReceiveJson<Order>();
        }

        public async Task<Order> UpdateOrderAsync(long id, Order order)
        {
            return await $"{_baseUrl}/api/orders/{id}".PutJsonAsync(order).ReceiveJson<Order>();
        }

        public async Task<bool> DeleteOrderAsync(long id)
        {
            var response = await $"{_baseUrl}/api/orders/{id}".DeleteAsync();
            return response.StatusCode == 204;
        }

        public async Task<Order> CheckoutOrderAsync(long id)
        {
            return await $"{_baseUrl}/api/orders/{id}/checkout".PostAsync(null).ReceiveJson<Order>();
        }
    }
}
