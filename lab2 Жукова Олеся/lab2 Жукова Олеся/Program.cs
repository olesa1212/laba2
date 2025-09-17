Console.WriteLine("введите двузначное число");
int n = Convert.ToInt32(Console.ReadLine());
if (n >= 10 & n <= 99 & n % 2 == 0) 
{
    n += 2;
    Console.WriteLine("Четное");
}
else 
{
    Console.WriteLine("Нечетное");
}