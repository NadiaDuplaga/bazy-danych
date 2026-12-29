CREATE TABLE kategorie (
    id     SERIAL PRIMARY KEY,
    nazwa  VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE autorzy (
    id        SERIAL PRIMARY KEY,
    imie      VARCHAR(50) NOT NULL,
    nazwisko  VARCHAR(80) NOT NULL
);

CREATE TABLE czytelnicy (
    id           SERIAL PRIMARY KEY,
    imie         VARCHAR(50)  NOT NULL,
    nazwisko     VARCHAR(80)  NOT NULL,
    email        VARCHAR(150) NOT NULL UNIQUE,
    telefon      VARCHAR(15),                          
    data_zapisu  DATE NOT NULL DEFAULT CURRENT_DATE
);

CREATE TABLE ksiazki (
    id                  SERIAL PRIMARY KEY,
    tytul               VARCHAR(200) NOT NULL,
    isbn                VARCHAR(13)  NOT NULL UNIQUE,
    rok_wydania         INTEGER NOT NULL CHECK (rok_wydania BETWEEN 1450 AND 2100),
    kategoria_id        INTEGER NOT NULL REFERENCES kategorie(id),
    liczba_egzemplarzy  INTEGER NOT NULL DEFAULT 1 CHECK (liczba_egzemplarzy >= 0)
);

CREATE TABLE ksiazki_autorzy (
    ksiazka_id  INTEGER NOT NULL REFERENCES ksiazki(id) ON DELETE CASCADE,
    autor_id    INTEGER NOT NULL REFERENCES autorzy(id),
    PRIMARY KEY (ksiazka_id, autor_id)
);

CREATE TABLE wypozyczenia (
    id                 SERIAL PRIMARY KEY,
    ksiazka_id         INTEGER NOT NULL REFERENCES ksiazki(id),
    czytelnik_id       INTEGER NOT NULL REFERENCES czytelnicy(id),
    data_wypozyczenia  DATE NOT NULL DEFAULT CURRENT_DATE,
    termin_zwrotu      DATE NOT NULL,
    data_zwrotu        DATE,                           
    CHECK (termin_zwrotu >= data_wypozyczenia),
    CHECK (data_zwrotu IS NULL OR data_zwrotu >= data_wypozyczenia)
);