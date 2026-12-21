namespace PI_Project_domain.Configuration;

/// Singleton.
/// pristupnu točku do nje (Konfiguracija.Instance).
public sealed class Konfiguracija
{
    //instanca nastaje tek pri prvom pristupu i thread-safe je po defaultu.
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
            ["baza.putanja"] = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot/FileDatabase", "UserTable.txt")
        };
    }

    ///Jedina pristupna točka do jedine instance.
    public static Konfiguracija Instance => instanca.Value;

    public string? Vrijednost(string kljuc) => postavke.GetValueOrDefault(kljuc);

    public int VrijednostInt(string kljuc, int zadano = 0) =>
        int.TryParse(Vrijednost(kljuc), out var broj) ? broj : zadano;
}