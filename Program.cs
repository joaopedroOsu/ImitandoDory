
Console.WriteLine("Tradutor de Baleiês!");
string baleies = Console.ReadLine();
baleies = baleies.ToUpper();

baleies = baleies.Replace("O", "OOOOO");
baleies = baleies.Replace("A", "AAAAA");
baleies = baleies.Replace("E", "EEEEE");
baleies = baleies.Replace("U", "UUUUU");
baleies = baleies.Replace("I", "IIIII");

Console.WriteLine(baleies);