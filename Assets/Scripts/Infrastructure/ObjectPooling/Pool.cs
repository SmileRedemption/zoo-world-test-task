using System;
using System.Collections.Generic;
using Gameplay.Pool;

namespace Infrastructure.ObjectPooling
{
    public class Pool<T> : IPool<T> where T : class, IPoolable
    {
        private readonly Queue<T> _available = new();
        private readonly Func<T> _factory;
        
        public Pool(Func<T> factory)
        {
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        }
        
        public void Warmup(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var item = _factory();
                item.OnDespawn();
                _available.Enqueue(item);
            }
        }
        
        public T Get()
        {
            var item = _available.Count > 0 
                ? _available.Dequeue() 
                : _factory();
            
            item.OnSpawn();
            return item;
        }
        
        public void Return(T item)
        {
            if (item == null) return;
            
            item.OnDespawn();
            _available.Enqueue(item);
        }
    }
}
