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
        TRAIN[] trains = new TRAIN[5];
        Console.WriteLine("Поездар саны: " + trains.Length);
    }
}