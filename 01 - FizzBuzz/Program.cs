int number = 1;
for (int i = 0; i < 100; i++)
{
    if (isDividedByBoth() == true || isDividedByFive() == true || isDividedByThree() == true)
    {
        number++;
    }
    else
    {
        Console.WriteLine(number);
        number = number + 1;
    }
}

bool isDividedByThree()
{
    if (number % 3 == 0)
    {
        Console.WriteLine("Fizz");
        return true;
    }
    else
    {
        return false;
    }
}

bool isDividedByFive()
{
    if (number % 5 == 0)
    {
        Console.WriteLine("Buzz");
        return true;
    }
    else
    {
        return false;
    }
}

bool isDividedByBoth()
{
    if (number % 5 == 0 && number % 3 == 0)
    {
        Console.WriteLine("Fizz-Buzz");
        return true;
    }
    else
    {
        return false;
    }
}
