namespace Biblioteka;

record Kategoria(int Id, string Nazwa);

record Autor(int Id, string Imie, string Nazwisko)
{
    public string PelneImie => $"{Imie} {Nazwisko}";
}

record Czytelnik(int Id, string Imie, string Nazwisko, string Email, string? Telefon, DateOnly DataZapisu)
{
    public string PelneImie => $"{Imie} {Nazwisko}";
}

record Ksiazka(int Id, string Tytul, string Isbn, int RokWydania, int KategoriaId,
    string Kategoria, string Autorzy, int Egzemplarze, int Wypozyczone)
{
    public int Dostepne => Egzemplarze - Wypozyczone;
}

record Wypozyczenie(int Id, string Tytul, string Czytelnik,
    DateOnly DataWypozyczenia, DateOnly Termin, DateOnly? DataZwrotu)
{
    public bool Spoznione => DataZwrotu == null && Termin < DateOnly.FromDateTime(DateTime.Today);
}

record PozycjaZestawienia(string Nazwa, int Liczba);