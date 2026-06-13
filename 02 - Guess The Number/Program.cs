Random rand = new Random();
int guessNum = rand.Next(1, 1000); //guess a number between 1 and a thousand.
int number = 0; //init var

//while number does not equal guessNum
while (number != guessNum)
{
    // Type your number and press enter
    Console.WriteLine("Enter number:");

    // Create a string variable and get user input from the keyboard and store it in the variable
    number = int.Parse(Console.ReadLine());

    //if number is greater than guessNum write...
    if (number > guessNum)
    {
        Console.WriteLine("number is greater than random number");
    }
    else //if number is less than guessNum write...
    {
        Console.WriteLine("number is less than random number");
    }
}

// Print the value of the variable (userName), which will display the input value
Console.WriteLine("You guessed Correctly Number is: " + guessNum);
