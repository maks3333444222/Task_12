using System;

namespace Practice12
{
    public class SirenAlarmChannel : NotificationChannel
    {
        // Условные уровни учебного реле: доступно при уровне строго выше 20.
        public int RelayLevel { get; set; } = 100;
        public override bool IsOnline => RelayLevel > 20;

        public SirenAlarmChannel() : base("Звуковая Сирена") { }

        public new string FormatPayload(string rawMessage)
        {
            return "[ТРЕВОГА МЧС]: " + rawMessage.ToUpperInvariant();
        }

        public override bool Deliver(string recipient, string message)
        {
            if (!IsOnline)
            {
                Console.WriteLine("Сирена недоступна: уровень реле слишком низкий.");
                return false;
            }
            // Текстовый звуковой маркер разрешён заданием и работает без динамика.
            Console.WriteLine($"[БИП! БИП! БИП!] {FormatPayload(message)}");
            DeliveredCount++;
            return true;
        }
    }
}
