using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
 
Dictionary<int, string> Unidade = new Dictionary<int, string>()
{
    {0, ""},
    { 1, "I" },
    { 2, "II" },
    { 3, "III" },
    { 4, "IV"},
    { 5, "V" },
    { 6, "IV" },
    { 7, "VII" },
    {8, "VII"},
    {9, "IX"},
    {  10, "X"}
};
 
Dictionary<int, string> Dezena = new Dictionary<int, string>()
{
 
    { 2, "XX"},
    { 3, "XXX" },
    { 4, "XL" },
    { 5, "L"},
    { 6, "LX"},
    { 7, "LXX"},
    { 8, "XC"},
    { 9, "XC"},
 
};
 
Dictionary<int, string> Centena = new Dictionary<int, string>()
{
    { 2, "CC"},
    { 3, "CCC" },
    { 4, "CD" },
    { 5, "D"},
    { 6, "DC"},
    { 7, "DCC"},
    { 8, "DCCC"},
    { 9, "CM"},
};
 
int numConvert = 1000;
int unidade = numConvert % 10;
int centena = numConvert / 100 % 10;
int dezena = numConvert % 100 % 10;
 
if (numConvert <= 10)
{
    Console.WriteLine($"O Numero é {Unidade[numConvert]}");
}
 
else if (numConvert <= 99)
{
 
    Console.Write($"O Numero é {Dezena[dezena]}");
    Console.Write($"{Unidade[unidade]}");
}

if (numConvert == 100)
{
    Console.Write($"O Numero é C");
}

 
else if (numConvert <= 999)
{
    Console.Write($"O Numero é {Centena[centena]}");
    Console.Write($"{Dezena[dezena]}");
    Console.Write($"{Unidade[unidade]}");
}

if (numConvert == 1000)
{
    Console.Write($"O Numero é M");
}
