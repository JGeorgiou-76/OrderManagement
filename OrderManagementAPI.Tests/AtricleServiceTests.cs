using OrderManagementAPI.Interfaces;
using OrderManagementAPI.Services;
using FluentAssertions;
using OrderManagementAPI.Models;
using Moq;
using Microsoft.Extensions.Logging;

namespace OrderManagementAPI.Tests
{
    public class AtricleServiceTests
    {
        private readonly ArticleService _articleService;
        private readonly IDataStore _dataStore;

        public AtricleServiceTests()
        {
            _dataStore = new DataStore(Mock.Of<ILogger<DataStore>>());
            _articleService = new ArticleService(_dataStore);
        }

        [Fact]
        public void GetAllArticles_ShouldReturnAllArticles()
        { 
            // Act
            var articles = _articleService.GetAllArticles().ToList();
            
            // Assert
            articles.Should().NotBeEmpty();
            articles.Should().HaveCount(5);
        }

        [Fact]
        public void Create_ShouldAddNewArticle()
        {
            // Arrange
            var newArticle = new Article
            {
                Name = "New Article",
                Description = "This is a new article",
                Price = 99.99m
            };

            // Act
            var createdArticle = _articleService.CreateArticle(newArticle);

            // Assert
            createdArticle.Id.Should().BeGreaterThan(0);
            createdArticle.Name.Should().Be("New Article");
            createdArticle.Description.Should().Be("This is a new article");
            createdArticle.Price.Should().Be(99.99m);
        }

        [Fact]
        public void Update_ShouldUpdateArticle()
        {
            // Arrange
            var article = new Article
            {
                Name = "Updated Article"
            };

            // Act
            var updatedArticle = _articleService.UpdateArticle(1, article);

            // Assert
            updatedArticle.Should().NotBeNull();
            _dataStore.Articles[1].Name.Should().Be("Updated Article");
        }

        [Fact]
        public void Delete_ShouldRemoveArticle()
        {
            // Act
            var result = _articleService.DeleteArticle(1);
            // Assert
            result.Should().BeTrue();
            _dataStore.Articles.ContainsKey(1).Should().BeFalse();
        }

        [Fact]
        public void Delete_NonExisting_ShouldReturnFalse()
        {
            // Act
            var result = _articleService.DeleteArticle(999);
            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void GetById_ShouldReturnArticle()
        {
            // Act
            var article = _articleService.GetArticleById(1);
            // Assert
            article.Should().NotBeNull();
            article!.Id.Should().Be(1);
        }

        [Fact]
        public void GetById_NonExisting()
        {
            // Act
            var article = _articleService.GetArticleById(999);
            // Assert
            article.Should().BeNull();
        }
    }
}
