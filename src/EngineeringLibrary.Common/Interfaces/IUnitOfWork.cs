using System.Threading.Tasks;

namespace EngineeringLibrary.Common.Interfaces;

public interface IUnitOfWork
{
    Task<int> SaveAsync();
}