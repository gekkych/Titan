namespace Code.Core
{
    public interface ILocatorInit<T> where T : ILocator
    {
        void Initialize(T l);
    }
}