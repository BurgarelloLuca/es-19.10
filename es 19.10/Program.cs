namespace es_19._10
{
    internal class Program
    {
        static void Main(string[] args)
        {
          List<int> numbers = new List<int>();
            Random random = new Random();
            for (int i = 0; i < 100; i++)
            {
               numbers.Add(random.Next(10));
            }
            foreach (var number in numbers)
            {
                Console.Write(number + " ");
            }
            Console.WriteLine();
            Console.WriteLine($"{numbers.Average()}");
            int count = 0;
            foreach (var number in numbers)
            {
                if (number > numbers.Average())
                {
                    count++;
                }
            }
            Console.WriteLine($"{count}");
        }
    }
}
