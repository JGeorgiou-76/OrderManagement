using Microsoft.AspNetCore.Mvc;
using OrderManagementAPI.Interfaces;
using OrderManagementAPI.Models;

namespace OrderManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArticlesController : Controller
    {
        private readonly IArticleService _articleService;
        private readonly ILogger<ArticlesController> _logger;

        public ArticlesController(IArticleService articleService, ILogger<ArticlesController> logger)
        {
            _articleService = articleService;
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Article>> GetAllArticles()
        {
            try
            {
                return Ok(_articleService.GetAllArticles());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all articles");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id:long}")]
        public ActionResult<Article> GetArticleById(long id)
        {
            try
            {
                var article = _articleService.GetArticleById(id);
                if (article == null)
                {
                    return NotFound();
                }
                return Ok(article);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching article with ID: {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public ActionResult<Article> CreateArticle([FromBody] Article article)
        {
            try
            {
                if (article == null)
                {
                    return BadRequest("Article is Invalid");
                }
                var createdArticle = _articleService.CreateArticle(article);
                return CreatedAtAction(nameof(GetArticleById), new { id = createdArticle.Id }, createdArticle);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating article");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id:long}")]
        public ActionResult<Article> UpdateArticle(long id, [FromBody] Article article)
        {
            try
            {
                if (article == null)
                {
                    return BadRequest("Article is null");
                }
                var updatedArticle = _articleService.UpdateArticle(id, article);
                if (updatedArticle == null)
                {
                    return NotFound($"Article with ID: {id} not found");
                }
                return Ok(updatedArticle);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating article with ID: {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id:long}")]
        public ActionResult DeleteArticle(long id)
        {
            try
            {
                var result = _articleService.DeleteArticle(id);
                if (!result)
                {
                    return NotFound($"Article with ID: {id} not found");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting article with ID: {id}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
