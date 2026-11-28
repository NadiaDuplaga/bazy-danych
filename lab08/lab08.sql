-- ZADANIE 1.

CREATE TABLE listy_zyczen (
    id               SERIAL PRIMARY KEY,
    klient_id        INTEGER NOT NULL REFERENCES klienci(id),
    nazwa            VARCHAR(100) NOT NULL,
    data_utworzenia  DATE NOT NULL DEFAULT CURRENT_DATE,
    publiczna        BOOLEAN NOT NULL DEFAULT FALSE,
    UNIQUE (klient_id, nazwa)          -- klient nie ma dwoch list o tej samej nazwie
);

CREATE TABLE listy_zyczen_produkty (
    lista_id      INTEGER NOT NULL REFERENCES listy_zyczen(id) ON DELETE CASCADE,
    produkt_id    INTEGER NOT NULL REFERENCES produkty(id),
    data_dodania  DATE NOT NULL DEFAULT CURRENT_DATE,
    priorytet     INTEGER NOT NULL DEFAULT 3 CHECK (priorytet BETWEEN 1 AND 5),
    ilosc         INTEGER NOT NULL DEFAULT 1 CHECK (ilosc > 0),
    uwagi         VARCHAR(200),                 -- kolumna opcjonalna (moze byc NULL)
    PRIMARY KEY (lista_id, produkt_id)          -- ten sam produkt raz na danej liscie
);

-- ZADANIE 2.

-- 2a.
SELECT id, imie, nazwisko FROM klienci  WHERE id IN (1, 2, 3, 5, 7) ORDER BY id;
SELECT id, nazwa, cena    FROM produkty WHERE id BETWEEN 1 AND 10   ORDER BY id;

-- 2b.
INSERT INTO listy_zyczen (klient_id, nazwa, data_utworzenia, publiczna) VALUES
    (1, 'Urodziny',          '2026-10-01', TRUE),
    (1, 'Swieta',            '2026-11-15', FALSE),
    (2, 'Do domu',           '2026-09-20', TRUE),
    (3, 'Elektronika',       '2026-11-02', FALSE),
    (5, 'Prezent dla mamy',  '2026-11-20', TRUE),
    (7, 'Na pozniej',        '2026-11-25', FALSE);

-- 2c.
SELECT id, klient_id, nazwa FROM listy_zyczen ORDER BY id;

-- 2d.
INSERT INTO listy_zyczen_produkty (lista_id, produkt_id, data_dodania, priorytet, ilosc, uwagi) VALUES
    (1, 2, '2026-10-01', 1, 1, 'najwazniejszy prezent'),
    (1, 5, '2026-10-02', 3, 1, NULL),
    (1, 9, '2026-10-05', 2, 1, NULL),
    (2, 2, '2026-11-15', 2, 1, 'kolor srebrny'),
    (2, 8, '2026-11-16', 4, 2, NULL),
    (3, 6, '2026-09-20', 3, 1, NULL),
    (3, 7, '2026-09-21', 5, 1, 'jak bedzie promocja'),
    (4, 2, '2026-11-02', 1, 1, NULL),
    (4, 4, '2026-11-03', 2, 1, NULL),
    (5, 3, '2026-11-20', 1, 2, NULL);

-- ZADANIE 3.

-- 3a.
INSERT INTO listy_zyczen_produkty (lista_id, produkt_id) VALUES (1, 99999);
-- ERROR:  insert or update on table "listy_zyczen_produkty" violates foreign key
--         constraint "listy_zyczen_produkty_produkt_id_fkey"
-- DETAIL: Key (produkt_id)=(99999) is not present in table "produkty".

-- 3b.
INSERT INTO listy_zyczen (klient_id, nazwa) VALUES (99999, 'Lista widmo');
-- ERROR:  insert or update on table "listy_zyczen" violates foreign key
--         constraint "listy_zyczen_klient_id_fkey"
-- DETAIL: Key (klient_id)=(99999) is not present in table "klienci".

-- 3c.
INSERT INTO listy_zyczen_produkty (lista_id, produkt_id) VALUES (1, 2);
-- ERROR:  duplicate key value violates unique constraint "listy_zyczen_produkty_pkey"
-- DETAIL: Key (lista_id, produkt_id)=(1, 2) already exists.

-- 3d.
INSERT INTO listy_zyczen (klient_id, nazwa) VALUES (1, 'Urodziny');
-- ERROR:  duplicate key value violates unique constraint "listy_zyczen_klient_id_nazwa_key"
-- DETAIL: Key (klient_id, nazwa)=(1, Urodziny) already exists.

-- 3e.
INSERT INTO listy_zyczen_produkty (lista_id, produkt_id, priorytet) VALUES (3, 10, 9);
-- ERROR:  new row for relation "listy_zyczen_produkty" violates check
--         constraint "listy_zyczen_produkty_priorytet_check"
-- DETAIL: Failing row contains (3, 10, 2026-11-28, 9, 1, null).

-- 3f.
INSERT INTO listy_zyczen (klient_id, nazwa) VALUES (2, NULL);
-- ERROR:  null value in column "nazwa" of relation "listy_zyczen" violates
--         not-null constraint
-- (W linii DETAIL widac np. id 9 zamiast 7 - nieudane INSERT-y tez "zuzywaja"
--  numery z SERIAL, dlatego w tabeli moga pojawic sie luki w numeracji.)
--
-- Wniosek: wszystkie 6 niepoprawnych INSERT-ow zostalo odrzuconych,
-- czyli FK, PK, UNIQUE, CHECK i NOT NULL dzialaja.

-- ZADANIE 4.

-- 4a.
SELECT k.imie || ' ' || k.nazwisko AS klient,
       l.nazwa                     AS lista,
       p.nazwa                     AS produkt,
       p.cena,
       lp.priorytet
FROM listy_zyczen_produkty lp
JOIN listy_zyczen l ON l.id = lp.lista_id
JOIN produkty     p ON p.id = lp.produkt_id
JOIN klienci      k ON k.id = l.klient_id
ORDER BY klient, lista, lp.priorytet;

-- 4b.
SELECT l.nazwa                                   AS lista,
       k.imie || ' ' || k.nazwisko               AS klient,
       COUNT(lp.produkt_id)                      AS liczba_produktow,
       COALESCE(SUM(p.cena * lp.ilosc), 0)       AS wartosc_listy
FROM listy_zyczen l
JOIN klienci k                     ON k.id = l.klient_id
LEFT JOIN listy_zyczen_produkty lp ON lp.lista_id = l.id
LEFT JOIN produkty p               ON p.id = lp.produkt_id
GROUP BY l.id, l.nazwa, k.imie, k.nazwisko
ORDER BY wartosc_listy DESC;

-- 4c.
SELECT p.nazwa, COUNT(*) AS na_ilu_listach
FROM listy_zyczen_produkty lp
JOIN produkty p ON p.id = lp.produkt_id
GROUP BY p.nazwa
HAVING COUNT(*) > 1
ORDER BY na_ilu_listach DESC;