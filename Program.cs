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
