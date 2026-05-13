using ConsoleApp4;
using System;
using System.Collections.Generic;


public class Player
{
    public string Name;
    public Stat Health;
    public Stat Mana;
    public Stat Energy;

    // Список предметів
    public List<Item> Inventory;
    private const int MaxSlots = 10;

    public Player(string name)
    {
        Name = name;
        Health = new Stat(100);
        Mana = new Stat(50);
        Energy = new Stat(80);
        Inventory = new List<Item>();
    }

    // МЕТОД ДОДАВАННЯ
    public void AddItem(Item item)
    {
        if (Inventory.Count < MaxSlots)
        {
            Inventory.Add(item);
            Console.WriteLine($"[+] Предмет '{item.Name}' додано в інвентар.");
        }
        else
        {
            Console.WriteLine($"[!] Немає місця! Інвентар заповнений ({MaxSlots}/{MaxSlots}).");
        }
    }

    public void RandomAddItem()
    {
        Random rng = new Random();
        int chance = rng.Next(1, 5);
        if (chance == 1)
            AddItem(new Item(1, "Меч"));
        else if (chance == 2)
            AddItem(new Item(2, "Зілля 1"));
        else if (chance == 3)
            AddItem(new Item(3, "Зілля 2"));
        else if (chance == 4)
            AddItem(new Item(4, "Зілля 3"));
    }

    
    public void RemoveItemById(int IdRemovedItem)
    {   
        Console.WriteLine($"Введіть ID предмета, який хочете видалити ):");
        if (IdRemovedItem >= 0 && IdRemovedItem < Inventory.Count)
        {
            Console.WriteLine($"[-] Предмет '{Inventory[IdRemovedItem].Name}' видалено.");
            Inventory.RemoveAt(IdRemovedItem);
        }
        else
        {
            Console.WriteLine($"[!] Непідходящийй ID!");
        }
    }



    // ВИВІД ІНВЕНТАРЯ В КОНСОЛЬ
    public void ShowInventory()
    {
        Console.WriteLine($"\n--- Інвентар {Name} ({Inventory.Count}/{MaxSlots}) ---");
        if (Inventory.Count == 0)
        {
            Console.WriteLine("Порожньо...");
            return;
        }

        
    }
}