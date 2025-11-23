using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using OrderManagementAPI.Models;
using OrderManagementClient.Models;

namespace OrderManagementClient;

class Program
{
    static async Task Main(string[] args)
    {
        PrintHeader("ORDER MANAGEMENT CLIENT");
        Console.WriteLine();

        var articleJsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "TestData.json");
        var jsonString = await File.ReadAllTextAsync(articleJsonPath);
        var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var config = JsonSerializer.Deserialize<TestConfiguration>(jsonString, jsonOptions);

        var client = new OrderManagementClient(config!.BaseUrl);

        long? lastArticleId = null;
        foreach (var scenario in config.TestScenario)
        {
            PrintSectionHeader(scenario.Name);
            lastArticleId = await ExecuteScenario(client, scenario, jsonOptions, lastArticleId);
            Console.WriteLine();
        }

        PrintSectionHeader("FINAL ORDER - 5 ARTICLES");
        var finalorder = await CreateFinalOrder(client);

        Console.WriteLine();
        PrintSectionHeader("ORDER SUMMARY");
        Console.WriteLine($"  Order ID     : {finalorder.Id}");
        Console.WriteLine($"  Order Date   : {finalorder.OrderDate:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"  Status       : {finalorder.Status}");
        Console.WriteLine();
        Console.WriteLine("  ITEMS:");
        Console.WriteLine("  " + new string('-', 100));
        foreach (var item in finalorder.OrderList)
        {
            Console.WriteLine($"  [{item.ArticleId}] {item.ArticleName,-20} | {item.ArticleDescription,-35} | Qty: {item.Quantity,2} | R{item.Price,10:N2} | Total: R{item.TotalCost,10:N2}");
        }
        Console.WriteLine("  " + new string('-', 100));
        Console.WriteLine();
        Console.WriteLine($"  Subtotal     : R{finalorder.SubTotal,10:N2}");
        Console.WriteLine($"  VAT ({finalorder.VATPercentage}%)   : R{finalorder.VATAmount,10:N2}");
        Console.WriteLine("  " + new string('=', 100));
        Console.WriteLine($"  TOTAL        : R{finalorder.TotalAmount,10:N2}");
        Console.WriteLine("  " + new string('=', 100));
        Console.WriteLine();
    }

    private static void PrintHeader(string title)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 120));
        Console.WriteLine($"  {title}");
        Console.WriteLine(new string('=', 120));
    }

    private static void PrintSectionHeader(string section)
    {
        Console.WriteLine();
        Console.WriteLine(new string('-', 120));
        Console.WriteLine($"  {section}");
        Console.WriteLine(new string('-', 120));
    }

    private static async Task<long?> ExecuteScenario(OrderManagementClient client, TestScenario scenario, JsonSerializerOptions jsonOptions, long? lastArticleId)
    {
        long? lastOrderId = null;

        foreach (var action in scenario.Actions)
        {
            try
            {
                switch (action.Type)
                {
                    case "GetAllArticles":
                        var articles = await client.GetAllArticlesAsync();
                        Console.WriteLine($"  [GET ALL] Retrieved {articles.Count} articles");
                        break;

                    case "GetArticleById":
                        var article = await client.GetArticleByIdAsync(action.Id ?? lastArticleId ?? 1);
                        Console.WriteLine($"  [GET]     Article #{article.Id}: {article.Name} - {article.Description} (R{article.Price:N2})");
                        break;

                    case "CreateArticle":
                        var newArticle = JsonSerializer.Deserialize<Article>(action.Data.GetRawText(), jsonOptions);
                        var created = await client.CreateArticleAsync(newArticle!);
                        lastArticleId = created.Id;
                        Console.WriteLine($"  [CREATE]  Article #{created.Id}: {created.Name} - {created.Description} (R{created.Price:N2})");
                        break;

                    case "UpdateArticle":
                        var updatedArticle = JsonSerializer.Deserialize<Article>(action.Data.GetRawText(), jsonOptions);
                        var updated = await client.UpdateArticleAsync(action.Id ?? lastArticleId ?? 1, updatedArticle!);
                        Console.WriteLine($"  [UPDATE]  Article #{updated.Id}: {updated.Name} - {updated.Description} (R{updated.Price:N2})");
                        break;

                    case "DeleteArticle":
                        var deleted = await client.DeleteArticleAsync(action.Id ?? lastArticleId ?? 1);
                        var deleteId = action.Id ?? lastArticleId ?? 1;
                        Console.WriteLine($"  [DELETE]  Article #{deleteId} - {(deleted ? "SUCCESS" : "FAILED")}");
                        break;

                    case "CreateOrder":
                        var orderData = JsonSerializer.Deserialize<OrderData>(action.Data.GetRawText(), jsonOptions);
                        var order = new Order
                        {
                            OrderList = orderData!.OrderItems.Select(i => new OrderItem
                            {
                                ArticleId = i.ArticleId,
                                Quantity = i.Quantity
                            }).ToList()
                        };
                        var createdOrder = await client.CreateOrderAsync(order);
                        lastOrderId = createdOrder.Id;
                        Console.WriteLine($"  [ORDER]   Created Order #{createdOrder.Id} with {createdOrder.OrderList.Count} items - Total: R{createdOrder.TotalAmount:N2}");
                        break;

                    case "CheckoutOrder":
                        if (lastOrderId.HasValue)
                        {
                            var checkedOut = await client.CheckoutOrderAsync(lastOrderId.Value);
                            Console.WriteLine($"  [CHECKOUT] Order #{checkedOut.Id} - Status: {checkedOut.Status}");
                        }
                        break;

                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error thrown: {ex.Message}");
            }
        }
        return lastArticleId;
    }

    static async Task<Order> CreateFinalOrder(OrderManagementClient client)
    {
        var order = new Order
        {
            OrderList = new List<OrderItem>
            {
                new OrderItem { ArticleId = 1, Quantity = 2 },
                new OrderItem { ArticleId = 2, Quantity = 1 },
                new OrderItem { ArticleId = 3, Quantity = 4 },
                new OrderItem { ArticleId = 4, Quantity = 3 },
                new OrderItem { ArticleId = 5, Quantity = 1 }
            }
        };

        var createdOrder = await client.CreateOrderAsync(order);
        Console.WriteLine($"Created a new order with ID: {createdOrder.Id}");

        var finalOrder = await client.CheckoutOrderAsync(createdOrder.Id);
        Console.WriteLine($"Successfully checked out order with ID: {finalOrder.Id}");

        return finalOrder;
    }
}