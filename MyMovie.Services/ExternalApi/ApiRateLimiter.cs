namespace MyMovie.Services.ExternalApi
{
    /// <summary>
    /// Ограничитель частоты запросов к API
    /// </summary>
    public class ApiRateLimiter
    {
        private readonly SemaphoreSlim _semaphore;
        private readonly Queue<DateTime> _requestTimes;
        private readonly int _maxRequestsPerSecond;
        private readonly object _lock = new object();

        public ApiRateLimiter(int maxRequestsPerSecond = 40)
        {
            _maxRequestsPerSecond = maxRequestsPerSecond;
            _semaphore = new SemaphoreSlim(1, 1);
            _requestTimes = new Queue<DateTime>();
        }

        /// <summary>
        /// Ожидать доступного слота для запроса
        /// </summary>
        public async Task WaitAsync()
        {
            await _semaphore.WaitAsync();

            try
            {
                lock (_lock)
                {
                    var now = DateTime.UtcNow;

                    // Удаляем запросы старше 1 секунды
                    while (_requestTimes.Count > 0 && (now - _requestTimes.Peek()).TotalSeconds >= 1)
                    {
                        _requestTimes.Dequeue();
                    }

                    // Если превышен лимит, ждем
                    if (_requestTimes.Count >= _maxRequestsPerSecond)
                    {
                        var oldest = _requestTimes.Peek();
                        var waitTime = 1000 - (int)(now - oldest).TotalMilliseconds;

                        if (waitTime > 0)
                        {
                            Task.Delay(waitTime).Wait();
                        }

                        // Очищаем очередь
                        _requestTimes.Clear();
                    }

                    _requestTimes.Enqueue(now);
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }

        /// <summary>
        /// Получить текущую загрузку (количество запросов в последнюю секунду)
        /// </summary>
        public int GetCurrentLoad()
        {
            lock (_lock)
            {
                var now = DateTime.UtcNow;
                while (_requestTimes.Count > 0 && (now - _requestTimes.Peek()).TotalSeconds >= 1)
                {
                    _requestTimes.Dequeue();
                }
                return _requestTimes.Count;
            }
        }
    }
}
