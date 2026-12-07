
using System;
using System.Collections.Generic;

namespace SnowboardRentalBridge
{
    // Напрямок розташування кріплень
    public enum Direction
    {
        Left,
        Right
    }

    // Клас сноуборда
    public class SkiMuneri
    {
        public string Id { get; set; }
        public string ShoeSize { get; set; }
        public Direction Direction { get; set; }

        public SkiMuneri(
            string id,
            string shoeSize,
            Direction direction)
        {
            Id = id;
            ShoeSize = shoeSize;
            Direction = direction;
        }

        public void ShowInfo()
        {
            string directionName =
                Direction == Direction.Left
                    ? "ліворуч"
                    : "праворуч";

            Console.WriteLine($"Фірма/код: {Id}");
            Console.WriteLine(
                $"Розмір черевиків: {ShoeSize}");
            Console.WriteLine(
                $"Напрямок кріплень: {directionName}");
        }
    }

    // Реалізатор Bridge
    public interface IRentalService
    {
        decimal GetBoardRentalPrice();

        decimal GetEquipmentSetupPrice(
            SkiMuneri board);
    }

    // Конкретна реалізація прокату
    public class StandardRentalService : IRentalService
    {
        private const decimal BoardRentalPrice = 500m;
        private const decimal SetupPrice = 100m;

        public decimal GetBoardRentalPrice()
        {
            return BoardRentalPrice;
        }

        public decimal GetEquipmentSetupPrice(
            SkiMuneri board)
        {
            return SetupPrice;
        }
    }

    // Абстракція Bridge — замовлення прокату
    public class RentalOrder
    {
        private readonly IRentalService rentalService;

        private readonly List<SkiMuneri> boards =
            new List<SkiMuneri>();

        public RentalOrder(IRentalService rentalService)
        {
            this.rentalService = rentalService;
        }

        // Додавання сноуборда до замовлення
        public void AddBoard(SkiMuneri board)
        {
            boards.Add(board);

            Console.WriteLine(
                "Сноуборд додано до замовлення.");
        }

        // Розрахунок загальної вартості
        public decimal CalculateTotal()
        {
            decimal rentalTotal =
                boards.Count *
                rentalService.GetBoardRentalPrice();

            decimal setupTotal = 0m;

            foreach (SkiMuneri board in boards)
            {
                setupTotal +=
                    rentalService.GetEquipmentSetupPrice(board);
            }

            return rentalTotal + setupTotal;
        }

        // Перегляд замовлення
        public void ShowOrder()
        {
            if (boards.Count == 0)
            {
                Console.WriteLine(
                    "Замовлення порожнє.");

                return;
            }

            decimal rentalTotal =
                boards.Count *
                rentalService.GetBoardRentalPrice();

            decimal setupTotal = 0m;

            Console.WriteLine();
            Console.WriteLine(
                "=== СНОУБОРДИ В ЗАМОВЛЕННІ ===");

            for (int i = 0; i < boards.Count; i++)
            {
                Console.WriteLine();
                Console.WriteLine(
                    $"Сноуборд № {i + 1}");

                boards[i].ShowInfo();

                decimal setupPrice =
                    rentalService.GetEquipmentSetupPrice(
                        boards[i]);

                Console.WriteLine(
                    $"Налаштування: {setupPrice:F2} грн");

                setupTotal += setupPrice;
            }

            Console.WriteLine();
            Console.WriteLine(
                $"Кількість сноубордів: {boards.Count}");

            Console.WriteLine(
                $"Прокат: {rentalTotal:F2} грн");

            Console.WriteLine(
                $"Налаштування: {setupTotal:F2} грн");

            Console.WriteLine(
                $"Загальна вартість: " +
                $"{CalculateTotal():F2} грн");

            Console.WriteLine(
                "==============================");
        }
    }

    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding =
                System.Text.Encoding.UTF8;

            // Створення реалізації прокату
            IRentalService rentalService =
                new StandardRentalService();

            // Створення замовлення
            RentalOrder order =
                new RentalOrder(rentalService);

            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine(
                    "=== ПРОКАТ СНОУБОРДІВ ===");

                Console.WriteLine(
                    "1. Додати сноуборд");

                Console.WriteLine(
                    "2. Переглянути замовлення");

                Console.WriteLine(
                    "3. Показати ціни");

                Console.WriteLine(
                    "0. Вихід");

                Console.Write("Ваш вибір: ");

                string choice =
                    Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        AddBoard(order);
                        break;

                    case "2":
                        order.ShowOrder();
                        break;

                    case "3":
                        ShowPrices(rentalService);
                        break;

                    case "0":
                        running = false;

                        Console.WriteLine(
                            "Програму завершено.");

                        break;

                    default:
                        Console.WriteLine(
                            "Невідомий пункт меню.");

                        break;
                }
            }
        }

        // Введення та додавання сноуборда
        static void AddBoard(RentalOrder order)
        {
            Console.WriteLine();
            Console.WriteLine(
                "=== ДОДАВАННЯ СНОУБОРДА ===");

            Console.Write("Фірма або код сноуборда: ");
            string id = Console.ReadLine() ?? "";

            Console.Write("Розмір черевиків: ");
            string shoeSize = Console.ReadLine() ?? "";

            Console.WriteLine(
                "Напрямок розташування кріплень:");

            Console.WriteLine("1. Ліворуч");
            Console.WriteLine("2. Праворуч");

            Direction direction;

            while (true)
            {
                Console.Write("Ваш вибір: ");

                string choice =
                    Console.ReadLine() ?? "";

                if (choice == "1")
                {
                    direction = Direction.Left;
                    break;
                }

                if (choice == "2")
                {
                    direction = Direction.Right;
                    break;
                }

                Console.WriteLine(
                    "Введіть 1 або 2.");
            }

            SkiMuneri board = new SkiMuneri(
                id,
                shoeSize,
                direction);

            order.AddBoard(board);
        }

        // Виведення цін
        static void ShowPrices(
            IRentalService rentalService)
        {
            Console.WriteLine();
            Console.WriteLine("=== ТАРИФИ ПРОКАТУ ===");

            Console.WriteLine(
                $"Прокат одного сноуборда: " +
                $"{rentalService.GetBoardRentalPrice():F2} грн");

            Console.WriteLine(
                "Налаштування одного комплекту: " +
                "100.00 грн");
        }
    }
}
