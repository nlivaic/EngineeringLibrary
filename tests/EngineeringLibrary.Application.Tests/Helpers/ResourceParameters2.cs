using System.Collections.Generic;
using EngineeringLibrary.Application.Sorting.Models;

namespace EngineeringLibrary.Application.Tests.Helpers;

public class ResourceParameters2
    : BaseSortable<MappingSourceModel2>
{
    public override IEnumerable<SortCriteria> SortBy { get; set; } = new List<SortCriteria>();
}
