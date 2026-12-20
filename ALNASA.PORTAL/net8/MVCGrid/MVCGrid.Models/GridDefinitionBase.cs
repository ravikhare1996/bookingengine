using System.Collections.Generic;

namespace MVCGrid.Models;

public abstract class GridDefinitionBase
{
	internal abstract List<Row> GetData(GridContext context, out int? totalRecords);
}
