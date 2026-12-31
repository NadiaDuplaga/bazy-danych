using System.Net.Mail;
using System.Text.RegularExpressions;
using Npgsql;
using Spectre.Console;

namespace Biblioteka;

static class Ui
{

    public static string Menu(string tytul, params string[] opcje)
    {
        AnsiConsole.Clear();
        return AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title($"[bold blue]{Markup.Escape(tytul)}[/]")
            .AddChoices(opcje));
    }

    public static T? Wybierz<T>(string tytul, List<T> lista, Func<T, string> opis) where T : class
    {
        const int anuluj = -1;

        var numer = AnsiConsole.Prompt(new SelectionPrompt<int>()
            .Title(Markup.Escape(tytul))
            .PageSize(12)
            .MoreChoicesText("[grey](więcej pozycji: strzałki)[/]")
            .EnableSearch()
            .SearchPlaceholderText("[grey](pisz, aby szukać)[/]")
            .UseConverter(i => i == anuluj ? "<- Anuluj" : Markup.Escape(opis(lista[i])))
            .AddChoices(Enumerable.Range(0, lista.Count))
            .AddChoices(anuluj));

        return numer == anuluj ? null : lista[numer];
    }

    public static string Tekst(string pytanie, int maksDlugosc, string? obecna = null)
    {
        return Zapytaj(pytanie, obecna, tekst =>
            string.IsNullOrWhiteSpace(tekst) ? "To pole nie może być puste."
            : tekst.Trim().Length > maksDlugosc ? $"Najwyżej {maksDlugosc} znaków."
            : null);
    }

    public static string Isbn(string? obecny = null)
    {
        return Zapytaj("ISBN (13 cyfr):", obecny, tekst =>
            Regex.IsMatch(tekst.Trim(), "^[0-9]{13}$") ? null : "ISBN musi mieć dokładnie 13 cyfr.");
    }

    public static string Email(string? obecny = null)
    {
        return Zapytaj("E-mail:", obecny, tekst =>
            tekst.Trim().Length <= 150 && MailAddress.TryCreate(tekst.Trim(), out _)
                ? null
                : "To nie jest poprawny adres e-mail.");
    }

    public static string? Telefon(string? obecny = null)
    {
        var tekst = Zapytaj("Telefon (- oznacza brak):", obecny ?? "-", t =>
            t.Trim() == "-" || Regex.IsMatch(t.Trim(), "^[+]?[0-9]{9,14}$")
                ? null
                : "Podaj od 9 do 14 cyfr albo myślnik.");
        return tekst == "-" ? null : tekst;
    }

    public static int Liczba(string pytanie, int min, int max, int? obecna = null)
    {
        var tekst = Zapytaj(pytanie, obecna?.ToString(), t =>
            int.TryParse(t, out var liczba) && liczba >= min && liczba <= max
                ? null
                : $"Podaj liczbę całkowitą od {min} do {max}.");
        return int.Parse(tekst);
    }

    public static DateOnly Data(string pytanie, DateOnly min, DateOnly domyslna)
    {
        const string format = "yyyy-MM-dd";

        var tekst = Zapytaj(pytanie, domyslna.ToString(format), t =>
            !DateOnly.TryParseExact(t.Trim(), format, out var data) ? "Podaj datę w formacie RRRR-MM-DD."
            : data < min ? $"Data nie może być wcześniejsza niż {min.ToString(format)}."
            : null);
        return DateOnly.ParseExact(tekst, format);
    }

    public static bool Potwierdz(string pytanie)
    {
        return AnsiConsole.Prompt(new ConfirmationPrompt(Markup.Escape(pytanie)) { Yes = 't', No = 'n' });
    }

    private static string Zapytaj(string pytanie, string? domyslna, Func<string, string?> sprawdz)
    {
        var pole = new TextPrompt<string>(Markup.Escape(pytanie))
            .AllowEmpty()
            .WithConverter(Markup.Escape)
            .Validate(tekst =>
            {
                var blad = sprawdz(tekst);
                return blad == null
                    ? ValidationResult.Success()
                    : ValidationResult.Error($"[red]{Markup.Escape(blad)}[/]");
            });

        if (domyslna != null)
        {
            pole.DefaultValue(domyslna);
        }
        return AnsiConsole.Prompt(pole).Trim();
    }

    public static void Sukces(string tekst) => AnsiConsole.MarkupLine($"[green]{Markup.Escape(tekst)}[/]");

    public static void Blad(string tekst) => AnsiConsole.MarkupLine($"[red]{Markup.Escape(tekst)}[/]");

    public static void Pauza()
    {
        AnsiConsole.Prompt(new TextPrompt<string>("[grey]Enter, aby wrócić do menu...[/]").AllowEmpty());
    }

    public static bool Sprobuj(Action akcja)
    {
        try
        {
            akcja();
            return true;
        }
        catch (PostgresException blad)
        {
            Blad(Bledy.Komunikat(blad));
        }
        catch (NpgsqlException)
        {
            Blad("Brak połączenia z bazą. Czy kontener działa? (docker compose up -d)");
        }
        return false;
    }
}