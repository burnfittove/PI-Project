using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using PI_Project_dal.Repositories;
using PI_Project_domain.Configuration;
using PI_Project_domain.Entities;
using PI_Project_domain.Interfaces;

namespace PI_Project_test;

/// INTEGRACIJSKI TESTOVI

public class IntegrationTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;
    private string _putanjaBaze = null!;

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        // Podizanje aplikacije je sporo, pa se radi jednom za sve testove u klasi.
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();

        // Putanju do datotecne baze citamo iz istog Singletona kojeg koristi i aplikacija.
        _putanjaBaze = Konfiguracija.Instance.Vrijednost("baza.putanja")!;
        Directory.CreateDirectory(Path.GetDirectoryName(_putanjaBaze)!);
    }

    [SetUp]
    public void Setup()
    {
        // F.I.R.S.T. - Independent: svaki test krece od prazne baze,
        // pa testovi mogu ici bilo kojim redoslijedom.
        File.WriteAllText(_putanjaBaze, string.Empty);
    }

    [OneTimeTearDown]
    public void OneTimeTeardown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    //  HTTP sloj: routing + kontroler + Razor view

    [Test]
    public async Task GetPocetnaStranica_VracaUspjesanOdgovor()
    {
        // Prolazi kroz routing, HomeController, Strategy sortiranje i render viewa.
        var odgovor = await _client.GetAsync("/");

        Assert.That(odgovor.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [TestCase("nearest")]
    [TestCase("newest")]
    [TestCase("title")]
    [TestCase("nepostojeciSort")]   // mora pasti na default, ne puknuti
    public async Task GetPocetnaStranica_SaSvakomStrategijom_VracaUspjesanOdgovor(string sort)
    {
        var odgovor = await _client.GetAsync($"/?sort={sort}");

        Assert.That(odgovor.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task GetPocetnaStranica_SortPoNaslovu_PrikazujeIgreAbecednimRedom()
    {
        // Provjeravamo stvarni sadrzaj HTML-a, ne samo status kod.
        var html = await _client.GetStringAsync("/?sort=title");

        var celeste = html.IndexOf("Celeste", StringComparison.OrdinalIgnoreCase);
        var hades = html.IndexOf("Hades", StringComparison.OrdinalIgnoreCase);

        Assert.Multiple(() =>
        {
            Assert.That(celeste, Is.GreaterThan(-1), "Celeste se ne pojavljuje na stranici");
            Assert.That(hades, Is.GreaterThan(-1), "Hades se ne pojavljuje na stranici");
            Assert.That(celeste, Is.LessThan(hades), "Celeste mora biti prije Hadesa");
        });
    }

    [Test]
    public async Task GetRegister_VracaFormuZaRegistraciju()
    {
        var odgovor = await _client.GetAsync("/Home/Register");
        var html = await odgovor.Content.ReadAsStringAsync();

        Assert.Multiple(() =>
        {
            Assert.That(odgovor.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(html, Does.Contain("Register an account"));
        });
    }

    //  Puni tijek: HTTP -> kontroler -> validacija -> repozitorij -> datoteka

    [Test]
    public async Task PostRegister_IspravniPodaci_ZapisujeKorisnikaUDatoteku()
    {
        // Arrange - podaci kakve bi poslao pravi HTML obrazac
        var forma = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["username"] = "integracijskiIvan",
            ["email"] = "ivan@foi.hr",
            ["password"] = "Lozinka123!"
        });

        // Act
        var odgovor = await _client.PostAsync("/Registration/Register", forma);

        // Assert - korisnik je stvarno zavrsio u datotecnoj bazi
        var sadrzaj = await File.ReadAllTextAsync(_putanjaBaze);

        Assert.Multiple(() =>
        {
            Assert.That(odgovor.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(sadrzaj, Does.Contain("integracijskiIvan"));
            Assert.That(sadrzaj, Does.Contain("ivan@foi.hr"));
            // Lozinka nikad ne smije zavrsiti u bazi u citljivom obliku
            Assert.That(sadrzaj, Does.Not.Contain("Lozinka123!"));
        });
    }

    [Test]
    public async Task PostRegister_NeispravanEmail_NeZapisujeNista()
    {
        var forma = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["username"] = "ivan",
            ["email"] = "nijeEmail",        // nema @
            ["password"] = "Lozinka123!"
        });

        var odgovor = await _client.PostAsync("/Registration/Register", forma);

        var sadrzaj = await File.ReadAllTextAsync(_putanjaBaze);

        Assert.Multiple(() =>
        {
            Assert.That(odgovor.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(sadrzaj, Is.Empty, "Neispravan korisnik ne smije biti spremljen");
        });
    }

    [Test]
    public async Task PostRegister_PraznoKorisnickoIme_NeZapisujeNista()
    {
        var forma = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["username"] = "",
            ["email"] = "ivan@foi.hr",
            ["password"] = "Lozinka123!"
        });

        await _client.PostAsync("/Registration/Register", forma);

        var sadrzaj = await File.ReadAllTextAsync(_putanjaBaze);

        Assert.That(sadrzaj, Is.Empty);
    }

    //  DI spremnik

    [Test]
    public void DiSpremnik_RegistriraSvaTriValidacijskaPravila()
    {
        // Ako netko zaboravi AddScoped u Program.cs, ovaj test pada.
        using var scope = _factory.Services.CreateScope();

        var pravila = scope.ServiceProvider.GetServices<IUserValidationRule>().ToList();

        Assert.That(pravila, Has.Count.EqualTo(3));
    }

    //  DAL sloj protiv prave datoteke

    [Test]
    public async Task UserRepository_SpremiPaProcitaj_VracaIstogKorisnika()
    {
        // Pravi repozitorij, prava datoteka, bez mockova.
        IUserRepository repozitorij = new UserRepository();

        var korisnik = new User
        {
            Id = 42,
            Username = "ivan",
            Email = "ivan@foi.hr",
            PwdHash = "nekiHash"
        };

        await repozitorij.CreateAsync(korisnik);
        var procitani = await repozitorij.ReturnByIdAsync(42);

        Assert.That(procitani, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(procitani!.Username, Is.EqualTo("ivan"));
            Assert.That(procitani.Email, Is.EqualTo("ivan@foi.hr"));
        });
    }

    [Test]
    public async Task UserRepository_NepostojeciId_VracaNull()
    {
        IUserRepository repozitorij = new UserRepository();

        var procitani = await repozitorij.ReturnByIdAsync(999);

        Assert.That(procitani, Is.Null);
    }
}