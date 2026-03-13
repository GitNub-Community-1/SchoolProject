string a = Console.ReadLine();
string b = Console.ReadLine();
if (a.Length == b.Length)
{
    Console.WriteLine(0);
}
else if (a.Length < b.Length)
{
    Console.WriteLine(-1);
}
else if (a.Length > b.Length)
{
    Console.WriteLine(1);
}