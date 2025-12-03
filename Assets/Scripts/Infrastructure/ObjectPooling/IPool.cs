namespace Infrastructure.ObjectPooling
{
    public interface IPool<T> where T : class, IPoolable
    {
        T Get();
        void Return(T item);
        void Warmup(int count);
    }
}

