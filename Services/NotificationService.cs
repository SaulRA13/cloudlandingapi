using System.Text;
using System.Text.Json;
using myapp.Models;

namespace myapp.Services
{
    public class NotificationService
    {
        private readonly HttpClient _httpClient;
        private readonly string? _botToken;
        private readonly string? _chatId;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(HttpClient httpClient, IConfiguration configuration, ILogger<NotificationService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _botToken = configuration["TELEGRAM_BOT_TOKEN"] ?? Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN");
            _chatId = configuration["TELEGRAM_CHAT_ID"] ?? Environment.GetEnvironmentVariable("TELEGRAM_CHAT_ID");
        }

        // Best-effort: if Telegram isn't configured or the call fails, this logs a warning
        // and returns without throwing, so a notification issue never breaks the date request flow.
        public async Task NotifyNewDateRequestAsync(DateRequest request)
        {
            if (string.IsNullOrEmpty(_botToken) || string.IsNullOrEmpty(_chatId))
            {
                _logger.LogWarning("Telegram notification skipped: TELEGRAM_BOT_TOKEN/TELEGRAM_CHAT_ID not configured.");
                return;
            }

            var textBuilder = new StringBuilder();
            textBuilder.Append("💜 ¡Nueva cita registrada!\n");
            textBuilder.Append($"Actividad: {request.Activity}");
            if (!string.IsNullOrEmpty(request.Subcategory))
            {
                textBuilder.Append($" ({request.Subcategory})");
            }
            textBuilder.Append($"\nHora: {request.PickupTime}");
            if (!string.IsNullOrEmpty(request.Notes))
            {
                textBuilder.Append($"\nNota: {request.Notes}");
            }

            var url = $"https://api.telegram.org/bot{_botToken}/sendMessage";
            var payload = new { chat_id = _chatId, text = textBuilder.ToString() };

            try
            {
                var response = await _httpClient.PostAsync(
                    url,
                    new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"));

                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("Telegram notification failed: {Status} {Body}", response.StatusCode, body);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Telegram notification threw an exception.");
            }
        }
    }
}
