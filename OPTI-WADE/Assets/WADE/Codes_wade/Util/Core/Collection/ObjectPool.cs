using System;

namespace Forrest.Codes.Util.Core.Collection
{
    /// <summary>
    /// a pool of objects that we can pull from in order to prevent constantly reallocating new objects.
    /// </summary>
    public class ObjectPool<T> where T : new()
    {
        private int _growLimits = 30;
        private T[] _pool;
        private int _nextIndex = 0;

        /*Properties*/
        public int Length => _pool.Length;
        public int Available => _pool.Length - _nextIndex;
        public int Allocated => _nextIndex;
        
        
        public ObjectPool(int size)
        {
            Resize(size, false);
        }
        
        public ObjectPool(int size, int growLimits)
        {
            _growLimits = growLimits;
            // Initialize the pool
            Resize(size, false);
        }

        private void Resize(int size, bool isCopyExisting)
        {
            lock (this)
            {
                int count = 0;
                T[] newPool = new T[size];

                if (_pool != null && isCopyExisting)
                {
                    count = _pool.Length;
                    Array.Copy(_pool, newPool,Math.Min(count,size));
                }
                
                for (int i = count; i < size; i++)
                {
                    newPool[i] = new T();
                }
                _pool = newPool;
            }
        }

     /// <summary>
     ///  pull an item from pool or create new one 
     /// </summary>
     /// <returns></returns>
        public T Allocate()
        {
            T item = default(T);

            if (_nextIndex >= _pool.Length) 
            {
                if (_growLimits > 0)
                {
                    Resize(_pool.Length + _growLimits, true);
                }
                else
                {
                    return item;
                }
            }
            
            if (_nextIndex >= 0 && _nextIndex < _pool.Length)
            {
                item = _pool[_nextIndex];
                _nextIndex++;
            }

            return item;
        }

     /// <summary>
     ///  send an item back to the pool
     /// </summary>
     /// <param name="instance">Object to return</param>
     public void Release(T instance)
     {
         if (_nextIndex > 0)
         {
             _nextIndex--;
             _pool[_nextIndex] = instance;
         }
     }

     public void Reset()
     {
         int lLength = _growLimits;
         if (_pool != null) { lLength = _pool.Length; }
         Resize(lLength, false);
         _nextIndex = 0;
     }
     
    }
}