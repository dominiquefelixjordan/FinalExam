Question1();
Question2();
Question3();
Question4();
Question5();
Question6();
Question6();
Question7();
Question7();
Question8();
Question9();
Question10();
// Need to add nested loop to Question11();
Question12();
Question13();




//Methods
static void Question1()
{
    Console.WriteLine("Welcome to CSSCI 1250!");
    Console.WriteLine("My motto is \"Practice makes progress\"");
    Console.WriteLine("Time to write some code.");
}

static void Question2()
{

    string itemName = "Notebook";
int quantity = 3;
double price = 2.49;
bool inStock = true;

    Console.WriteLine($"Item: {itemName}");
    Console.WriteLine($"Quantity: {quantity}");
    Console.WriteLine($"Price: {price}");
    Console.WriteLine($"In stock: {inStock}");
}

static void Question3()
{
    Console.Write("What is your name? ");
    string name = Console.ReadLine();
    Console.Write("How old are you? ");
    int age = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine($"Hello, {name}! Next year you will be {age + 1}.");

}

static void Question4()
{
    Console.Write($"First whole number: ");
    int firstNumber = Convert.ToInt32(Console.ReadLine());
    Console.Write($"Second whole number: ");
    int secondNumber = Convert.ToInt32(Console.ReadLine());

Console.WriteLine($"{firstNumber} + {secondNumber} = {firstNumber + secondNumber}");
Console.WriteLine($"{firstNumber} - {secondNumber} = {firstNumber - secondNumber}");
Console.WriteLine($"{firstNumber} * {secondNumber} = {firstNumber * secondNumber}");
Console.WriteLine($"{firstNumber} / {secondNumber} = {firstNumber / secondNumber}");
Console.WriteLine($"{firstNumber} % {secondNumber} = {firstNumber % secondNumber}");
}

static void Question5()
{
    Console.Write($"Radius of the circle: ");
    int radius = Convert.ToInt32(Console.ReadLine());
    double area = Math.PI * Math.Pow(radius, 2);
    Console.WriteLine($"Area: {Math.Round(area,2)}");
}

static void Question6()
{
    Console.Write("Enter your score: ");
int score = Convert.ToInt32(Console.ReadLine());

    if (score >= 90)
    {
        Console.WriteLine("Your grade is A.");
    }
   
   if (score >= 80 && score < 90)
   {
    Console.WriteLine("Your grade is B.");
   }
if (score >= 70 && score < 80)
{
    Console.WriteLine("Your grade is C.");
}

if (score >= 60 && score <70)
{
    Console.WriteLine("Your grade is D.");
}
if (score < 60)
{
    Console.WriteLine("Your grade is F.");
}
}

static void Question7()
{
    Console.Write("Enter your age: ");
    int age = Convert.ToInt32(Console.ReadLine());
    if (age >= 13 && age <= 19)
    {
        Console.WriteLine("You are a teenager.");
        Console.WriteLine("You pay the regular ticket price.");
        }
    else 
    {
        Console.WriteLine("You are not a teenager.");
        }

if (age < 12 || age >= 65)
{
    Console.WriteLine("You get the discount ticket price.");
}

}

static void Question8()
{
    int attempts = 1;
    Console.Write("Enter the magic word: ");
    string magicWord = Console.ReadLine();

    while (magicWord != "please")
    {
        attempts++;
        Console.Write("Try again: ");
        magicWord = Console.ReadLine();
    
    }
    Console.WriteLine($"Correct! It took you {attempts} attempts.");
}

static void Question9()
{
    int runningTotal = 0;
    Console.Write("Enter a positive whole number: ");
    int number = Convert.ToInt32(Console.ReadLine());

for (int i=0; i <= number; i++)
    {
       runningTotal += i;
    }
Console.Write($"The sum of the numbers from 1 to {number} is {runningTotal}");
}

static void Question10()
{
string input = "y";
do
{Console.WriteLine("Enter a number: ");
   double number = Convert.ToDouble(Console.ReadLine());
    
    Console.WriteLine($"{number} doubled is {number*2}.");
    Console.Write("Go again? (y/n): ");
    input = Console.ReadLine();
    
} while (input != "n");
Console.WriteLine("Goodbye!");
}


//need to add nested loop
static void Question11()
{
    Console.Write("How many rows? ");
    int rows = Convert.ToInt32(Console.ReadLine());

    for (int i = 0; i< rows; i++)
    {int numberofStars = i;
    
    Console.WriteLine("*");
    }
}

static void Question12()
{
    Console.Write("Temperature in Celius: ");
    double celcius = Convert.ToDouble(Console.ReadLine());
    CelsiusToFarenheit(celcius);
    Console.WriteLine($"{celcius} Celsius is {CelsiusToFarenheit(celcius)} Fahrenheit");
}

static void Question13()
{
    int[] numbers = new int[5];
    
    for (int i = 0; i < numbers.Length; i++)
    {
        Console.Write($"Enter number {i+1}: ");
        numbers[i] = Convert.ToInt32(Console.ReadLine());
    }
    Console.WriteLine("In reverse order: ");
    for (int i = numbers.Length-1; i >= 0; i--)
    {
        Console.WriteLine($"{numbers[i]}");
    }
}





//method for temperature calculation
static double CelsiusToFarenheit(double celsius)
{
    double farenheit = celsius * 9 / 5 + 32;
    return farenheit;
}