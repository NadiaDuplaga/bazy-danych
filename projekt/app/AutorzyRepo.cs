using Npgsql;

namespace Biblioteka;

static class AutorzyRepo
{
    public static List<Autor> Lista()
    {
        return Db.Pobierz(
            "SELECT id, imie, nazwisko FROM autorzy ORDER BY nazwisko, imie",
            Mapuj);
    }

    public static List<Autor> AutorzyKsiazki(int ksiazkaId)
    {
        return Db.Pobierz(
            """
            SELECT a.id, a.imie, a.nazwisko
            FROM autorzy a
            JOIN ksiazki_autorzy ka ON ka.autor_id = a.id
            WHERE ka.ksiazka_id = @ksiazka
            ORDER BY a.nazwisko, a.imie
            """,
            Mapuj,
            ("ksiazka", ksiazkaId));
    }

    public static void Dodaj(string imie, string nazwisko)
    {
        Db.Wykonaj(
            "INSERT INTO autorzy (imie, nazwisko) VALUES (@imie, @nazwisko)",
            ("imie", imie), ("nazwisko", nazwisko));
    }

    public static void Przypisz(int ksiazkaId, int autorId)
    {
        Db.Wykonaj(
            "INSERT INTO ksiazki_autorzy (ksiazka_id, autor_id) VALUES (@ksiazka, @autor)",
            ("ksiazka", ksiazkaId), ("autor", autorId));
    }

    public static void Odepnij(int ksiazkaId, int autorId)
    {
        Db.Wykonaj(
            "DELETE FROM ksiazki_autorzy WHERE ksiazka_id = @ksiazka AND autor_id = @autor",
            ("ksiazka", ksiazkaId), ("autor", autorId));
    }

    private static Autor Mapuj(NpgsqlDataReader w)
    {
        return new Autor(w.GetInt32(0), w.GetString(1), w.GetString(2));
    }
}