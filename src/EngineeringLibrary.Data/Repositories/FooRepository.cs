using EngineeringLibrary.Core.Entities;
using EngineeringLibrary.Core.Interfaces;

namespace EngineeringLibrary.Data.Repositories;

public class FooRepository : Repository<Foo>, IFooRepository
{
    public FooRepository(EngineeringLibraryDbContext context)
        : base(context)
    {
    }
}
