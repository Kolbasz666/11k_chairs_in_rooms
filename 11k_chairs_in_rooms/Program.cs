namespace _11k_chairs_in_rooms;

internal class Program
{
    static void Main(string[] args)
    {
        Room C19 = FileManager.ReadRoom("c19.txt");
        Console.WriteLine(C19);
    }
}
