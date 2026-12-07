using PI_Project_domain.Entities;
using PI_Project_domain.Interfaces;
using System.IO;

namespace PI_Project_dal.Repositories;

public class UserRepository : IUserRepository
{
    private string path = "../PI-Project/wwwroot/FileDatabase/UserTable.txt";
    
    public async Task<User?> ReturnByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var lines = await File.ReadAllLinesAsync(path, cancellationToken);
        foreach (var line in lines)
        {
            Console.WriteLine(line);
        }
        return await Task.FromResult(new User());
    }

    public async Task<User> CreateAsync(User entity, CancellationToken cancellationToken = default)
    {
        await File.AppendAllLinesAsync(path, new[] { entity.ToString() }, cancellationToken);
        return entity;
    }
}