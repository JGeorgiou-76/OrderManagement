using OrderManagementAPI.Interfaces;
using OrderManagementAPI.Models;
using System.Text.Json;

namespace OrderManagementAPI.Services
{
    public class DataStore : IDataStore
    {
        private readonly object _lockObject = new object();
        private int _articleIdCounter;
        private int _orderIdCounter;
        public Dictionary<long, Article> Articles { get; }
        public Dictionary<long, Order> Orders { get; }
        public ILogger<DataStore> _logger { get; }

        public DataStore(ILogger<DataStore> logger)
        {
            _logger = logger;
            Articles = InitializeArticles();
            Orders = new Dictionary<long, Order>();
        }
        private Dictionary<long, Article> InitializeArticles()
        {
            try
            {
                var articleJsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Articles.json");

                if (File.Exists(articleJsonPath))
                {
                    _logger.LogInformation($"Loading articles from {articleJsonPath}.");

                    var articlesList = JsonSerializer.Deserialize<Dictionary<string, Article>>(File.ReadAllText(articleJsonPath), new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
                    });

                    if (articlesList != null)
                    {
                        var articlesDictionaryEntry = new Dictionary<long, Article>();

                        foreach (var article in articlesList)
                        {
                            if (long.TryParse(article.Key, out var key))
                            {
                                articlesDictionaryEntry.Add(key, article.Value);
                                _articleIdCounter++;
                            }
                        }

                        return articlesDictionaryEntry;
                    }
                    else
                    {
                        _logger.LogWarning("No articles found in the JSON file, using default articles data.");
                    }
                }
            }
            catch (Exception)
            {
                _logger.LogError("Error loading articles from JSON file.");
            }

            return GetDefaultArticles();
        }

        private Dictionary<long, Article> GetDefaultArticles()
        {
            _logger.LogInformation("Loading default articles data.");
            _articleIdCounter = 5;
            return new Dictionary<long, Article>
            {
                {1, new Article { Id = 1, Name = "Laptop", Description = "Lenovo IdeaPad", Price = 8999.00m }},
                {2, new Article { Id = 2, Name = "Mouse", Description = "Logitech MX Master 3S", Price = 2799.00m }},
                {3, new Article { Id = 3, Name = "Keyboard", Description = "MX Keys Mini", Price = 2999.00m }},
                {4, new Article { Id = 4, Name = "Monitor", Description = "Samsung Odyssey G5 32 inch", Price = 6499.00m }},
                {5, new Article { Id = 5, Name = "Headphones", Description = "Sony WH-1000XM6 Wireless Headphones", Price = 8999.00m }}
            };
        }

        public long GetNextArticleId()
        {
            lock (_lockObject)
            {
                return ++_articleIdCounter;
            }
        }

        public long GetNextOrderId()
        {
            lock (_lockObject)
            {
                return ++_orderIdCounter;
            }
        }
    }
}
