TABELA RECENZJE:

CREATE TABLE recenzje (
    id          SERIAL PRIMARY KEY,
    produkt_id  INTEGER NOT NULL REFERENCES produkty(id),
    klient_id   INTEGER NOT NULL REFERENCES klienci(id),
    ocena       INTEGER NOT NULL,
    tresc       VARCHAR(500)
);

-- ocena tylko 1-5
ALTER TABLE recenzje ADD CONSTRAINT ocena_zakres CHECK (ocena BETWEEN 1 AND 5);

-- jeden klient = jedna recenzja danego produktu
ALTER TABLE recenzje ADD CONSTRAINT jedna_recenzja UNIQUE (produkt_id, klient_id);

-- min. 3 modyfikacje schematu
ALTER TABLE recenzje ADD COLUMN data_recenzji DATE DEFAULT CURRENT_DATE;
ALTER TABLE recenzje ALTER COLUMN tresc TYPE TEXT;
ALTER TABLE recenzje RENAME COLUMN tresc TO tresc_recenzji;

-- test CHECK
INSERT INTO recenzje (produkt_id, klient_id, ocena) VALUES (1, 1, 7);
-- ERROR:  new row for relation "recenzje" violates check constraint "ocena_zakres"

-- test UNIQUE
INSERT INTO recenzje (produkt_id, klient_id, ocena) VALUES (1, 1, 5);
INSERT INTO recenzje (produkt_id, klient_id, ocena) VALUES (1, 1, 4);
-- ERROR:  duplicate key value violates unique constraint "unikalna_recenzja_klient_produkt"

NORMALIZACJA:

SELECT * FROM sprzedaz_flat LIMIT 20;
SELECT COUNT(*), COUNT(DISTINCT klient_email) FROM sprzedaz_flat;

-- tabele docelowe
CREATE TABLE n_klienci (
    id        SERIAL PRIMARY KEY,
    imie      VARCHAR(50),
    nazwisko  VARCHAR(50),
    email     VARCHAR(150) UNIQUE NOT NULL,
    miasto    VARCHAR(100)
);

CREATE TABLE n_produkty (
    id         SERIAL PRIMARY KEY,
    nazwa      VARCHAR(150) UNIQUE NOT NULL,
    kategoria  VARCHAR(100),
    cena       NUMERIC(10,2)
);

CREATE TABLE n_sprzedaz (
    id              SERIAL PRIMARY KEY,
    klient_id       INTEGER NOT NULL REFERENCES n_klienci(id),
    produkt_id      INTEGER NOT NULL REFERENCES n_produkty(id),
    data_sprzedazy  DATE,
    ilosc           INTEGER
);

-- dane słownikowe bez powtórzeń
INSERT INTO n_klienci (imie, nazwisko, email, miasto)
SELECT DISTINCT klient_imie, klient_nazwisko, klient_email, klient_miasto
FROM sprzedaz_flat;

INSERT INTO n_produkty (nazwa, kategoria, cena)
SELECT DISTINCT produkt_nazwa, produkt_kategoria, produkt_cena
FROM sprzedaz_flat;

-- fakty sprzedaży
INSERT INTO n_sprzedaz (klient_id, produkt_id, data_sprzedazy, ilosc)
SELECT k.id, p.id, sf.data_sprzedazy, sf.ilosc
FROM sprzedaz_flat sf
JOIN n_klienci  k ON k.email = sf.klient_email
JOIN n_produkty p ON p.nazwa = sf.produkt_nazwa;

-- weryfikacja
SELECT COUNT(*) FROM n_sprzedaz;
SELECT COUNT(*) FROM n_klienci;
SELECT COUNT(*) FROM n_produkty;


Uzasadnienie: Dane klienta i produktu są teraz zapisane tylko raz, a tabela sprzedaży przechowuje jedynie numery klient_id i produkt_id. Zmiana e-maila klienta lub ceny produktu to poprawka jednego wiersza, więc znika anomalia aktualizacji. Nowego klienta lub produkt można dodać bez fikcyjnej sprzedaży (brak anomalii wstawiania), a usunięcie sprzedaży nie kasuje danych klienta ani produktu (brak anomalii usuwania). Klucze obce pilnują, żeby sprzedaż wskazywała istniejącego klienta i produkt.