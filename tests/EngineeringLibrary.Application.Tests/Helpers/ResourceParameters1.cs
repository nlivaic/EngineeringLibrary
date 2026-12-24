using System.Collections.Generic;
using EngineeringLibrary.Application.Sorting.Models;

namespace EngineeringLibrary.Application.Tests.Helpers;

public class ResourceParameters1
    : BaseSortable<MappingSourceModel1>
{
    public override IEnumerable<SortCriteria> SortBy { get; set; } = new List<SortCriteria>();
}
