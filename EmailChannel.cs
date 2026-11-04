using System;

namespace Practice12
{
    public class EmailChannel : NotificationChannel
    {
        // Локальная имитация доступности SMTP: реального соединения нет.
        public bool SmtpAvailable { get; set; } = true;
        public override bool IsOnline => SmtpAvailable;

        public EmailChannel(string name) : base(name) { }

        public override string FormatPayload(string rawMessage)
        {
            return base.FormatPayload(rawMessage) + "\n---\nС уважением, Почтовый Сервис";
        }

        public override bool Deliver(string recipient, string message)
        {
            if (!IsOnline || string.IsNullOrWhiteSpace(recipient) || !recipient.Contains('@'))
            {
                Console.WriteLine("Email: отправка отклонена (сервер или адрес).");
                return false;
            }
            DeliveredCount++;
            Console.WriteLine($"Email → {recipient}\n{FormatPayload(message)}");
            return true;
        }
    }
}
