namespace Biblioteka;

static class KsiazkiRepo
{
    public static List<Ksiazka> Lista(string szukaj = "")
    {
        return Db.Pobierz(
            """
            SELECT k.id, k.tytul, k.isbn, k.rok_wydania, k.kategoria_id, kat.nazwa,
                   COALESCE(string_agg(a.imie || ' ' || a.nazwisko, ', ' ORDER BY a.nazwisko), '-'),
                   k.liczba_egzemplarzy,
                   (SELECT COUNT(*) FROM wypozyczenia w
                    WHERE w.ksiazka_id = k.id AND w.data_zwrotu IS NULL)
            FROM ksiazki k
            JOIN kategorie kat ON kat.id = k.kategoria_id
            LEFT JOIN ksiazki_autorzy ka ON ka.ksiazka_id = k.id
            LEFT JOIN autorzy a ON a.id = ka.autor_id
            WHERE k.tytul ILIKE @szukaj
               OR EXISTS (SELECT 1
                          FROM ksiazki_autorzy ka2
                          JOIN autorzy a2 ON a2.id = ka2.autor_id
                          WHERE ka2.ksiazka_id = k.id
                            AND a2.imie || ' ' || a2.nazwisko ILIKE @szukaj)
            GROUP BY k.id, kat.nazwa
            ORDER BY k.tytul
            """,
            w => new Ksiazka(
                w.GetInt32(0),
                w.GetString(1),
                w.GetString(2),
                w.GetInt32(3),
                w.GetInt32(4),
                w.GetString(5),
                w.GetString(6),
                w.GetInt32(7),
                w.GetInt32(8)),
            ("szukaj", $"%{szukaj}%"));
    }

    public static List<Kategoria> Kategorie()
    {
        return Db.Pobierz(
            "SELECT id, nazwa FROM kategorie ORDER BY nazwa",
            w => new Kategoria(w.GetInt32(0), w.GetString(1)));
    }

    public static void Dodaj(string tytul, string isbn, int rok, int kategoriaId, int egzemplarze)
    {
        Db.Wykonaj(
            """
            INSERT INTO ksiazki (tytul, isbn, rok_wydania, kategoria_id, liczba_egzemplarzy)
            VALUES (@tytul, @isbn, @rok, @kategoria, @egzemplarze)
            """,
            ("tytul", tytul), ("isbn", isbn), ("rok", rok),
            ("kategoria", kategoriaId), ("egzemplarze", egzemplarze));
    }

    public static void Edytuj(int id, string tytul, string isbn, int rok, int kategoriaId, int egzemplarze)
    {
        Db.Wykonaj(
            """
            UPDATE ksiazki
            SET tytul = @tytul, isbn = @isbn, rok_wydania = @rok,
                kategoria_id = @kategoria, liczba_egzemplarzy = @egzemplarze
            WHERE id = @id
            """,
            ("id", id), ("tytul", tytul), ("isbn", isbn), ("rok", rok),
            ("kategoria", kategoriaId), ("egzemplarze", egzemplarze));
    }

    public static void Usun(int id)
    {
        Db.Wykonaj("DELETE FROM ksiazki WHERE id = @id", ("id", id));
    }
}