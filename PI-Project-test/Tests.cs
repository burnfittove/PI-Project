using PI_Project_domain.Interfaces;
using NSubstitute;
using PI_Project_domain.Entities;
using PI_Project.Security;

namespace PI_Project_test;

public class Tests
{
    private IUserRepository mockUserRepository;
    
    [SetUp]
    public void Setup()
    {
        mockUserRepository = Substitute.For<IUserRepository>();
    }

    [Test]
    public void CheckUserRepository_ShouldReturnUser_IfSuccessful()
    {
        // ### Arrange ###
        var user = new User
        {
            Id = 1,
            Email = "unit.test@t.org",
            PwdHash = PasswordHashProvider.GetHash(Guid.NewGuid().ToString()),
            Username = "unitTestUser"
        };

        var result = mockUserRepository.CreateAsync(user).Result;
        Assert.That(result, Is.Not.Null);
    }
}