using System;

struct TRAIN
{
    public string Destination; // баратын пункті
    public int Number;         // поезд нөмірі
    public string Time;        // жүру уақыты
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        TRAIN[] trains = new TRAIN[5];

        // 5 поезды енгізу
        for (int i = 0; i < trains.Length; i++)
        {
            Console.WriteLine($"{i + 1}-поезд");

            Console.Write("Баратын пункті: ");
            trains[i].Destination = Console.ReadLine();

            int number;
            Console.Write("Поезд нөмірі: ");
            while (!int.TryParse(Console.ReadLine(), out number))
                Console.Write("Сан енгізіңіз: ");
            trains[i].Number = number;

            Console.Write("Жүру уақыты: ");
            trains[i].Time = Console.ReadLine();
        }

        // Поезд нөмірі бойынша көпіршікті сұрыптау
        for (int i = 0; i < trains.Length - 1; i++)
        {
            for (int j = 0; j < trains.Length - 1 - i; j++)
            {
                if (trains[j].Number > trains[j + 1].Number)
                {
                    TRAIN temp = trains[j];
                    trains[j] = trains[j + 1];
                    trains[j + 1] = temp;
                }
            }
        }

        // Кесте шығару
        Console.WriteLine();
        Console.WriteLine("Сұрыпталған кесте:");
        Console.WriteLine($"{"Пункт",-15}{"Нөмір",-10}{"Уақыты",-10}");
        for (int i = 0; i < trains.Length; i++)
        {
            Console.WriteLine($"{trains[i].Destination,-15}{trains[i].Number,-10}{trains[i].Time,-10}");
        }

        // Поезд нөмірі бойынша іздеу
        Console.WriteLine();
        int search;
        Console.Write("Іздейтін поезд нөмірі: ");
        while (!int.TryParse(Console.ReadLine(), out search))
            Console.Write("Сан енгізіңіз: ");

        bool found = false;
        for (int i = 0; i < trains.Length; i++)
        {
            if (trains[i].Number == search)
            {
                Console.WriteLine($"{trains[i].Destination,-15}{trains[i].Number,-10}{trains[i].Time,-10}");
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("табылмады");
    }
}