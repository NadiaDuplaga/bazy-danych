using Spectre.Console;

namespace Biblioteka;

static class EkranWypozyczenia
{
    public static void Pokaz()
    {
        while (true)
        {
            switch (Ui.Menu("Wypożyczenia", "Aktywne", "Cała historia", "Wypożycz książkę", "Zwrot książki", "Powrót"))
            {
                case "Aktywne": Wypisz(WypozyczeniaRepo.Lista(true)); break;
                case "Cała historia": Wypisz(WypozyczeniaRepo.Lista(false)); break;
                case "Wypożycz książkę": Wypozycz(); break;
                case "Zwrot książki": Zwroc(); break;
                default: return;
            }
            Ui.Pauza();
        }
    }

    private static void Wypisz(List<Wypozyczenie> wypozyczenia)
    {
        var tabela = new Table().AddColumns("Książka", "Czytelnik", "Wypożyczono", "Termin", "Oddano");
        foreach (var w in wypozyczenia)
        {
            var termin = w.Termin.ToString("yyyy-MM-dd");
            tabela.AddRow(
                Markup.Escape(w.Tytul),
                Markup.Escape(w.Czytelnik),
                w.DataWypozyczenia.ToString("yyyy-MM-dd"),
                w.Spoznione ? $"[red]{termin} po terminie[/]" : termin,
                w.DataZwrotu?.ToString("yyyy-MM-dd") ?? "-");
        }
        AnsiConsole.Write(tabela);
    }

    private static void Wypozycz()
    {
        var czytelnik = EkranCzytelnicy.Wybierz("Kto wypożycza?");
        if (czytelnik == null) return;

        var dostepne = KsiazkiRepo.Lista().Where(k => k.Dostepne > 0).ToList();
        var ksiazka = Ui.Wybierz("Którą książkę?", dostepne, k => $"{k.Tytul} (dostępne: {k.Dostepne})");
        if (ksiazka == null) return;

        var dzis = DateOnly.FromDateTime(DateTime.Today);
        var termin = Ui.Data("Termin zwrotu (RRRR-MM-DD):", dzis, dzis.AddDays(30));

        if (Ui.Sprobuj(() => WypozyczeniaRepo.Wypozycz(ksiazka.Id, czytelnik.Id, termin)))
        {
            Ui.Sukces($"Wypożyczono: {ksiazka.Tytul} dla {czytelnik.PelneImie}.");
        }
    }

    private static void Zwroc()
    {
        var aktywne = WypozyczeniaRepo.Lista(true);
        var w = Ui.Wybierz("Które wypożyczenie zwrócić?", aktywne, x => $"{x.Tytul} - {x.Czytelnik}");
        if (w == null) return;

        if (Ui.Sprobuj(() => WypozyczeniaRepo.Zwroc(w.Id)))
        {
            Ui.Sukces($"Zwrócono: {w.Tytul}.");
        }
    }
}