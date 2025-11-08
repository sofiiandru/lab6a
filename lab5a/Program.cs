//Варіант 2: Система бронювання в готелі 
using lab5a.Exceptions;
using lab5a.Interfaces;
using lab5a.Models;
using lab5a.Services;
using lab5a.Strategies;
using System;

namespace lab5a
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            var bookingService = new BookingService();
            var room1 = new StandardRoom(1, 2, 500);
            var room2 = new SuiteRoom(2, 4, 1000);
            var rooms = new List<Room> { room1, room2 };
            var hall1 = new ConferenceHall(3, "Grand Hall", 50, 300);
            var halls = new List<ConferenceHall> { hall1 };
            IPricingStrategy standardPricing = new StandardPricing();
            IPricingStrategy seasonalPricing = new SeasonalPricing();
            bool continueBooking = true;
            Console.WriteLine("Вітаємо у системі бронювання готелю!");
            while (continueBooking)
            {
                Console.WriteLine("Що ви хочете забронювати?");
                Console.WriteLine("1 — Номер");
                Console.WriteLine("2 — Конференц-зал");
                Console.Write("Введіть ваш вибір: ");
                string option = Console.ReadLine()!.Trim();
                if (option == "1")
                {
                    Console.WriteLine("Доступні кімнати:");
                    foreach (var room in rooms)
                        Console.WriteLine($"{room.Id} — {room.GetType().Name} на {room.Capacity} осіб, {room.PricePerNight} грн/ніч");

                    Console.Write("Введіть номер кімнати для бронювання: ");
                    if (!int.TryParse(Console.ReadLine(), out int roomId) || rooms.All(r => r.Id != roomId))
                    {
                        Console.WriteLine("Невірний ввід або такої кімнати немає.\n");
                        continue;
                    }
                    Room selectedRoom = rooms.Find(r => r.Id == roomId);
                    try
                    {
                        Console.Write("Введіть дату заселення (рррр-мм-дд): ");
                        DateOnly startDate = DateOnly.Parse(Console.ReadLine()!);

                        Console.Write("Введіть дату виїзду (рррр-мм-дд): ");
                        DateOnly endDate = DateOnly.Parse(Console.ReadLine());
                        bookingService.BookRoom(selectedRoom, startDate, endDate);
                    }
                    catch (AssetAlreadyBookedException ex)
                    {
                        Console.WriteLine($"Помилка бронювання: {ex.Message}");
                    }
                    catch (IncompatibleStrategyException ex)
                    {
                        Console.WriteLine($"Помилка ціноутворення: {ex.Message}");
                    }
                    catch
                    {
                        Console.WriteLine("Невірний формат дати. Використовуйте рррр-мм-дд.");
                    }
                }
                else if (option == "2")
                {
                    Console.WriteLine("Доступні конференц-зали:");
                    foreach (var hall in halls)
                        Console.WriteLine($"{hall.Id} — {hall.Name}, {hall.Capacity} місць, {hall.HourlyRate} грн/год");

                    Console.Write("Введіть Id залу для бронювання: ");
                    if (!int.TryParse(Console.ReadLine(), out int hallId) || halls.All(h => h.Id != hallId))
                    {
                        Console.WriteLine("Невірний ввід або такого залу немає.\n");
                        continue;
                    }

                    ConferenceHall selectedHall = halls.Find(h => h.Id == hallId);

                    try
                    {
                        Console.Write("Введіть дату та час початку бронювання (рррр-мм-дд ГГ:хх): ");
                        DateTime startDateTime = DateTime.Parse(Console.ReadLine()!);

                        Console.Write("Введіть кількість годин: ");
                        if (!int.TryParse(Console.ReadLine(), out int hours) || hours < 1)
                        {
                            Console.WriteLine("Невірна кількість годин.");
                            continue;
                        }

                        bookingService.BookHall(selectedHall, startDateTime, hours);
                    }
                    catch (AssetAlreadyBookedException ex)
                    {
                        Console.WriteLine($"Помилка бронювання: {ex.Message}");
                    }
                    catch (IncompatibleStrategyException ex)
                    {
                        Console.WriteLine($"Помилка ціноутворення: {ex.Message}");
                    }
                    catch
                    {
                        Console.WriteLine("Невірний формат дати/часу. Використовуйте рррр-мм-дд ГГ:хх.");
                    }
                }
                else
                {
                    Console.WriteLine("Невірна опція.\n");
                    continue;
                }

                Console.Write("\nБажаєте зробити ще одне бронювання? (так/ні): ");
                string answer = Console.ReadLine()!.Trim().ToLower();
                continueBooking = answer == "так";
            }
            Console.WriteLine("\nСписок всіх бронювань:");
            foreach (var booking in bookingService.GetAllBookings())
            {
                if (booking.Mode == BookingMode.ByNight)
                    Console.WriteLine($"{booking.Asset.GetType().Name} #{booking.Asset.Id}: {booking.StartDate:yyyy-MM-dd} — {booking.EndDate:yyyy-MM-dd}");
                else
                    Console.WriteLine($"{booking.Asset.Name} #{booking.Asset.Id}: {booking.StartDateTime:yyyy-MM-dd HH:mm} — {booking.EndDateTime:HH:mm}");
            }

            Console.WriteLine("\nДякуємо за користування системою. Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
            
        }
    }
}