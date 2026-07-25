namespace helloword
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Dictionary<int, string> catmap = new Dictionary<int, string>();
            catmap.Add(60, "FA000141000;");
            catmap.Add(61, "MD1;");
            catmap.Add(62, "MD2;");
            catmap.Add(63, "ID;");

            bool futaprogram = true;

            while (futaprogram)
            {
                Console.WriteLine("\nNyomj megy MIDI-true, vagy kilép");
                string? bemenet = Console.ReadLine();

                if (bemenet == "kilép")
                {
                    futaprogram= false;
                }
                else
                {
                    bool sikerult = int.TryParse(bemenet, out int midikod);
                    if (catmap.ContainsKey(midikod))
                    {
                        string catparancs = catmap[midikod];
                        Console.WriteLine($"[KÜLDÉS] MIDI {midikod} -> CAT parancs {catparancs}");
                    }
                    else
                    {
                        Console.WriteLine($"[HIBA] A {midikod}-as gombhoz nincs CAT paracs");
                    }
                }
            }
        Console.WriteLine("A program leállt.");
        }
    }
}