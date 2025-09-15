namespace Attribute
{
    public interface IUserRepository
    {
        void Add(String user);
        IEnumerable<string> Users { get; }
    }
}
