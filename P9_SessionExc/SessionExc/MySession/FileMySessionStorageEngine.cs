
namespace SessionExc.MySession
{
    public class FileMySessionStorageEngine : IMySessionStorageEgine
    {
        private readonly string _directoryPath;

        public FileMySessionStorageEngine(string directory)
        {
            _directoryPath = directory;
        }
        public async Task CommitAsync(string id, Dictionary<string, byte[]> _store, CancellationToken cancellationToken)
        {
            string filePath = Path.Combine(_directoryPath, id);
            using FileStream fileStream = new FileStream(filePath, FileMode.Create);
            using StreamWriter streamWriter = new StreamWriter(fileStream);

            streamWriter.Write(System.Text.Json.JsonSerializer.Serialize(_store));
        }

        public async Task<Dictionary<string, byte[]>> LoadAsync(string id, CancellationToken cancellationToken)
        {
            string filePath = Path.Combine(_directoryPath, id);
            if (!File.Exists(filePath))
            {
                return new Dictionary<string, byte[]>();
            }
            
            using FileStream fileStream = new FileStream(filePath, FileMode.Create);
            using StreamReader streamReader = new StreamReader(fileStream);
            return System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, byte[]>>(await streamReader.ReadToEndAsync(cancellationToken)) ?? [];
        }
    }
}
