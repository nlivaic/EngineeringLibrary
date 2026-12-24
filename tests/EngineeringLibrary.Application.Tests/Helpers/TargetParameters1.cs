using System.Collections.Generic;
using EngineeringLibrary.Application.Sorting.Models;

namespace EngineeringLibrary.Application.Tests.Helpers;

public class TargetParameters1
    : BaseSortable<MappingTargetModel1>
{
    public override IEnumerable<SortCriteria> SortBy { get; set; } = new List<SortCriteria>();
}
