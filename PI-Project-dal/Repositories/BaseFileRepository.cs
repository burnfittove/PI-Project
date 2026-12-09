using PI_Project_domain.Entities;
using PI_Project_domain.Interfaces;

namespace PI_Project_dal.Repositories;

public abstract class BaseFileRepository<T> : IBaseRepository<T> where T : Base
{
    protected abstract string FilePath { get; }
    protected abstract T Parse(string line);

    public async Task<T?> ReturnByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var lines = await File.ReadAllLinesAsync(FilePath, cancellationToken);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var entity = Parse(line);
            if (entity.Id == id) return entity;
        }

        return null;
    }

    public async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
    {
        await File.AppendAllLinesAsync(FilePath, new[] { entity.ToString()! }, cancellationToken);
        return entity;
    }
}