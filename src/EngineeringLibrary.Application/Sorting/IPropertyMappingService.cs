using System.Collections.Generic;
using EngineeringLibrary.Application.Sorting.Models;

namespace EngineeringLibrary.Application.Sorting;

public interface IPropertyMappingService
{
    IEnumerable<SortCriteria> Resolve(BaseSortable sortableSource, BaseSortable sortableTarget);
}
