namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> arr = Console.ReadLine().Split().ToList();

            while (true)
            {
                string line = Console.ReadLine();

                if (line == "END")
                    break;

                string[] parts = line.Split();

                if (parts[0] == "Reverse" && parts.Length == 1)
                {
                    arr.Reverse();
                }
                else if (parts[0] == "Distinct" && parts.Length == 1)
                {
                    arr = arr.Distinct().ToList();
                }
                else if (parts[0] == "Replace" && parts.Length == 3)
                {
                    bool parsed = int.TryParse(parts[1], out int index);
                    string value = parts[2];

                    if (!parsed || index < 0 || index >= arr.Count)
                    {
                        Console.WriteLine("Invalid input!");
                    }
                    else
                    {
                        arr[index] = value;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid command!");
                }
            }

            Console.WriteLine(string.Join(", ", arr));
        }
    }
    }
}
