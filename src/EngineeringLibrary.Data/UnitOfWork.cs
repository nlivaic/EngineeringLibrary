using System.Threading.Tasks;
using EngineeringLibrary.Common.Interfaces;

namespace EngineeringLibrary.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly EngineeringLibraryDbContext _dbContext;

    public UnitOfWork(EngineeringLibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> SaveAsync()
    {
        if (_dbContext.ChangeTracker.HasChanges())
        {
            return await _dbContext.SaveChangesAsync();
        }
        return 0;
    }
}