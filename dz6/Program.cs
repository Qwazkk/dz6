class Program
{
    static void Main()
    {
        var sentence = new Sentence("Привет мир");
        Console.WriteLine(sentence[0]);
        sentence[1] = "вселенной";
        Console.WriteLine(string.Join(" ", sentence.GetWords()));

        var grid = new TemperatureGrid();
        grid[2, 3] = 25.5;
        Console.WriteLine(grid[2, 3]);

        var phoneBook = new PhoneBook();
        phoneBook.AddContact("Иванов", "123456");
        Console.WriteLine(phoneBook["Иванов"]); 
        Console.WriteLine(phoneBook["Петров"]); 

        var controller = new BitController();
        controller[0] = 1;
        controller[3] = 1;
        Console.WriteLine(controller[0]); 
        Console.WriteLine(controller[3]); 
        controller[0] = 0;
        Console.WriteLine(controller[0]); 

        var vault = new DataVault();
        vault[0] = "секрет";
        vault["1"] = "данные";
        Console.WriteLine(vault[0]); 
        Console.WriteLine(vault["1"]); 
        vault["2"] = "";
    }
}