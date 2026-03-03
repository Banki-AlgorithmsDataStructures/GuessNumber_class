Console.WriteLine("Define an interval");
int lower;
do
{
  Console.Write("Lower bound: ");
} while (!int.TryParse(Console.ReadLine(), out lower));

int upper;
do
{
  Console.Write("Upper bound: ");
} while (!int.TryParse(Console.ReadLine(), out upper)
          || upper <= lower);

Random rnd = new Random();
int value = rnd.Next(lower, upper);

bool correct = false;
while (!correct)
{
  int g;
  do
  {
    Console.Write(
      $"Enter a value between {lower} and {upper - 1}: ");
  } while (int.TryParse(Console.ReadLine(), out g));
  if (g == value)
    correct = true;
  else
      if (g < value)
    Console.WriteLine("Too small");
  else
    Console.WriteLine("Too lage");
}
Console.WriteLine("Correct!");
