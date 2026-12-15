using PI_Project_domain.Entities;
using PI_Project_domain.Interfaces;
using PI_Project_domain.Configuration;  

namespace PI_Project_dal.Repositories;

public class UserRepository : BaseFileRepository<User>, IUserRepository
{
    protected override string FilePath => Konfiguracija.Instance.Vrijednost("baza.putanja")!;

    protected override User Parse(string line)
    {
        var parts = line.Split(';');
        return new User
        {
            Id = int.Parse(parts[0]),
            Username = parts[1],
            Email = parts[2],
            PwdHash = parts[3]
        };
    }
}