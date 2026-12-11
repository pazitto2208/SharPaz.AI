using SharPaz.AI.Storage.Abstractions;
using SharPaz.AI.Storage.Configurations;

namespace SharPaz.AI.Storage.Services
{
    /// <summary>
    /// Stores files locally beneath the solution's <c>.storage</c> directory.
    /// </summary>
    public class LocalStorageProvider : IStorageProvider
    {
        private readonly string _storageDirectoryName;

        /// <summary>
        /// Creates a local storage provider using the solution's <c>.storage</c> directory.
        /// </summary>
        public LocalStorageProvider()
        {
            _storageDirectoryName = ".storage";
        }

        /// <summary>
        /// Deletes a file from the specified container.
        /// </summary>
        /// <param name="apiConfiguration">Storage API configuration, unused by local storage.</param>
        /// <param name="container">The container folder name.</param>
        /// <param name="path">The relative path of the file within the container.</param>
        /// <param name="cancellationToken">Token used to cancel the operation.</param>
        public Task DeleteAsync(StorageApiConfiguration apiConfiguration, string container, string path, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var filePath = GetFilePath(container, path);
            File.Delete(filePath);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Opens a file from the specified container for reading.
        /// </summary>
        /// <param name="apiConfiguration">Storage API configuration, unused by local storage.</param>
        /// <param name="container">The container folder name.</param>
        /// <param name="path">The relative path of the file within the container.</param>
        /// <returns>A readable stream for the requested file.</returns>
        /// <param name="cancellationToken">Token used to cancel the operation.</param>
        public Task<Stream> DownloadAsync(StorageApiConfiguration apiConfiguration, string container, string path, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var filePath = GetFilePath(container, path);
            Stream stream = File.OpenRead(filePath);
            return Task.FromResult(stream);
        }

        /// <summary>
        /// Writes a stream to a file in the specified container, creating its parent folders as needed.
        /// </summary>
        /// <param name="apiConfiguration">Storage API configuration, unused by local storage.</param>
        /// <param name="containerName">The container folder name.</param>
        /// <param name="path">The relative path of the destination file within the container.</param>
        /// <param name="content">The content stream to write.</param>
        /// <param name="cancellationToken">Token used to cancel the operation.</param>
        public async Task UploadAsync(StorageApiConfiguration apiConfiguration, string containerName, string path, Stream content, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var filePath = GetFilePath(containerName, path);
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            await using var file = File.Create(filePath);
            await content.CopyToAsync(file, cancellationToken);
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

        private string GetStorageDirectory(string solutionRoot)
        {
            var storageDirectory = Path.Combine(solutionRoot, _storageDirectoryName);

            if (!Directory.Exists(storageDirectory))
            {
                Directory.CreateDirectory(storageDirectory);
            }

            return storageDirectory;
        }

        private string GetFilePath(string containerName, string path)
        {
            if (string.IsNullOrWhiteSpace(containerName) || containerName is "." or ".." ||
                containerName.IndexOfAny(['/', '\\']) >= 0 || Path.IsPathRooted(containerName))
                throw new ArgumentException("The container name must be a single folder name.", nameof(containerName));

            if (string.IsNullOrWhiteSpace(path) || Path.IsPathRooted(path))
                throw new ArgumentException("The path must be relative to the container.", nameof(path));
            
            string solutionRoot = GetSolutionRoot();
            string storageDirectory = GetStorageDirectory(solutionRoot);
            var containerPath = Path.Combine(storageDirectory, containerName);
            var filePath = Path.GetFullPath(Path.Combine(containerPath, path));
            var relativePath = Path.GetRelativePath(containerPath, filePath);
            if 
            (
                relativePath is "." or ".." 
                || relativePath.StartsWith($"..{Path.DirectorySeparatorChar}") 
                || Path.IsPathRooted(relativePath)
            )
            {
                throw new ArgumentException("The path must stay inside the container.", nameof(path));
            }

            return filePath;
        }

        #endregion
    }
}