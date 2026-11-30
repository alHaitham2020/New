using System.Collections.Generic;

namespace ISoft.RichEdit.Fields.Regions
{
    /// <summary>
    /// Validation result for a table's regions
    /// </summary>
    public class TableValidationResult
    {
        public int TableIndex { get; set; }

        public int TotalRows { get; set; }

        public bool IsValid { get; set; }

        public bool HasInvalidRows { get; set; }

        public List<RowValidationResult> RowResults { get; set; } = new List<RowValidationResult>();
    }
}
