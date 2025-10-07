using System.Collections;
using Ecommerce.Application.Persistence;
using Ecommerce.Persistence.Repositories;

namespace Ecommerce.Persistence._repositories;

public class UnitOfWork(EcommerceDbContext context) : IUnitOfWork
{
    private Hashtable? _repositories;
    private readonly EcommerceDbContext _context = context;

    public IAsyncRepository<TEntity> Repository<TEntity>() where TEntity : class
    {
        _repositories ??= [];

        var type = typeof(TEntity).Name;

        if (!_repositories.ContainsKey(type))
        {
            var repoType = typeof(RepositoryBase<>);
            var repoInstance = Activator.CreateInstance(repoType.MakeGenericType(typeof(TEntity)), _context);
            _repositories.Add(type, repoInstance);
        }

        return (IAsyncRepository<TEntity>)_repositories[type]!;
    }

    public async Task<int> Complete()
    {
        try
        {
            return await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while saving changes: {ex.Message}");
            throw new Exception("Error en transacción", ex);
        }
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}