using Calculation;

Calc calculator = new Calc();
InOut io = new InOut();

while (true)
{
    int number = io.GetNumber();

    io.Print("---------------------");
    io.Print($"Odd : {calculator.IsOdd(number)}");
    io.Print($"Even : {calculator.IsEven(number)}");
    io.Print($"Prime : {calculator.IsPrime(number)}");
    io.Print($"Palindrom : {calculator.IsPalindrom(number)}");
    io.Print("---------------------");

    Console.Write("continue (y/n): ");
    string cmd = Console.ReadLine();

    if (cmd.ToLower() != "y")
        break;
}