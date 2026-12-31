using Npgsql;

namespace Biblioteka;

static class Bledy
{
    public static string Komunikat(PostgresException blad)
    {
        return blad.SqlState switch
        {
            PostgresErrorCodes.UniqueViolation => Duplikat(blad.ConstraintName),
            PostgresErrorCodes.ForeignKeyViolation => "Nie można tego zrobić: rekord jest powiązany z innymi danymi (np. z wypożyczeniami).",
            PostgresErrorCodes.CheckViolation => "Wartość jest spoza dozwolonego zakresu.",
            PostgresErrorCodes.NotNullViolation => "Nie wypełniono wymaganego pola.",
            PostgresErrorCodes.StringDataRightTruncation => "Wpisany tekst jest za długi.",
            _ => "Baza danych odrzuciła operację."
        };
    }

    private static string Duplikat(string? ograniczenie)
    {
        return ograniczenie switch
        {
            "ksiazki_isbn_key" => "Książka z takim numerem ISBN już istnieje.",
            "czytelnicy_email_key" => "Czytelnik z takim adresem e-mail już istnieje.",
            "ksiazki_autorzy_pkey" => "Ten autor jest już przypisany do tej książki.",
            _ => "Taki rekord już istnieje."
        };
    }
}