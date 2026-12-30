using DotNetEnv;
using Npgsql;

namespace Biblioteka;

static class Db
{
    private static NpgsqlDataSource _zrodlo = null!;

    public static void Polacz()
    {
        Env.TraversePath().Load();

        var dane = new NpgsqlConnectionStringBuilder
        {
            Host = Ustawienie("DB_HOST"),
            Port = int.Parse(Ustawienie("DB_PORT")),
            Database = Ustawienie("DB_NAME"),
            Username = Ustawienie("DB_USER"),
            Password = Ustawienie("DB_PASSWORD")
        };

        _zrodlo = NpgsqlDataSource.Create(dane.ConnectionString);
    }

    public static List<T> Pobierz<T>(string sql, Func<NpgsqlDataReader, T> mapuj,
        params (string Nazwa, object? Wartosc)[] parametry)
    {
        using var polecenie = Przygotuj(sql, parametry);
        using var wiersze = polecenie.ExecuteReader();

        var wynik = new List<T>();
        while (wiersze.Read())
        {
            wynik.Add(mapuj(wiersze));
        }
        return wynik;
    }

    public static int Wykonaj(string sql, params (string Nazwa, object? Wartosc)[] parametry)
    {
        using var polecenie = Przygotuj(sql, parametry);
        return polecenie.ExecuteNonQuery();
    }

    private static NpgsqlCommand Przygotuj(string sql, (string Nazwa, object? Wartosc)[] parametry)
    {
        var polecenie = _zrodlo.CreateCommand(sql);
        foreach (var (nazwa, wartosc) in parametry)
        {
            polecenie.Parameters.AddWithValue(nazwa, wartosc ?? DBNull.Value);
        }
        return polecenie;
    }

    private static string Ustawienie(string nazwa)
    {
        return Environment.GetEnvironmentVariable(nazwa)
            ?? throw new InvalidOperationException($"Brak ustawienia {nazwa}. Sprawdź plik .env.");
    }
}