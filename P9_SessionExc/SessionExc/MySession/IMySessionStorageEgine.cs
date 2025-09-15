

namespace SessionExc.MySession
{
    public interface IMySessionStorageEgine
    {
        Task CommitAsync(string id, Dictionary<string, byte[]> store, CancellationToken cancellationToken);
        Task<Dictionary<string, byte[]>> LoadAsync(string id, CancellationToken cancellationToken);
    }
}
