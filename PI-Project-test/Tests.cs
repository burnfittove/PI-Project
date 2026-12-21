using PI_Project_domain.Interfaces;
using NSubstitute;
using PI_Project_domain;
using PI_Project_domain.DTOs.User;
using PI_Project_domain.Entities;
using PI_Project_domain.Validation;
using PI_Project.Controllers;
using PI_Project.Security;

namespace PI_Project_test;

public class Tests
{
    private IUserValidationRule usernameRequiredRule;
    
    [SetUp]
    public void Setup()
    {
        usernameRequiredRule = Substitute.For<UsernameRequiredRule>();
    }
    
    [Test]
    public void CheckPwdHash_ShouldReturnZero_When44Characters()
    {
        // ### Arrange ###
        const string testPass1 = "testPassword1234";
        const string testPass2 = "password";
        const string testPass3 = "rea11yL0ngPa$$wrdW1thM4nyCharacter$!@/<.<";
        var testPass4 = Guid.NewGuid().ToString();
        const int hashedLength = 44;

        // ### Act ###
        var hashedPass1 = PasswordHashProvider.GetHash(testPass1);
        var hashedPass2 = PasswordHashProvider.GetHash(testPass2);
        var hashedPass3 = PasswordHashProvider.GetHash(testPass3);
        var hashedPass4 = PasswordHashProvider.GetHash(testPass4);
        
        // ### Assert ###
        Assert.That(hashedPass1.Length == hashedLength &&
                    hashedPass2.Length == hashedLength &&
                    hashedPass3.Length == hashedLength &&
                    hashedPass4.Length == hashedLength, Is.True);
    }

    [Test]
    public void CheckForEmptyUsername_ShouldReturnFalse_WhenUsernameEmpty()
    {
        var user = new UserCreateDto(
            "unitTest_CheckForEmptyUsername",
            "check.for.empty.username@t.t",
            PasswordHashProvider.GetHash(Guid.NewGuid().ToString()));

        var result = usernameRequiredRule.Validate(user);
    }

    [TearDown]
    public void TearDown()
    {
    }
}