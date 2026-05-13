using System;

namespace ConsoleApp4
{

    public class Item
    {
        public int Id;
        public string Name;
        //public decimal Price;

        public Item(int id, string name)
        {
            Id = id;
            Name = name;
            //Price = price;
        }

        public void Use()
        {
            Console.WriteLine($"Ви використали: {Name}");
        }
    }
}
