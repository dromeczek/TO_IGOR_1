using System.Net.Http;

namespace TO_IGOR
{
    public sealed class Rest : IRemoteRepository
    {
        private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(10) };

        public byte[] get(string URL)
        {
            // 2 próby, krótka pauza
            for (int attempt = 1; attempt <= 2; attempt++)
            {
                try
                {
                    return _http.GetByteArrayAsync(URL).GetAwaiter().GetResult();
                }
                catch (Exception ex) when (attempt < 2)
                {
                    System.Threading.Thread.Sleep(400);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Nie udało się pobrać danych z {URL}. " +
                                                        $"Sprawdź połączenie internetowe. Szczegóły: {ex.Message}", ex);
                }
            }
            throw new InvalidOperationException("Nieoczekiwany błąd pobierania.");
        }
    }
}