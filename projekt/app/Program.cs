using System.Text;
using Biblioteka;

Console.OutputEncoding = Encoding.UTF8;

try
{
    Db.Polacz();
}
catch (Exception blad) when (blad is InvalidOperationException or FormatException)
{
    Ui.Blad(blad.Message);
    return;
}

while (true)
{
    var wybor = Ui.Menu("Biblioteka", "Książki", "Czytelnicy", "Wyjście");
    if (wybor == "Wyjście") break;

    var udaloSie = Ui.Sprobuj(() =>
    {
        switch (wybor)
        {
            case "Książki": EkranKsiazki.Pokaz(); break;
            case "Czytelnicy": EkranCzytelnicy.Pokaz(); break;
        }
    });
    if (!udaloSie) Ui.Pauza();
}