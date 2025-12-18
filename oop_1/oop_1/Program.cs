using System;

namespace PhoneDemo
{
    // Класс Телефон
    class Phone
    {
        // Атрибуты
        public string Brand { get; set; }
        public string SerialNumber { get; set; }
        public int BatteryLevel { get; private set; }

        // Конструктор
        public Phone(string brand, string serialNumber, int batteryLevel)
        {
            Brand = brand;
            SerialNumber = serialNumber;
            BatteryLevel = batteryLevel;
        }

        // Метод зарядки батареи
        public void ChargeBattery(int amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("Нельзя зарядить батарею на отрицательное значение.");
                return;
            }

            BatteryLevel += amount;

            // Ограничим заряд до 100%
            if (BatteryLevel > 100)
            {
                BatteryLevel = 100;
            }
        }

        // Переопределение метода ToString()
        public override string ToString()
        {
            return $"Бренд: {Brand}, Серийный номер: {SerialNumber}, Заряд батареи: {BatteryLevel}%";
        }
    }

    // Демонстрация работы класса
    class Program
    {
        static void Main(string[] args)
        {
            // Создание объекта телефона
            Phone phone = new Phone("Samsung", "SN123456", 40);

            // Вывод информации о телефоне
            Console.WriteLine(phone);

            // Зарядка батареи
            phone.ChargeBattery(30);
            Console.WriteLine("После зарядки:");
            Console.WriteLine(phone);

            // Попытка перезарядки
            phone.ChargeBattery(50);
            Console.WriteLine("После полной зарядки:");
            Console.WriteLine(phone);
        }
    }
}
