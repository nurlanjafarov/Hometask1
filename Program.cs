namespace Hometask1_cs;

class Program
{
    static void Main(string[] args)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        #region Task1
        Console.WriteLine("============TASK1================");
        Console.WriteLine("1 ile 100 arasinda bir eded daxil edin! : ");
        int eded = Convert.ToInt32(Console.ReadLine());
        if (eded % 3 ==0 && eded % 5==0)
        {
            Console.WriteLine("FizzBuzz");
        }
        else if (eded % 3 == 0)
        {
            Console.WriteLine("Fizz");
        }
        else if (eded % 5 == 0)
        {
            Console.WriteLine("Buzz");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Demeli duzgun eded daxil etmemisiniz.Yadaki tek ededdi :)");
        }
        #endregion

        #region Task2
        Console.WriteLine("============TASK2================");
        int deyer = Convert.ToInt32(Console.ReadLine());
        int faiz = Convert.ToInt32(Console.ReadLine());
        double netice=deyer * faiz / 100.0;
        Console.WriteLine($"$Netice: {netice}");
        #endregion

        #region Task3
        Console.WriteLine("============TASK3================");
        Console.WriteLine("Fahrenheitden Celcius=1 Celciusdan Fahrenheit uchun=2");
        int secim = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Dereceni daxil edin : ");
        double derece = double.Parse(Console.ReadLine());
        if (secim == 1)
        {
            double yekun = (derece - 32) * 5 / 9;
            Console.WriteLine($"Celcius: {yekun}");
        }
        else if (secim == 2)
        {
            double yekun = (derece * 9 / 5) + 32;
            Console.WriteLine($"Fahrenheit: {yekun}");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Err404 your request is not found ");
        }
        #endregion



    }
}