using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace OrderManagementAPI.Models
{
    public class Article
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}