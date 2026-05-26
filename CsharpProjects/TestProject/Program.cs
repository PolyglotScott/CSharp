Random dice = new Random();
int roll1 = dice.Next();
int roll2 = dice.Next(101);
int roll3 = dice.Next(50, 101);

Console.WriteLine($"Roll 1: {roll1}");
Console.WriteLine($"Roll 2: {roll2}");
Console.WriteLine($"Roll 3: {roll3}");
// Output will vary each time you run the program