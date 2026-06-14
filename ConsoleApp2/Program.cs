namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("შეიყვანეთ რიცხვი: ");
            int number = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{number} * {i} = {number * i}");
            }

            //davaleva2 
            Console.WriteLine("შეიყვანეთ პირამიდის სიმაღლე: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n - i; j++)
                {
                    Console.WriteLine(" ");
                }

                for (int j = 1; j <= 2 * i - 1; j++)
                {
                    Console.WriteLine("*");
                }

                Console.WriteLine();
            }

            //davaleba3 
            Console.WriteLine("შეიყვანეთ რიცხვი: ");
            n = int.Parse(Console.ReadLine());

            int sum = 0;

            for (int i = 2; i <= n; i += 2)
            {
                sum += i;
            }

            Console.WriteLine("ლუწი რიცხვების ჯამი: " + sum);

            //davaleba4 
            Random random = new Random();
            int secretNumber = random.Next(1, 101);

            Console.Write("შეიყვანეთ რიცხვი: ");
            int guess = int.Parse(Console.ReadLine());

            while (guess != secretNumber)
            {
                if (guess < secretNumber)
                {
                    Console.WriteLine("უფრო დიდი რიცხვია!");
                }
                else
                {
                    Console.WriteLine("უფრო პატარა რიცხვია!");
                }

                Console.Write("სცადეთ კიდევ: ");
                guess = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("გილოცავთ! თქვენ გამოიცანით რიცხვი.");
        } 
    }
}
