namespace AdvancedOtusHome
{
    /// <summary>
    /// Простое хранилище ключ-значение в памяти
    /// </summary>
    public class SimpleStore : IDisposable
    {
        private readonly ReaderWriterLockSlim _lock = new();
        private long _setCount;
        private long _getCount;
        private long _deleteCount;

        private readonly Dictionary<string, byte[]> _store = new();

        /// <summary>Добавляет значение по ключу или перезаписывает существующее.</summary>
        public void Set(string key, byte[] value)
        {
            _lock.EnterWriteLock();
            try
            {
                _store[key] = value;
                Interlocked.Increment(ref _setCount);
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }

        /// <summary>Возвращает значение по ключу или <c>null</c>, если ключа нет.</summary>
        public byte[]? Get(string key)
        {
            _lock.EnterReadLock();
            try
            {
                var value = _store.GetValueOrDefault(key);
                Interlocked.Increment(ref _getCount);
                return value;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        /// <summary>Удаляет ключ и значение.</summary>
        public void Delete(string key)
        {
            _lock.EnterWriteLock();
            try
            {
                _store.Remove(key);
                Interlocked.Increment(ref _deleteCount);
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }

        public (long setCount, long getCount, long deleteCount) GetStatistics()
        {
            return (Interlocked.Read(ref _setCount),
                Interlocked.Read(ref _getCount),
                Interlocked.Read(ref _deleteCount));
        }

        public void Dispose()
        {
            _lock.Dispose();
        }
    }
}
