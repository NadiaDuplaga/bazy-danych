# Biblioteka - aplikacja z bazą danych

Projekt zaliczeniowy z laboratorium **Bazy danych** (zajęcia 9–15).
Autorka: *[Nadia Duplaga, 46600]*

## Opis tematu

Aplikacja wspiera pracę małej biblioteki. Bibliotekarz może prowadzić katalog książek (z kategoriami i autorami), kartotekę czytelników oraz rejestrować wypożyczenia i zwroty.

Co przechowuje baza:

- **kategorie** - działy biblioteki (np. fantastyka, kryminał),
- **autorzy** - osoby, które napisały książki,
- **książki** - tytuł, ISBN, rok wydania, kategoria i liczba egzemplarzy,
- **czytelnicy** - osoby zapisane do biblioteki,
- **wypożyczenia** - kto, którą książkę, kiedy wypożyczył, do kiedy ma oddać i kiedy oddał.

Związki między tabelami:

| Związek | Rodzaj | Jak zapisany |
|---|---|---|
| kategoria → książki | 1:N | `ksiazki.kategoria_id` |
| książki ↔ autorzy | N:M | tabela łącząca `ksiazki_autorzy` |
| czytelnicy ↔ książki (wypożyczenia) | N:M z historią | tabela `wypozyczenia` z własnym `id` |

Schemat jest w 3NF. Przykładowe ograniczenia: `UNIQUE` na ISBN, e-mailu czytelnika i nazwie kategorii, `CHECK` na roku wydania, liczbie egzemplarzy i datach wypożyczenia.

## Technologie

- PostgreSQL 16 w Dockerze
- C# / .NET 10, aplikacja konsolowa
- [Npgsql](https://www.npgsql.org/) – połączenie z PostgreSQL
- [Spectre.Console](https://spectreconsole.net/) – menu, listy wyboru i tabele w konsoli
- [DotNetEnv](https://github.com/tonerdo/dotnet-env) – odczyt danych połączenia z pliku `.env`

## Diagram ERD

![Diagram ERD](docs/erd.png) - tak ma być na razie

Wersja online: *[link do dbdiagram.io]* - gdy zrobię to będzie

## Funkcje aplikacji

-  CRUD książek (kategoria wybierana z listy)
-  CRUD czytelników
-  lista książek z kategorią i autorami (`JOIN`)
-  przypisywanie i usuwanie autorów książki (N:M)
-  wypożyczenie i zwrot książki
-  zestawienie: liczba wypożyczeń na książkę / kategorię (`GROUP BY`)
-  wyszukiwanie książek po tytule lub autorze
-  walidacja danych i czytelne komunikaty błędów

## Struktura katalogów

```
projekt/
├── README.md
├── docker-compose.yml
├── .env.example        # wzór danych połączenia (prawdziwy .env nie trafia do repo)
├── db/
│   ├── schema.sql      # struktura bazy
│   └── seed.sql        # dane testowe
├── docs/
│   └── erd.png         # diagram ERD
└── app/                # aplikacja C#
    ├── Biblioteka.csproj
    └── *.cs
```
