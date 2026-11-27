namespace AdvancedOtusHome
{
    /// <summary>
    /// Простое хранилище ключ-значение в памяти. Не потокобезопасно.
    /// </summary>
    public class SimpleStore
    {
        private readonly Dictionary<string, byte[]> _store = new();

        /// <summary>Добавляет значение по ключу или перезаписывает существующее.</summary>
        public void Set(string key, byte[] value)
        {
            _store[key] = value;
        }

        /// <summary>Возвращает значение по ключу или <c>null</c>, если ключа нет.</summary>
        public byte[]? Get(string key)
        {
            return _store.GetValueOrDefault(key);
        }

        /// <summary>Удаляет ключ и значение.</summary>
        public void Delete(string key)
        {
            _store.Remove(key);
        }
    }
}
