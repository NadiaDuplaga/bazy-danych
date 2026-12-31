namespace Biblioteka;

static class CzytelnicyRepo
{
    public static List<Czytelnik> Lista()
    {
        return Db.Pobierz(
            """
            SELECT id, imie, nazwisko, email, telefon, data_zapisu
            FROM czytelnicy
            ORDER BY nazwisko, imie
            """,
            w => new Czytelnik(
                w.GetInt32(0),
                w.GetString(1),
                w.GetString(2),
                w.GetString(3),
                w.IsDBNull(4) ? null : w.GetString(4),
                w.GetFieldValue<DateOnly>(5)));
    }

    public static void Dodaj(string imie, string nazwisko, string email, string? telefon)
    {
        Db.Wykonaj(
            """
            INSERT INTO czytelnicy (imie, nazwisko, email, telefon)
            VALUES (@imie, @nazwisko, @email, @telefon)
            """,
            ("imie", imie), ("nazwisko", nazwisko), ("email", email), ("telefon", telefon));
    }

    public static void Edytuj(int id, string imie, string nazwisko, string email, string? telefon)
    {
        Db.Wykonaj(
            """
            UPDATE czytelnicy
            SET imie = @imie, nazwisko = @nazwisko, email = @email, telefon = @telefon
            WHERE id = @id
            """,
            ("id", id), ("imie", imie), ("nazwisko", nazwisko), ("email", email), ("telefon", telefon));
    }

    public static void Usun(int id)
    {
        Db.Wykonaj("DELETE FROM czytelnicy WHERE id = @id", ("id", id));
    }
}