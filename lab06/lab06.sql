1.
UPDATE produkty
SET ilosc_magazyn = ilosc_magazyn + 50
WHERE kategoria_id = 2;

2.
DELETE FROM pozycje_zamowien
WHERE ilosc = 1
  AND zamowienie_id IN (
      SELECT id FROM zamowienia
      WHERE data_zamowienia < CURRENT_DATE - INTERVAL '180 days'
  );

3.
BEGIN;

INSERT INTO zamowienia (klient_id, pracownik_id, status)
VALUES (1, 1, 'nowe');

INSERT INTO pozycje_zamowien (zamowienie_id, produkt_id, ilosc, cena_jednostkowa) VALUES
    ((SELECT MAX(id) FROM zamowienia), 5, 2, (SELECT cena FROM produkty WHERE id = 5)),
    ((SELECT MAX(id) FROM zamowienia), 8, 1, (SELECT cena FROM produkty WHERE id = 8));

COMMIT;

4.
SELECT k.id, k.imie, k.nazwisko
FROM klienci k
JOIN zamowienia z ON z.klient_id = k.id
LIMIT 1;

DELETE FROM klienci WHERE id = 1;
-- ERROR:  update or delete on table "klienci" violates foreign key constraint "zamowienia_klient_id_fkey" on table "zamowienia

-- Wyjaśnienie: baza odrzuciła polecenie, bo w tabeli zamowienia są wiersze wskazujące tego klienta, a klucz obcy nie ma ON DELETE CASCADE ani SET NULL — usunięcie zostawiłoby zamówienia bez właściciela.

5.
CREATE TABLE druzyny_test (id SERIAL PRIMARY KEY, nazwa VARCHAR(100));

CREATE TABLE zawodnicy_cascade (
    id SERIAL PRIMARY KEY,
    nazwisko VARCHAR(50),
    druzyna_id INTEGER REFERENCES druzyny_test(id) ON DELETE CASCADE
);

CREATE TABLE zawodnicy_setnull (
    id SERIAL PRIMARY KEY,
    nazwisko VARCHAR(50),
    druzyna_id INTEGER REFERENCES druzyny_test(id) ON DELETE SET NULL
);

INSERT INTO druzyny_test (nazwa) VALUES ('Czerwoni');  
INSERT INTO zawodnicy_cascade (nazwisko, druzyna_id) VALUES ('Nowak', 1);
INSERT INTO zawodnicy_setnull (nazwisko, druzyna_id) VALUES ('Kowalski', 1);

DELETE FROM druzyny_test WHERE id = 1;

SELECT * FROM zawodnicy_cascade;
SELECT * FROM zawodnicy_setnull;

-- Różnica: CASCADE usuwa dzieci razem z rodzicem, SET NULL zostawia dzieci, ale odpina je od rodzica.

6.
UPDATE zamowienia
SET status = 'w realizacji'
WHERE status = 'nowe'
  AND data_zamowienia < CURRENT_DATE - INTERVAL '7 days';

7.
SELECT * FROM pozycje_zamowien
WHERE produkt_id IN (SELECT id FROM produkty WHERE ilosc_magazyn < 5);

DELETE FROM pozycje_zamowien
WHERE produkt_id IN (SELECT id FROM produkty WHERE ilosc_magazyn < 5);

-- Odpowiedź: to nie jest bezpieczne — obecny stan magazynu nie ma nic wspólnego z tym, co klienci kiedyś kupili, więc kasujemy prawdziwą historię sprzedaży.

8.
SELECT COUNT(*) FROM zamowienia; -- 1001

-- udany (a)
BEGIN;
INSERT INTO zamowienia (klient_id, pracownik_id, status) VALUES (2, 1, 'nowe');
INSERT INTO pozycje_zamowien (zamowienie_id, produkt_id, ilosc, cena_jednostkowa) VALUES
    ((SELECT MAX(id) FROM zamowienia), 3, 1, 49.99),
    ((SELECT MAX(id) FROM zamowienia), 4, 2, 19.99);
COMMIT;

SELECT COUNT(*) FROM zamowienia; -- 1002

-- nieudany (b)
BEGIN;
INSERT INTO zamowienia (klient_id, pracownik_id, status) VALUES (3, 1, 'nowe');
INSERT INTO pozycje_zamowien (zamowienie_id, produkt_id, ilosc, cena_jednostkowa) VALUES
    ((SELECT MAX(id) FROM zamowienia), 99999, 1, 10.00);

-- ERROR:  insert or update on table "pozycje_zamowien" violates foreign key constraint "pozycje_zamowien_produkt_id_fkey"
ROLLBACK;

SELECT COUNT(*) FROM zamowienia; -- 1002

-- Obserwacje: W wariancie udanym (a) zamówienie i pozycje zapisały się razem. W wariancie wadliwym (b) błąd klucza obcego w pozycji spowodował, że po ROLLBACK zniknęło też samo zamówienie, choć jego INSERT się udał więc transakcja działa na zasadzie „wszystko albo nic”. Klucze obce nie pozwalają usunąć klienta z zamówieniami ani dodać pozycji z nieistniejącym produktem, więc w bazie nie powstają osierocone rekordy.
