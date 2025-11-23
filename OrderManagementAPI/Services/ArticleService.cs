using log4net;
using OrderManagementAPI.Interfaces;
using OrderManagementAPI.Models;

namespace OrderManagementAPI.Services
{
    public class ArticleService : IArticleService
    {
        private readonly IDataStore _dataStore;
        private readonly ILog _logger;
        private readonly object _lockObject = new object();

        public ArticleService(IDataStore dataStore)
        {
            _dataStore = dataStore;
            _logger = LogManager.GetLogger(typeof(ArticleService));
        }

        public Article CreateArticle(Article article)
        {
           lock (_lockObject)
           {
               article.Id = _dataStore.GetNextArticleId();
               _dataStore.Articles.Add(article.Id, article);
               _logger.Info($"Article created with ID: {article.Id}");
               return article;
            }
        }

        public bool DeleteArticle(long Id)
        {
            lock (_lockObject)
            {
                if (_dataStore.Articles.ContainsKey(Id))
                {
                    _dataStore.Articles.Remove(Id);
                    _logger.Info($"Article deleted with ID: {Id}");
                    return true;
                }
                else
                {
                    _logger.Warn($"Article with ID: {Id} not found");
                    return false;
                }
            }
        }

        public IEnumerable<Article> GetAllArticles()
        {
            _logger.Info("Fetching all articles");
            lock (_lockObject)
            {
                return _dataStore.Articles.Values.ToList();
            }
        }

        public Article? GetArticleById(long Id)
        {
            _logger.Info($"Fetching article with ID: {Id}");
            lock (_lockObject)
            {
                if (_dataStore.Articles.ContainsKey(Id))
                {
                    return _dataStore.Articles[Id];
                }
                else
                {
                    _logger.Warn($"Article with ID: {Id} not found");
                    return null;
                }
            }
        }

        public Article? UpdateArticle(long Id, Article article)
        {
            lock (_lockObject)
            {
                if (_dataStore.Articles.ContainsKey(Id))
                {
                    article.Id = Id;
                    _dataStore.Articles[Id] = article;
                    _logger.Info($"Article updated with ID: {Id}");
                    return article;
                }
                else
                {
                    _logger.Warn($"Article with ID: {Id} not found, Update Article failed");
                    return null;
                }
            }
        }
    }
}
