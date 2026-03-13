using System;


string input = Console.ReadLine();
string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);


int minLen = int.MaxValue;
foreach (string w in words)
{
    if (w.Length < minLen)
        minLen = w.Length;
}


bool allSame = true;
foreach (string w in words)
{
    if (w.Length != minLen)
    {
        allSame = false;
        break;
    }
}

if (allSame)
{
    Console.WriteLine("");
    return;
}

bool first = true;
foreach (string w in words)
{
    if (w.Length != minLen)
    {
        if (!first) Console.Write(" ");
        Console.Write(w);
        first = false;
    }
}