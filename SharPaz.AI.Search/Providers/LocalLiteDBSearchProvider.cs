using SharPaz.AI.Search.Abstractions;
using SharPaz.AI.Search.Configurations;
using SharPaz.AI.Search.Entities;
using SharPaz.AI.Search.Models;
using LiteDB;

namespace SharPaz.AI.Search.Services
{
    /// <summary>
    /// Provides text and vector search backed by a local LiteDB database.
    /// </summary>
    public class LocalLiteDBSearchProvider : ISearchProvider
    {
        private readonly string _searchDirectoryName;
        private readonly string _databaseFileName;
        private readonly string _databaseConnectionMode;

        /// <summary>
        /// Creates a local LiteDB search provider using the solution's <c>.search</c> directory.
        /// </summary>
        public LocalLiteDBSearchProvider
        (

        )
        {
            _searchDirectoryName = ".search";
            _databaseFileName = "lite.search.db";
            _databaseConnectionMode = "Shared";
        }

        /// <summary>
        /// Deletes documents whose parent id matches the specified parent id.
        /// </summary>
        /// <typeparam name="T">The document entity type.</typeparam>
        /// <param name="searchConfiguration">The configuration containing the index name.</param>
        /// <param name="parentId">The document parent id to delete.</param>
        public Task DeleteByParentIdAsync<T>(AISearchConfiguration searchConfiguration, Guid parentId, CancellationToken cancellationToken = default) where T : BaseDocumentEntity
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var db = GetLiteDatabaseConnection();
            var collection = db.GetCollection<T>(searchConfiguration.IndexName);
            collection.DeleteMany(doc => doc.ParentId == parentId);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Deletes the collection and all indexed documents for the configured index.
        /// </summary>
        /// <param name="searchConfiguration">The configuration containing the index name.</param>
        public Task DeleteIndexAsync(AISearchConfiguration searchConfiguration, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var db = GetLiteDatabaseConnection();
            db.DropCollection(searchConfiguration.IndexName);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Inserts or updates documents in the configured index.
        /// </summary>
        /// <typeparam name="T">The document entity type.</typeparam>
        /// <param name="searchConfiguration">The configuration containing the index name.</param>
        /// <param name="documents">The documents to insert or update.</param>
        public Task MergeOrUploadAsync<T>(AISearchConfiguration searchConfiguration, IEnumerable<T> documents, CancellationToken cancellationToken = default) where T : BaseDocumentEntity
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var db = GetLiteDatabaseConnection();
            var collection = db.GetCollection<T>(searchConfiguration.IndexName);
            collection.EnsureIndex(x => x.Id, true);
            cancellationToken.ThrowIfCancellationRequested();
            collection.Upsert(documents);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Searches document names and content for terms from the query.
        /// </summary>
        /// <typeparam name="T">The document entity type.</typeparam>
        /// <param name="searchConfiguration">The configuration containing the index name.</param>
        /// <param name="query">The text query to match.</param>
        /// <param name="top">The maximum number of results to return.</param>
        /// <param name="filters">Optional filters. This local implementation does not currently apply them.</param>
        /// <returns>Matching documents ordered by their text-match score.</returns>
        public Task<List<SearchResultModel<T>>> SearchAsync<T>(AISearchConfiguration searchConfiguration, string query, int top = 10, string[]? filters = null, CancellationToken cancellationToken = default) where T : BaseDocumentEntity
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var db = GetLiteDatabaseConnection();
            var collection = db.GetCollection<T>(searchConfiguration.IndexName);

            string[] queryTerms = query
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .SelectMany(term => term.Split(',', StringSplitOptions.RemoveEmptyEntries))
                .Select(term => term.Trim())
                .Where(term => !string.IsNullOrWhiteSpace(term))
                .Distinct()
                .ToArray();

            List<(T Document, int Score)> matches = [];
            foreach (var document in collection.FindAll())
            {
                cancellationToken.ThrowIfCancellationRequested();
                int score = 0;
                foreach (var term in queryTerms)
                {
                    if (document.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
                    {
                        score++;
                    }

                    if (document.Content.Contains(term, StringComparison.OrdinalIgnoreCase))
                    {
                        score++;
                    }
                }

                if (score > 0)
                {
                    matches.Add((document, score));
                }
            }

            cancellationToken.ThrowIfCancellationRequested();
            var results = matches
                .OrderByDescending(match => match.Score)
                .Take(top)
                .Select(match => new SearchResultModel<T>
                {
                    Document = match.Document,
                    Score = 1.0f
                })
                .ToList();

            return Task.FromResult(results);
        }

        /// <summary>
        /// Searches indexed document vectors by cosine similarity.
        /// </summary>
        /// <typeparam name="T">The document entity type.</typeparam>
        /// <param name="searchConfiguration">The configuration containing the index name.</param>
        /// <param name="vector">The query embedding.</param>
        /// <param name="top">The maximum number of results to return.</param>
        /// <param name="filters">Optional filters. This local implementation does not currently apply them.</param>
        /// <returns>Documents ordered by vector similarity.</returns>
        public Task<List<SearchResultModel<T>>> SearchAsync<T>(AISearchConfiguration searchConfiguration, float[] vector, int top = 10, string[]? filters = null, CancellationToken cancellationToken = default) where T : BaseDocumentEntity
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var db = GetLiteDatabaseConnection();
            var collection = db.GetCollection<T>(searchConfiguration.IndexName);
            List<SearchResultModel<T>> scoredResults = [];
            foreach (var document in collection.FindAll())
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (document.ContentVector is not null && document.ContentVector.Length == vector.Length)
                {
                    scoredResults.Add(new SearchResultModel<T>
                    {
                        Document = document,
                        Score = CalculateCosineSimilarity(vector, document.ContentVector)
                    });
                }
            }

            cancellationToken.ThrowIfCancellationRequested();
            scoredResults = scoredResults
                .OrderByDescending(result => result.Score)
                .Take(top)
                .ToList();

            return Task.FromResult(scoredResults);
        }

        /// <summary>
        /// Runs a text search and ranks the matching documents by vector similarity.
        /// </summary>
        /// <typeparam name="T">The document entity type.</typeparam>
        /// <param name="searchConfiguration">The configuration containing the index name.</param>
        /// <param name="query">The text query used to select candidate documents.</param>
        /// <param name="vector">The query embedding used to rank candidates.</param>
        /// <param name="top">The maximum number of results to return.</param>
        /// <param name="filters">Optional filters. This local implementation does not currently apply them.</param>
        /// <returns>Text-matching documents ordered by vector similarity.</returns>
        public async Task<List<SearchResultModel<T>>> SearchAsync<T>(AISearchConfiguration searchConfiguration, string query, float[] vector, int top = 10, string[]? filters = null, CancellationToken cancellationToken = default) where T : BaseDocumentEntity
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var db = GetLiteDatabaseConnection();

            var collection = db.GetCollection<T>(searchConfiguration.IndexName);

            var textMatches = await SearchAsync<T>(searchConfiguration, query, 100, filters, cancellationToken);

            List<SearchResultModel<T>> hybridResults = [];
            foreach (var match in textMatches)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var document = match.Document;
                if (document.ContentVector is not null && document.ContentVector.Length == vector.Length)
                {
                    hybridResults.Add(new SearchResultModel<T>
                    {
                        Document = document,
                        Score = CalculateCosineSimilarity(vector, document.ContentVector)
                    });
                }
            }

            cancellationToken.ThrowIfCancellationRequested();
            return hybridResults
                .OrderByDescending(result => result.Score)
                .Take(top)
                .ToList();
        }

        #region Helpers
        private static string GetSolutionRoot()
        {
            string[] basePaths = [Directory.GetCurrentDirectory(), AppContext.BaseDirectory];

            foreach (var basePath in basePaths)
            {
                for (var directory = new DirectoryInfo(basePath); directory != null; directory = directory.Parent)
                {
                    if (File.Exists(Path.Combine(directory.FullName, "SharPaz.AI.slnx")))
                    {
                        return directory.FullName;
                    }
                }
            }

            throw new DirectoryNotFoundException("Could not find the SharPaz.AI.slnx solution root.");
        }

        private string GetSearchDirectory(string solutionRoot)
        {
            var searchDirectory = Path.Combine(solutionRoot, _searchDirectoryName);

            if (!Directory.Exists(searchDirectory))
            {
                Directory.CreateDirectory(searchDirectory);
            }

            return searchDirectory;
        }

        private string GetLiteDatabasePath(string searchDirectory)
        {
            var dbPath = Path.Combine(searchDirectory, _databaseFileName);

            if (!File.Exists(dbPath))
            {
                using var fs = File.Create(dbPath);
            }

            return dbPath;
        }

        private LiteDatabase GetLiteDatabaseConnection()
        {
            var solutionRoot = GetSolutionRoot();
            var searchDirectory = GetSearchDirectory(solutionRoot);
            string dbPath = GetLiteDatabasePath(searchDirectory);
            return new LiteDatabase($"Filename={dbPath};Connection={_databaseConnectionMode}");
        }

        private static float CalculateCosineSimilarity(float[] vecA, float[] vecB)
        {
            float dotProduct = 0.0f;
            float normA = 0.0f;
            float normB = 0.0f;

            for (int i = 0; i < vecA.Length; i++)
            {
                dotProduct += vecA[i] * vecB[i];
                normA += vecA[i] * vecA[i];
                normB += vecB[i] * vecB[i];
            }

            if (normA == 0.0f || normB == 0.0f)
                return 0.0f;

            return dotProduct / (MathF.Sqrt(normA) * MathF.Sqrt(normB));
        }
        #endregion
    }
}