using System;

namespace Practice12
{
    public class TelegramChannel : NotificationChannel
    {
        private readonly string _botToken;
        public override bool IsOnline => true;

        public TelegramChannel(string name, string botToken) : base(name)
        {
            if (string.IsNullOrWhiteSpace(botToken)) throw new ArgumentException("Нужен учебный токен.", nameof(botToken));
            _botToken = botToken;
        }

        public override bool Deliver(string recipient, string message)
        {
            // Длина проверяется у исходного сообщения, до добавления префикса.
            if (!IsOnline || string.IsNullOrWhiteSpace(_botToken) ||
                string.IsNullOrWhiteSpace(recipient) || !recipient.StartsWith('@') ||
                message == null || message.Length > 100)
            {
                Console.WriteLine("Telegram: отправка отклонена (адрес должен начинаться с @, длина <= 100).");
                return false;
            }
            DeliveredCount++;
            Console.WriteLine($"Telegram → {recipient} | Markdown | {message.Length}/100 символов\n{FormatPayload(message)}");
            return true;
        }
    }
}
