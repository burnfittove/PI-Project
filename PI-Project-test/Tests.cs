using PI_Project_domain.DTOs.User;
using PI_Project_domain.Interfaces;
using PI_Project_domain.Validation;
using PI_Project.Security;

namespace PI_Project_test;

public class Tests
{
    private IUserValidationRule usernameRequiredRule = null!;
    private IUserValidationRule usernameLengthRule = null!;
    private IUserValidationRule emailFormatRule = null!;

    [SetUp]
    public void Setup()
    {
        usernameRequiredRule = new UsernameRequiredRule();
        usernameLengthRule = new UsernameLengthRule();
        emailFormatRule = new EmailFormatRule();
    }

    [Test]
    public void CheckPwdHash_ShouldReturnZero_When44Characters()
    {
        // ### Arrange ###
        const string testPass1 = "testPassword1234";
        const string testPass2 = "password";
        const string testPass3 = "rea11yL0ngPa$$wrdW1thM4nyCharacter$!@/<.<";
        var testPass4 = Guid.NewGuid().ToString();
        // PBKDF2 vraca 32 bajta, a Base64 ih zapise u 44 znaka - zato bas 44.
        const int hashedLength = 44;

        // ### Act ###
        var hashedPass1 = PasswordHashProvider.GetHash(testPass1);
        var hashedPass2 = PasswordHashProvider.GetHash(testPass2);
        var hashedPass3 = PasswordHashProvider.GetHash(testPass3);
        var hashedPass4 = PasswordHashProvider.GetHash(testPass4);

        // ### Assert ###
        // Assert.Multiple umjesto jednog velikog &&: ako padne, poruka kaze
        // KOJA je lozinka kriva, a ne samo "Expected: True, But was: False".
        Assert.Multiple(() =>
        {
            Assert.That(hashedPass1, Has.Length.EqualTo(hashedLength));
            Assert.That(hashedPass2, Has.Length.EqualTo(hashedLength));
            Assert.That(hashedPass3, Has.Length.EqualTo(hashedLength));
            Assert.That(hashedPass4, Has.Length.EqualTo(hashedLength));
        });
    }

    [Test]
    public void CheckForEmptyUsername_ShouldReturnNotNull_IfUsernameIsEmpty()
    {
        // Validate vraca null kad je sve u redu, a tekst greske kad nije.
        var user = new UserCreateDto(
            "",
            "test@test.org",
            PasswordHashProvider.GetHash(Guid.NewGuid().ToString()));

        var result = usernameRequiredRule.Validate(user);

        Assert.That(result, Is.Not.Null);
    }

    [Test]
    public void CheckForInvalidEmail_ShouldReturnNotNull_IfEmailIsInvalid()
    {
        // Email bez znaka @ mora pasti validaciju.
        var user = new UserCreateDto(
            "unitTest_CheckForInvalidEmail",
            "test",
            PasswordHashProvider.GetHash(Guid.NewGuid().ToString()));

        var result = emailFormatRule.Validate(user);

        Assert.That(result, Is.Not.Null);
    }

    [Test]
    public void CheckForUsernameLength_ShouldReturnNotNull_IfUsernameIsLongerThanMax()
    {
        // Granica (50) dolazi iz Singletona Konfiguracija, pa je ovdje ne hardkodiramo.
        var user = new UserCreateDto(
            "unitTest_CheckForUsernameLength_ShouldReturnNotNull_IfUsernameIsLongerThanMax",
            "test@test.org",
            PasswordHashProvider.GetHash(Guid.NewGuid().ToString()));

        var result = usernameLengthRule.Validate(user);

        Assert.That(result, Is.Not.Null);
    }
}