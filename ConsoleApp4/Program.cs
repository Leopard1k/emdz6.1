using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Random = System.Random;

namespace ConsoleApp4
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rng = new Random();
            var key = Console.ReadKey(true).Key;

            Player player = new Player("Ашотик");

            // Створюємо різні предмети
            Item sword = new Item(1, "Меч");
            Item potion = new Item(2, "Зілля 1");
            Item potion2 = new Item(3, "Зілля 2");
            Item potion3 = new Item(4, "Зілля 3");

            Console.WriteLine("Для того щоб додати рандомний предмет натисніть 1");
            Console.WriteLine("Для того щоб забити інвентар повністю натисніть 2");
            Console.WriteLine("Для того щоб подивитись інвентар натисніть 3");
            Console.WriteLine("Для того щоб видалити перший предмет натисніть 4");


            //1
            if (key == ConsoleKey.D1)
            {
                player.RandomAddItem();
            }
            // 2
            if (key == ConsoleKey.D2)
            { 
                for (int i = 0; i < 10; i++)
                {
                    int chance = rng.Next(1, 5);
                    if (chance == 1)
                        player.AddItem(sword);
                    else if (chance == 2)
                        player.AddItem(potion);
                    else if (chance == 3)
                        player.AddItem(potion2);
                    else if (chance == 4)
                        player.AddItem(potion3);
                }
            }
            //3
            if (key == ConsoleKey.D3) 
            {
                player.ShowInventory();
            }
            

            //4
            if (key == ConsoleKey.D4)
            {
                player.RemoveItemById(int.Parse(Console.ReadLine()));
            }
            

            
        }
    }
}