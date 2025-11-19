namespace for_06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i = 0;
            do
            {
                Console.WriteLine($"外層 do-while:i={i}");
                for (int j = 0; j < 2 + i; j++)
                {
                    Console.WriteLine($"內層 for:i={j}");
                }
                i++;
            }while(i < 3);





            
        }
    }
}
