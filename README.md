# Prakt-12 — Шлюз уведомлений

Практическая работа №12 «Полиморфизм в C#».

Консольная программа имитирует отправку уведомлений через Email, Telegram и звуковую сирену. Все каналы обрабатываются через абстрактный класс NotificationChannel. Программа демонстрирует abstract, virtual, override, сокрытие метода через new и подсчёт успешных доставок.

## Исходный код

### Program.cs

```csharp
using System;
using System.Text;

namespace Practice12
{
    public class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("ПРАКТИЧЕСКАЯ №12 • ШЛЮЗ УВЕДОМЛЕНИЙ");
            NotificationChannel[] channels = new NotificationChannel[3];
            channels[0] = new EmailChannel("Почта");
            channels[1] = new TelegramChannel("Telegram", "DEMO_TOKEN");
            channels[2] = new SirenAlarmChannel();
            string[] recipients = { "student@example.com", "@student", "не используется" };
            string message = "Внимание: регламентные технические работы в серверной!";

            for (int i = 0; i < channels.Length; i++)
            {
                Console.WriteLine($"\nДоступность канала: {channels[i].IsOnline}");
                bool delivered = channels[i].Deliver(recipients[i], message);
                Console.WriteLine($"Результат доставки: {delivered}");
            }

            NotificationChannel baseReference = channels[2];
            SirenAlarmChannel siren = (SirenAlarmChannel)baseReference;
            Console.WriteLine("\nЧерез NotificationChannel (базовый virtual-метод):");
            Console.WriteLine(baseReference.FormatPayload("Проверка тревоги"));
            Console.WriteLine("Через SirenAlarmChannel (метод с new):");
            Console.WriteLine(siren.FormatPayload("Проверка тревоги"));

            Console.WriteLine("\nИтоговый аудит:");
            foreach (NotificationChannel channel in channels) channel.PrintAudit();
        }
    }
}
```

### NotificationChannel.cs

```csharp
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
```

### EmailChannel.cs

```csharp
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
```

### TelegramChannel.cs

```csharp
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
```

### SirenAlarmChannel.cs

```csharp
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
```

## Скриншоты работы программы

### Скриншот 1

![Скриншот 1 — Prakt-12: код и результат выполнения](01.jpg)
