// See https://aka.ms/new-console-template for more information
using System.IO;


Console.WriteLine("Enter a number");
string number = Console.ReadLine();
File.WriteAllText("C:\\Users\\shanleyc\\Desktop\\Basic_C#_Programs\\Logs\\Log2.txt", number);

Console.WriteLine("Write another number: ");
string secondNumber = Console.ReadLine();

using (StreamWriter streamWriter = new StreamWriter("C:\\Users\\shanleyc\\Desktop\\Basic_C#_Programs\\Logs\\Log2.txt", false))
{
    streamWriter.WriteLine(secondNumber);
}
;


