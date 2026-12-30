using System.Text;
using Biblioteka;

Console.OutputEncoding = Encoding.UTF8;

Db.Polacz();
var tytuly = Db.Pobierz("SELECT tytul FROM ksiazki ORDER BY tytul", w => w.GetString(0));
Console.WriteLine($"Połączono z bazą. Liczba książek: {tytuly.Count}");