# Biblioteka - aplikacja z bazą danych

Projekt zaliczeniowy z laboratorium **Bazy danych** (zajęcia 9–15).
Autorka: *[Nadia Duplaga, 46600]*

## Opis tematu

Aplikacja wspiera pracę małej biblioteki. Bibliotekarz może prowadzić katalog książek (z kategoriami i autorami), kartotekę czytelników oraz rejestrować wypożyczenia i zwroty.

Co przechowuje baza:

- **kategorie** – działy biblioteki (np. fantastyka, kryminał),
- **autorzy** – osoby, które napisały książki,
- **książki** – tytuł, ISBN, rok wydania, kategoria i liczba egzemplarzy,
- **czytelnicy** – osoby zapisane do biblioteki,
- **wypożyczenia** – kto, którą książkę, kiedy wypożyczył, do kiedy ma oddać i kiedy oddał.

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

![Diagram ERD](docs/erd.png)

Wersja online: *[link do dbdiagram.io]*

## Uruchomienie od zera

Wymagania: [Docker Desktop](https://www.docker.com/products/docker-desktop/) oraz [.NET SDK 10](https://dotnet.microsoft.com/download).

1. Sklonuj repozytorium i przejdź do katalogu projektu:
   ```bash
   git clone <adres-repozytorium>
   cd <repozytorium>/projekt
   ```
2. Utwórz plik z danymi połączenia na podstawie wzoru:
   ```bash
   copy .env.example .env        # Windows
   cp .env.example .env          # Linux / macOS
   ```
3. Uruchom bazę danych. Przy pierwszym starcie Docker sam wykona `db/schema.sql` i `db/seed.sql`:
   ```bash
   docker compose up -d
   ```
4. Uruchom aplikację:
   ```bash
   cd app
   dotnet run
   ```

Baza działa na porcie **5433** (żeby nie kolidować z bazą z laboratoriów na 5432).
Podgląd w pgAdmin: *Host* `host.docker.internal`, *Port* `5433`, użytkownik i hasło `biblioteka`.

Reset bazy do stanu początkowego (usuwa wszystkie dane i wczytuje skrypty od nowa):

```bash
docker compose down -v
docker compose up -d
```

## Funkcje aplikacji

- [ ] CRUD książek (kategoria wybierana z listy)
- [ ] CRUD czytelników
- [ ] lista książek z kategorią i autorami (`JOIN`)
- [ ] przypisywanie i usuwanie autorów książki (N:M)
- [ ] wypożyczenie i zwrot książki
- [ ] zestawienie: liczba wypożyczeń na książkę / kategorię (`GROUP BY`)
- [ ] wyszukiwanie książek po tytule lub autorze
- [ ] walidacja danych i czytelne komunikaty błędów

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
