using System;

namespace Practice12
{
    public abstract class NotificationChannel
    {
        protected string ChannelName;
        public int DeliveredCount { get; protected set; }
        public abstract bool IsOnline { get; }

        public NotificationChannel(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Нужно имя канала.", nameof(name));
            ChannelName = name;
        }

        public abstract bool Deliver(string recipient, string message);

        public virtual string FormatPayload(string rawMessage)
        {
            return $"[{ChannelName}] {rawMessage}";
        }

        public void PrintAudit()
        {
            Console.WriteLine($"Аудит [{ChannelName}]: успешно доставлено {DeliveredCount}.");
        }
    }
}
