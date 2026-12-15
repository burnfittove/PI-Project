namespace PI_Project_domain.Configuration;

/// <summary>
/// KREACIJSKI OBRAZAC: Singleton.
///
/// Problem: postavke aplikacije (minimalna duljina lozinke, putanja do datotečne
/// baze, feature flagovi) čitale bi se na više mjesta, pa bi se lako razišle.
///
/// Rješenje: klasa sama pazi da postoji točno jedna instanca i nudi jednu
/// pristupnu točku do nje (Konfiguracija.Instance).
/// </summary>
public sealed class Konfiguracija
{
    // Lazy<T>: instanca nastaje tek pri prvom pristupu i thread-safe je po defaultu.
    private static readonly Lazy<Konfiguracija> instanca =
        new(() => new Konfiguracija());

    private readonly Dictionary<string, string> postavke;

    // Privatni konstruktor: nitko izvana ne može napisati new Konfiguracija().
    private Konfiguracija()
    {
        postavke = new Dictionary<string, string>
        {
            ["lozinka.minDuljina"] = "8",
            ["korisnickoIme.maxDuljina"] = "50",
            ["baza.putanja"] = "../PI-Project/wwwroot/FileDatabase/UserTable.txt"
        };
    }

    /// <summary>Jedina pristupna točka do jedine instance.</summary>
    public static Konfiguracija Instance => instanca.Value;

    public string? Vrijednost(string kljuc) => postavke.GetValueOrDefault(kljuc);

    public int VrijednostInt(string kljuc, int zadano = 0) =>
        int.TryParse(Vrijednost(kljuc), out var broj) ? broj : zadano;
}