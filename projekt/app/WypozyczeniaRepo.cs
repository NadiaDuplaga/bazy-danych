namespace Biblioteka;

static class WypozyczeniaRepo
{
    public static List<Wypozyczenie> Lista(bool tylkoAktywne)
    {
        return Db.Pobierz(
            """
            SELECT w.id, k.tytul, c.imie || ' ' || c.nazwisko,
                   w.data_wypozyczenia, w.termin_zwrotu, w.data_zwrotu
            FROM wypozyczenia w
            JOIN ksiazki k ON k.id = w.ksiazka_id
            JOIN czytelnicy c ON c.id = w.czytelnik_id
            WHERE NOT @tylko_aktywne OR w.data_zwrotu IS NULL
            ORDER BY w.termin_zwrotu
            """,
            w => new Wypozyczenie(
                w.GetInt32(0),
                w.GetString(1),
                w.GetString(2),
                w.GetFieldValue<DateOnly>(3),
                w.GetFieldValue<DateOnly>(4),
                w.IsDBNull(5) ? null : w.GetFieldValue<DateOnly>(5)),
            ("tylko_aktywne", tylkoAktywne));
    }

    public static void Wypozycz(int ksiazkaId, int czytelnikId, DateOnly termin)
    {
        Db.Wykonaj(
            """
            INSERT INTO wypozyczenia (ksiazka_id, czytelnik_id, termin_zwrotu)
            VALUES (@ksiazka, @czytelnik, @termin)
            """,
            ("ksiazka", ksiazkaId), ("czytelnik", czytelnikId), ("termin", termin));
    }

    public static void Zwroc(int id)
    {
        Db.Wykonaj(
            "UPDATE wypozyczenia SET data_zwrotu = CURRENT_DATE WHERE id = @id AND data_zwrotu IS NULL",
            ("id", id));
    }
}