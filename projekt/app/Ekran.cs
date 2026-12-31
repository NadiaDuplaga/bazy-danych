using Spectre.Console;

namespace Biblioteka;

static class EkranCzytelnicy
{
    public static void Pokaz()
    {
        while (true)
        {
            switch (Ui.Menu("Czytelnicy", "Lista", "Dodaj", "Edytuj", "Usuń", "Powrót"))
            {
                case "Lista": Lista(); break;
                case "Dodaj": Dodaj(); break;
                case "Edytuj": Edytuj(); break;
                case "Usuń": Usun(); break;
                default: return;
            }
            Ui.Pauza();
        }
    }

    private static void Lista()
    {
        var tabela = new Table().AddColumns("Imię i nazwisko", "E-mail", "Telefon", "Zapisany");
        foreach (var c in CzytelnicyRepo.Lista())
        {
            tabela.AddRow(
                Markup.Escape(c.PelneImie),
                Markup.Escape(c.Email),
                Markup.Escape(c.Telefon ?? "-"),
                c.DataZapisu.ToString("yyyy-MM-dd"));
        }
        AnsiConsole.Write(tabela);
    }

    private static void Dodaj()
    {
        var imie = Ui.Tekst("Imię:", 50);
        var nazwisko = Ui.Tekst("Nazwisko:", 80);
        var email = Ui.Email();
        var telefon = Ui.Telefon();

        if (!Ui.Potwierdz("Zapisać czytelnika?")) return;

        if (Ui.Sprobuj(() => CzytelnicyRepo.Dodaj(imie, nazwisko, email, telefon)))
        {
            Ui.Sukces("Dodano czytelnika.");
        }
    }

    private static void Edytuj()
    {
        var c = Wybierz("Kogo edytować?");
        if (c == null) return;

        AnsiConsole.MarkupLine("[grey]Sam Enter zostawia obecną wartość z nawiasu.[/]");
        var imie = Ui.Tekst("Imię:", 50, c.Imie);
        var nazwisko = Ui.Tekst("Nazwisko:", 80, c.Nazwisko);
        var email = Ui.Email(c.Email);
        var telefon = Ui.Telefon(c.Telefon);

        if (!Ui.Potwierdz("Zapisać zmiany?")) return;

        if (Ui.Sprobuj(() => CzytelnicyRepo.Edytuj(c.Id, imie, nazwisko, email, telefon)))
        {
            Ui.Sukces("Zapisano zmiany.");
        }
    }

    private static void Usun()
    {
        var c = Wybierz("Kogo usunąć?");
        if (c == null) return;

        if (!Ui.Potwierdz($"Na pewno usunąć: {c.PelneImie}?")) return;

        if (Ui.Sprobuj(() => CzytelnicyRepo.Usun(c.Id)))
        {
            Ui.Sukces("Usunięto czytelnika.");
        }
    }

    public static Czytelnik? Wybierz(string tytul)
    {
        return Ui.Wybierz(tytul, CzytelnicyRepo.Lista(), c => $"{c.PelneImie} ({c.Email})");
    }
}