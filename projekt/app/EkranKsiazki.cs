using Spectre.Console;

namespace Biblioteka;

static class EkranKsiazki
{
    public static void Pokaz()
    {
        while (true)
        {
            switch (Ui.Menu("Książki", "Lista", "Szukaj", "Dodaj", "Edytuj", "Usuń",
                        "Przypisz autora", "Usuń autora z książki", "Nowy autor", "Powrót"))
            {
                case "Lista": Wypisz(KsiazkiRepo.Lista()); break;
                case "Szukaj": Szukaj(); break;
                case "Dodaj": Dodaj(); break;
                case "Edytuj": Edytuj(); break;
                case "Usuń": Usun(); break;
                case "Przypisz autora": PrzypiszAutora(); break;
                case "Usuń autora z książki": OdepnijAutora(); break;
                case "Nowy autor": NowyAutor(); break;
                default: return;
            }
            Ui.Pauza();
        }
    }

    private static void Wypisz(List<Ksiazka> ksiazki)
    {
        if (ksiazki.Count == 0)
        {
            Ui.Blad("Brak książek do pokazania.");
            return;
        }

        var tabela = new Table().AddColumns("Tytuł", "Autorzy", "Kategoria", "Rok", "ISBN", "Dostępne");
        foreach (var k in ksiazki)
        {
            tabela.AddRow(
                Markup.Escape(k.Tytul),
                Markup.Escape(k.Autorzy),
                Markup.Escape(k.Kategoria),
                k.RokWydania.ToString(),
                k.Isbn,
                $"{k.Dostepne} z {k.Egzemplarze}");
        }
        AnsiConsole.Write(tabela);
    }

    private static void Szukaj()
    {
        var tekst = Ui.Tekst("Fragment tytułu lub autora:", 100);
        Wypisz(KsiazkiRepo.Lista(tekst));
    }

    private static void Dodaj()
    {
        var tytul = Ui.Tekst("Tytuł:", 200);
        var isbn = Ui.Isbn();
        var rok = Ui.Liczba("Rok wydania:", 1450, 2100);
        var egzemplarze = Ui.Liczba("Liczba egzemplarzy:", 0, 1000, 1);
        var kategoria = Ui.Wybierz("Kategoria:", KsiazkiRepo.Kategorie(), k => k.Nazwa);
        if (kategoria == null) return;

        if (!Ui.Potwierdz("Zapisać książkę?")) return;

        if (Ui.Sprobuj(() => KsiazkiRepo.Dodaj(tytul, isbn, rok, kategoria.Id, egzemplarze)))
        {
            Ui.Sukces("Dodano książkę. Autora dopiszesz opcją \"Przypisz autora\".");
        }
    }

    private static void Edytuj()
    {
        var k = Wybierz("Którą książkę edytować?");
        if (k == null) return;

        AnsiConsole.MarkupLine("[grey]Sam Enter zostawia obecną wartość z nawiasu.[/]");
        var tytul = Ui.Tekst("Tytuł:", 200, k.Tytul);
        var isbn = Ui.Isbn(k.Isbn);
        var rok = Ui.Liczba("Rok wydania:", 1450, 2100, k.RokWydania);
        var egzemplarze = Ui.Liczba("Liczba egzemplarzy:", k.Wypozyczone, 1000, k.Egzemplarze);

        var kategorie = KsiazkiRepo.Kategorie().OrderByDescending(x => x.Id == k.KategoriaId).ToList();
        var kategoria = Ui.Wybierz($"Kategoria (obecna: {k.Kategoria}):", kategorie, x => x.Nazwa);
        if (kategoria == null) return;

        if (!Ui.Potwierdz("Zapisać zmiany?")) return;

        if (Ui.Sprobuj(() => KsiazkiRepo.Edytuj(k.Id, tytul, isbn, rok, kategoria.Id, egzemplarze)))
        {
            Ui.Sukces("Zapisano zmiany.");
        }
    }

    private static void Usun()
    {
        var k = Wybierz("Którą książkę usunąć?");
        if (k == null) return;

        if (!Ui.Potwierdz($"Na pewno usunąć: {k.Tytul}?")) return;

        if (Ui.Sprobuj(() => KsiazkiRepo.Usun(k.Id)))
        {
            Ui.Sukces("Usunięto książkę.");
        }
    }

    private static void PrzypiszAutora()
    {
        var k = Wybierz("Do której książki dopisać autora?");
        if (k == null) return;

        var autor = Ui.Wybierz("Autor:", AutorzyRepo.Lista(), a => a.PelneImie);
        if (autor == null) return;

        if (Ui.Sprobuj(() => AutorzyRepo.Przypisz(k.Id, autor.Id)))
        {
            Ui.Sukces($"{autor.PelneImie} - przypisano do: {k.Tytul}.");
        }
    }

    private static void OdepnijAutora()
    {
        var k = Wybierz("Z której książki usunąć autora?");
        if (k == null) return;

        var autorzy = AutorzyRepo.AutorzyKsiazki(k.Id);
        if (autorzy.Count == 0)
        {
            Ui.Blad("Ta książka nie ma przypisanych autorów.");
            return;
        }

        var autor = Ui.Wybierz("Którego autora usunąć?", autorzy, a => a.PelneImie);
        if (autor == null) return;

        if (Ui.Sprobuj(() => AutorzyRepo.Odepnij(k.Id, autor.Id)))
        {
            Ui.Sukces("Usunięto powiązanie. Autor nadal jest w bazie.");
        }
    }

    private static void NowyAutor()
    {
        var imie = Ui.Tekst("Imię autora:", 50);
        var nazwisko = Ui.Tekst("Nazwisko autora:", 80);

        if (!Ui.Potwierdz("Zapisać autora?")) return;

        if (Ui.Sprobuj(() => AutorzyRepo.Dodaj(imie, nazwisko)))
        {
            Ui.Sukces("Dodano autora.");
        }
    }

    private static Ksiazka? Wybierz(string tytul)
    {
        return Ui.Wybierz(tytul, KsiazkiRepo.Lista(), k => $"{k.Tytul} - {k.Autorzy}");
    }
}