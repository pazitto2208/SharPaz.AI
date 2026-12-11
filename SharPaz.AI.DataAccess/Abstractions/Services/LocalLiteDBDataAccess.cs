using SharPaz.AI.DataAccess.Abstractions.Repositories;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities;
using LiteDB;

namespace SharPaz.AI.DataAccess.Abstractions.Services
{
    public abstract class LocalLiteDBDataAccess<T> : IBaseRepository<T> where T : BaseEntity 
    {
        private readonly string _dataDirectoryName;
        private readonly string _databaseFileName;
        private readonly string _databaseConnectionMode;

        public LocalLiteDBDataAccess()
        {
            _dataDirectoryName = ".database";
            _databaseFileName = "lite.database.db";
            _databaseConnectionMode = "Shared";
        }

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


        private string GetDatabaseDirectory(string solutionRoot)
        {
            var databaseDirectory = Path.Combine(solutionRoot, _dataDirectoryName);

            if (!Directory.Exists(databaseDirectory))
            {
                Directory.CreateDirectory(databaseDirectory);
            }

            return databaseDirectory;
        }

        private string GetLiteDatabasePath(string databaseDirectory)
        {
            var dbPath = Path.Combine(databaseDirectory, _databaseFileName);

            if (!File.Exists(dbPath))
            {
                using var fs = File.Create(dbPath);
            }

            return dbPath;
        }

        protected LiteDatabase OpenConnection()
        {
            string solutionRoot = GetSolutionRoot();
            string databaseDirectory = GetDatabaseDirectory(solutionRoot);
            string databasePath = GetLiteDatabasePath(databaseDirectory);
            return new LiteDatabase($"Filename={databasePath};Connection={_databaseConnectionMode}");
        }

        protected static void ExecuteTransaction(LiteDatabase db, Action operation) =>
            ExecuteTransaction(db, () =>
            {
                operation();
                return true;
            });

        protected static TResult ExecuteTransaction<TResult>(LiteDatabase db, Func<TResult> operation)
        {
            db.BeginTrans();
            try
            {
                var result = operation();
                db.Commit();
                return result;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public Task<T?> GetByIdAsync(DatabaseConfiguration databaseConfiguration, Guid id, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(databaseConfiguration.TableName);
            using var db = OpenConnection();
            var collection = db.GetCollection<T>(databaseConfiguration.TableName);
            var entity = collection.FindById(id);
            return Task.FromResult<T?>(entity);
        }

        public Task<List<T>> GetAllAsync(DatabaseConfiguration databaseConfiguration, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(databaseConfiguration.TableName);
            using var db = OpenConnection();
            var collection = db.GetCollection<T>(databaseConfiguration.TableName);
            return Task.FromResult(collection.FindAll().OrderByDescending(r => r.CreatedAt).ToList());
        }

        public virtual Task InsertOneAsync(DatabaseConfiguration databaseConfiguration, T entity, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(databaseConfiguration.TableName);
            using var db = OpenConnection();
            var collection = db.GetCollection<T>(databaseConfiguration.TableName);
            collection.EnsureIndex(r => r.Id, unique: true);
            collection.Insert(entity);
            return Task.CompletedTask;
        }

        public virtual Task UpdateOneAsync(DatabaseConfiguration databaseConfiguration, T entity, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(databaseConfiguration.TableName);
            using var db = OpenConnection();
            var collection = db.GetCollection<T>(databaseConfiguration.TableName);
            collection.EnsureIndex(r => r.Id, unique: true);
            collection.Update(entity);
            return Task.CompletedTask;
        }

        public virtual Task DeleteByIdAsync(DatabaseConfiguration databaseConfiguration, Guid id, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(databaseConfiguration.TableName);
            using var db = OpenConnection();
            var collection = db.GetCollection<T>(databaseConfiguration.TableName);
            collection.Delete(id);
            return Task.CompletedTask;
        }
    }
}