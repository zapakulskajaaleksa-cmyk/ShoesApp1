using System;

namespace PracticalWork1
{
    class Program
    {
        static void Main(string[] args)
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
    }
    }
}