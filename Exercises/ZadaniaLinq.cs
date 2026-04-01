using LinqConsoleLab.PL.Data;
using LinqConsoleLab.PL.Models;

namespace LinqConsoleLab.PL.Exercises;

public sealed class ZadaniaLinq
{
    /// <summary>
    /// Zadanie:
    /// Wyszukaj wszystkich studentów mieszkających w Warsaw.
    /// Zwróć numer indeksu, pełne imię i nazwisko oraz miasto.
    ///
    /// SQL:
    /// SELECT NumerIndeksu, Imie, Nazwisko, Miasto
    /// FROM Studenci
    /// WHERE Miasto = 'Warsaw';
    /// </summary>
    public IEnumerable<string> Zadanie01_StudenciZWarszawy()
    {
        return DaneUczelni.Studenci
            .Where(s => s.Miasto == "Warsaw")
            .Select(s => $"{s.NumerIndeksu} {s.Imie} {s.Nazwisko} {s.Miasto}");
    }

    /// <summary>
    /// Zadanie:
    /// Przygotuj listę adresów e-mail wszystkich studentów.
    /// Użyj projekcji, tak aby w wyniku nie zwracać całych obiektów.
    ///
    /// SQL:
    /// SELECT Email
    /// FROM Studenci;
    /// </summary>
    public IEnumerable<string> Zadanie02_AdresyEmailStudentow()
    {
        return DaneUczelni.Studenci
            .Select(s => s.Email);
    }

    /// <summary>
    /// Zadanie:
    /// Posortuj studentów alfabetycznie po nazwisku, a następnie po imieniu.
    /// Zwróć numer indeksu i pełne imię i nazwisko.
    ///
    /// SQL:
    /// SELECT NumerIndeksu, Imie, Nazwisko
    /// FROM Studenci
    /// ORDER BY Nazwisko, Imie;
    /// </summary>
    public IEnumerable<string> Zadanie03_StudenciPosortowani()
    {
        return DaneUczelni.Studenci
            .OrderBy(s => s.Nazwisko)
            .ThenBy(s => s.Imie)
            .Select(s => $"{s.NumerIndeksu} {s.Imie} {s.Nazwisko}");
    }

    /// <summary>
    /// Zadanie:
    /// Znajdź pierwszy przedmiot z kategorii Analytics.
    /// Jeżeli taki przedmiot nie istnieje, zwróć komunikat tekstowy.
    ///
    /// SQL:
    /// SELECT TOP 1 Nazwa, DataStartu
    /// FROM Przedmioty
    /// WHERE Kategoria = 'Analytics';
    /// </summary>
    public IEnumerable<string> Zadanie04_PierwszyPrzedmiotAnalityczny()
    {
        var przedmiot = DaneUczelni.Przedmioty
            .FirstOrDefault(s => s.Kategoria == "Analytics");

        if (przedmiot == null)
        {
            return new List<string> { "Nie znaleziono przedmiotu" };
        }

        return new List<string>
        {
            $"{przedmiot.Nazwa} {przedmiot.DataStartu:yyyy-MM-dd}"
        };
    }

    /// <summary>
    /// Zadanie:
    /// Sprawdź, czy w danych istnieje przynajmniej jeden nieaktywny zapis.
    /// Zwróć jedno zdanie z odpowiedzią True/False albo Tak/Nie.
    ///
    /// SQL:
    /// SELECT CASE WHEN EXISTS (
    ///     SELECT 1
    ///     FROM Zapisy
    ///     WHERE CzyAktywny = 0
    /// ) THEN 1 ELSE 0 END;
    /// </summary>
    public IEnumerable<string> Zadanie05_CzyIstniejeNieaktywneZapisanie()
    {
        if (DaneUczelni.Zapisy.Any(s => s.CzyAktywny == false))
        {
            return new List<string> { "Tak" };
        }
        else
        {
            return new List<string> { "Nie" };
        }
    }

    /// <summary>
    /// Zadanie:
    /// Sprawdź, czy każdy prowadzący ma uzupełnioną nazwę katedry.
    /// Warto użyć metody, która weryfikuje warunek dla całej kolekcji.
    ///
    /// SQL:
    /// SELECT CASE WHEN COUNT(*) = COUNT(Katedra)
    /// THEN 1 ELSE 0 END
    /// FROM Prowadzacy;
    /// </summary>
    public IEnumerable<string> Zadanie06_CzyWszyscyProwadzacyMajaKatedre()
    {
        bool wszyscyMajaKatedre = DaneUczelni.Prowadzacy
            .All(s => string.IsNullOrEmpty(s.Katedra) == false);

        if (wszyscyMajaKatedre)
        {
            return new List<string> { "Tak" };
        }

        return new List<string> { "Nie" };
    }

    /// <summary>
    /// Zadanie:
    /// Policz, ile aktywnych zapisów znajduje się w systemie.
    ///
    /// SQL:
    /// SELECT COUNT(*)
    /// FROM Zapisy
    /// WHERE CzyAktywny = 1;
    /// </summary>
    public IEnumerable<string> Zadanie07_LiczbaAktywnychZapisow()
    {
        int licznik = DaneUczelni.Zapisy
            .Count(s => s.CzyAktywny == true);

        if (licznik > 0)
        {
            return new  List<string> { licznik.ToString() };
        }

        return new List<string> { "0" };
    }

    /// <summary>
    /// Zadanie:
    /// Pobierz listę unikalnych miast studentów i posortuj ją rosnąco.
    ///
    /// SQL:
    /// SELECT DISTINCT Miasto
    /// FROM Studenci
    /// ORDER BY Miasto;
    /// </summary>
    public IEnumerable<string> Zadanie08_UnikalneMiastaStudentow()
    {
        var miasta = DaneUczelni.Studenci
            .Select(s => s.Miasto)
            .Distinct()
            .OrderBy(s => s);
        
        if (miasta.Any())
        {
            return miasta;
        }
        
        return new List<string> { "Brak unikalnych miast" };
    }

    /// <summary>
    /// Zadanie:
    /// Zwróć trzy najnowsze zapisy na przedmioty.
    /// W wyniku pokaż datę zapisu, identyfikator studenta i identyfikator przedmiotu.
    ///
    /// SQL:
    /// SELECT TOP 3 DataZapisu, StudentId, PrzedmiotId
    /// FROM Zapisy
    /// ORDER BY DataZapisu DESC;
    /// </summary>
    public IEnumerable<string> Zadanie09_TrzyNajnowszeZapisy()
    {
        var zapisy = DaneUczelni.Zapisy
            .OrderByDescending(s => s.DataZapisu)
            .Take(3)
            .Select(s => $"{s.DataZapisu} {s.StudentId} {s.PrzedmiotId}");
        
        if (zapisy.Any())
        {
            return zapisy;
        }
        return new  List<string> { "Brak zapisów" };
    }

    /// <summary>
    /// Zadanie:
    /// Zaimplementuj prostą paginację dla listy przedmiotów.
    /// Załóż stronę o rozmiarze 2 i zwróć drugą stronę danych.
    ///
    /// SQL:
    /// SELECT Nazwa, Kategoria
    /// FROM Przedmioty
    /// ORDER BY Nazwa
    /// OFFSET 2 ROWS FETCH NEXT 2 ROWS ONLY;
    /// </summary>
    public IEnumerable<string> Zadanie10_DrugaStronaPrzedmiotow()
    {
        var przedmioty = DaneUczelni.Przedmioty
            .OrderBy(s => s.Nazwa)
            .Skip(2)
            .Take(2)
            .Select(s => $"{s.Nazwa} {s.Kategoria}");

        if (przedmioty.Any())
        {
            return przedmioty;
        }

        return new List<string> { "Brak przedmiotów" };
    }

    /// <summary>
    /// Zadanie:
    /// Połącz studentów z zapisami po StudentId.
    /// Zwróć pełne imię i nazwisko studenta oraz datę zapisu.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, z.DataZapisu
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId;
    /// </summary>
    public IEnumerable<string> Zadanie11_PolaczStudentowIZapisy()
    {
        var studenci = DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy,
                s => s.Id,
                p => p.StudentId,
                (s, p) => new { s.Imie, s.Nazwisko, p.DataZapisu }
            )
            .Select(s => $"{s.Imie} {s.Nazwisko} -- {s.DataZapisu}");

        if (studenci.Any())
        {
            return studenci;
        }

        return new List<string> { "Brak studentów" };
    }

    /// <summary>
    /// Zadanie:
    /// Przygotuj wszystkie pary student-przedmiot na podstawie zapisów.
    /// Użyj podejścia, które pozwoli spłaszczyć dane do jednej sekwencji wyników.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, p.Nazwa
    /// FROM Zapisy z
    /// JOIN Studenci s ON s.Id = z.StudentId
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId;
    /// </summary>
    public IEnumerable<string> Zadanie12_ParyStudentPrzedmiot()
    {
        
        var zapisy = DaneUczelni.Zapisy
            .SelectMany(s =>
                DaneUczelni.Studenci
                    .Where(p => p.Id == s.StudentId)
                    .Join(
                        DaneUczelni.Przedmioty,
                        p => s.PrzedmiotId,
                        r => r.Id,
                        (p, r) => new { p, r }
                    )
            )
            .Select(s => $"{s.p.Imie} {s.p.Nazwisko} -- {s.r.Nazwa}");

        if (zapisy.Any())
        {
            return zapisy;
        }

        return new List<string> { "Brak zapisów" };
        
    }

    /// <summary>
    /// Zadanie:
    /// Pogrupuj zapisy według przedmiotu i zwróć nazwę przedmiotu oraz liczbę zapisów.
    ///
    /// SQL:
    /// SELECT p.Nazwa, COUNT(*)
    /// FROM Zapisy z
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId
    /// GROUP BY p.Nazwa;
    /// </summary>
    public IEnumerable<string> Zadanie13_GrupowanieZapisowWedlugPrzedmiotu()
    {
        var zapisy = DaneUczelni.Zapisy
            .Join(
                DaneUczelni.Przedmioty,
                s => s.PrzedmiotId,
                p => p.Id,
                (s, p) => new { p.Nazwa }
            )
            .GroupBy(s => s.Nazwa)
            .Select(s => $"{s.Key} -- {s.Count()}");

        if (zapisy.Any())
        {
            return zapisy;
        }

        return new List<string> { "Brak zapisów" };
    }

    /// <summary>
    /// Zadanie:
    /// Oblicz średnią ocenę końcową dla każdego przedmiotu.
    /// Pomiń rekordy, w których ocena końcowa ma wartość null.
    ///
    /// SQL:
    /// SELECT p.Nazwa, AVG(z.OcenaKoncowa)
    /// FROM Zapisy z
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY p.Nazwa;
    /// </summary>
    public IEnumerable<string> Zadanie14_SredniaOcenaNaPrzedmiot()
    {
        var zapisy = DaneUczelni.Zapisy
            .Join(
                DaneUczelni.Przedmioty,
                s => s.PrzedmiotId,
                p => p.Id,
                (s, p) => new { p.Nazwa, s.OcenaKoncowa }
            )
            .Where(s => s.OcenaKoncowa != null)
            .GroupBy(s => s.Nazwa)
            .Select(s => $"{s.Key} -- {s.Average(s => s.OcenaKoncowa)}");

        if (zapisy.Any())
        {
            return zapisy;
        }

        return new List<string> { "Brak zapisów" };
    }

    /// <summary>
    /// Zadanie:
    /// Dla każdego prowadzącego policz liczbę przypisanych przedmiotów.
    /// W wyniku zwróć pełne imię i nazwisko oraz liczbę przedmiotów.
    ///
    /// SQL:
    /// SELECT pr.Imie, pr.Nazwisko, COUNT(p.Id)
    /// FROM Prowadzacy pr
    /// LEFT JOIN Przedmioty p ON p.ProwadzacyId = pr.Id
    /// GROUP BY pr.Imie, pr.Nazwisko;
    /// </summary>
    public IEnumerable<string> Zadanie15_ProwadzacyILiczbaPrzedmiotow()
    {
        var prowadzacy = DaneUczelni.Prowadzacy
            .Select(s =>
            {
                int licznik = DaneUczelni.Przedmioty
                    .Count(p => p.ProwadzacyId == s.Id);

                return $"{s.Imie} {s.Nazwisko} -- {licznik}";
            });

        if (prowadzacy.Any())
        {
            return prowadzacy;
        }

        return new List<string> { "Brak prowadzących" };
    }

    /// <summary>
    /// Zadanie:
    /// Dla każdego studenta znajdź jego najwyższą ocenę końcową.
    /// Pomiń studentów, którzy nie mają jeszcze żadnej oceny.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, MAX(z.OcenaKoncowa)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY s.Imie, s.Nazwisko;
    /// </summary>
    public IEnumerable<string> Zadanie16_NajwyzszaOcenaKazdegoStudenta()
    {
        var studenci = DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy,
                s => s.Id,
                p => p.StudentId,
                (s, p) => new { s.Imie, s.Nazwisko, p.OcenaKoncowa }
            )
            .Where(s => s.OcenaKoncowa != null)
            .GroupBy(s => new { s.Imie, s.Nazwisko })
            .Select(s =>
            {
                var maxOcena = s.Max(p => p.OcenaKoncowa);
                return $"{s.Key.Imie} {s.Key.Nazwisko} -- {maxOcena}";
            });

        if (studenci.Any())
        {
            return studenci;
        }

        return new List<string> { "Brak studentów" };
    }

    /// <summary>
    /// Wyzwanie:
    /// Znajdź studentów, którzy mają więcej niż jeden aktywny zapis.
    /// Zwróć pełne imię i nazwisko oraz liczbę aktywnych przedmiotów.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, COUNT(*)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.CzyAktywny = 1
    /// GROUP BY s.Imie, s.Nazwisko
    /// HAVING COUNT(*) > 1;
    /// </summary>
    public IEnumerable<string> Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem()
    {
        var studenci = DaneUczelni.Studenci
            .Select(s => new
            {
                s.Imie,
                s.Nazwisko,
                Count = DaneUczelni.Zapisy.Count(p => p.StudentId == s.Id && p.CzyAktywny)
            })
            .Where(s => s.Count > 1)
            .Select(s => $"{s.Imie} {s.Nazwisko} -- {s.Count}");
        
        if (studenci.Any())
        {
            return studenci;
        }

        return new List<string> { "Brak studentów" };
    }

    /// <summary>
    /// Wyzwanie:
    /// Wypisz przedmioty startujące w kwietniu 2026, dla których żaden zapis nie ma jeszcze oceny końcowej.
    ///
    /// SQL:
    /// SELECT p.Nazwa
    /// FROM Przedmioty p
    /// JOIN Zapisy z ON p.Id = z.PrzedmiotId
    /// WHERE MONTH(p.DataStartu) = 4 AND YEAR(p.DataStartu) = 2026
    /// GROUP BY p.Nazwa
    /// HAVING SUM(CASE WHEN z.OcenaKoncowa IS NOT NULL THEN 1 ELSE 0 END) = 0;
    /// </summary>
    public IEnumerable<string> Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych()
    {
        var zapisy = DaneUczelni.Zapisy
            .Join(
                DaneUczelni.Przedmioty,
                s => s.PrzedmiotId,
                p => p.Id,
                (s, p) => new { p.Nazwa, p.DataStartu, s.OcenaKoncowa }
            )
            .Where(s => s.DataStartu.Month == 4 && s.DataStartu.Year == 2026)
            .GroupBy(s => s.Nazwa)
            .Where(s => !s.Any(p => p.OcenaKoncowa != null))
            .Select(s => s.Key);

        if (zapisy.Any())
        {
            return zapisy;
        }

        return new List<string> { "Brak zapisów" };
    }

    /// <summary>
    /// Wyzwanie:
    /// Oblicz średnią ocen końcowych dla każdego prowadzącego na podstawie wszystkich jego przedmiotów.
    /// Pomiń brakujące oceny, ale pozostaw samych prowadzących w wyniku.
    ///
    /// SQL:
    /// SELECT pr.Imie, pr.Nazwisko, AVG(z.OcenaKoncowa)
    /// FROM Prowadzacy pr
    /// LEFT JOIN Przedmioty p ON p.ProwadzacyId = pr.Id
    /// LEFT JOIN Zapisy z ON z.PrzedmiotId = p.Id
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY pr.Imie, pr.Nazwisko;
    /// </summary>
    public IEnumerable<string> Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach()
    {
        var prowadzacy = DaneUczelni.Prowadzacy
            .Select(s => new
            {
                s.Imie,
                s.Nazwisko,
                Oceny = DaneUczelni.Przedmioty
                    .Where(p => p.ProwadzacyId == s.Id)
                    .Join(
                        DaneUczelni.Zapisy,
                        s => s.Id,
                        p => p.PrzedmiotId,
                        (s, p) => p.OcenaKoncowa
                    )
                    .Where(s => s != null)
                    .Select(s => s.Value)
            })
            .Where(s => s.Oceny.Any())
            .Select(s => $"{s.Imie} {s.Nazwisko} -- {s.Oceny.Average()}");

        
        if (prowadzacy.Any())
        {
            return prowadzacy;
        }

        return new List<string> { "Brak prowadzących" };
        
    }

    /// <summary>
    /// Wyzwanie:
    /// Pokaż miasta studentów oraz liczbę aktywnych zapisów wykonanych przez studentów z danego miasta.
    /// Posortuj wynik malejąco po liczbie aktywnych zapisów.
    ///
    /// SQL:
    /// SELECT s.Miasto, COUNT(*)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.CzyAktywny = 1
    /// GROUP BY s.Miasto
    /// ORDER BY COUNT(*) DESC;
    /// </summary>
    public IEnumerable<string> Wyzwanie04_MiastaILiczbaAktywnychZapisow()
    {
        var zapisy = DaneUczelni.Zapisy
            .Where(s => s.CzyAktywny)
            .Join(
                DaneUczelni.Studenci,
                s => s.StudentId,
                p => p.Id,
                (s, p) => p.Miasto
            )
            .GroupBy(miasto => miasto)
            .OrderByDescending(s => s.Count())
            .Select(s => $"{s.Key} -- {s.Count()}");

        if (zapisy.Any())
        {
            return zapisy;
        }

        return new List<string> { "Brak zapisów" };

    }

    private static NotImplementedException Niezaimplementowano(string nazwaMetody)
    {
        return new NotImplementedException(
            $"Uzupełnij metodę {nazwaMetody} w pliku Exercises/ZadaniaLinq.cs i uruchom polecenie ponownie.");
    }
}
