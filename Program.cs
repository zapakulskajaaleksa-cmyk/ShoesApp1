using System;

namespace PracticalWork1
{
   
    class Footwear
    {
        public string Manufacturer { get; set; }
        public float Size { get; set; }
        public double Price { get; set; }

        public Footwear(string manufacturer, float size, double price)
        {
            Manufacturer = manufacturer;
            Size = size;
            Price = price;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Обувь: {Manufacturer} | Размер: {Size} | Цена: {Price:F2} руб.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
           
            Console.WriteLine("Практическая работа №1 - Вариант 9\n");

            Footwear myShoes = new Footwear("Adidas", 42.5f, 8990);
            myShoes.ShowInfo();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}