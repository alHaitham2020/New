using DevExpress.Data.Controls.ExpressionEditor;
using ISoft.RichEdit.Expressions;
using ISoft.RichReports.Abstractions.Editor;
using ISoft.RichReports.Constants;
using ISoft.RichReports.Data.Fields;
using ISoft.RichReports.Designer.Fields;
using System;
using System.Linq;

namespace ISoft.RichReports.Services.Editor.Implementations
{
    /// <summary>
    /// Factory responsible for creating <see cref="ExpressionEditorContext"/> instances
    /// used by the rich text expression editor.
    /// </summary>
    public class RichEditExpressionContextFactoryService : IRichEditExpressionContextFactoryService
    {
        private readonly IRichReportDesignerEditor _editControl;
        private readonly Func<ExpressionEditorContext> _contextFactory;

        public RichEditExpressionContextFactoryService(IRichReportDesignerEditor editControl, Func<ExpressionEditorContext> contextFactory)
        {
            _editControl = editControl;
            _contextFactory = contextFactory;
        }

        /// <summary>
        /// Creates an expression editor context populated with data field columns
        /// and calculated field columns from the associated edit control's services.
        /// </summary>
        public ExpressionEditorContext Create()
        {
            var context = _contextFactory();

            PopulateDataColumns(context);
            PopulateCalculatedFieldsColumns(context);

            return context;
        }

        /// <summary>
        /// Adds columns for data fields supplied by the edit control's
        /// <see cref="IRichDataFieldsProvider"/>, if one is registered.
        /// </summary>
        protected virtual void PopulateDataColumns(ExpressionEditorContext context)
        {
            var dataColumns = _editControl.Designer.DisplayFields.GetAllDataFields().Select(CreateDataColumn);

            context.Columns.AddRange(dataColumns);
        }

        /// <summary>
        /// Adds columns for calculated fields supplied by the edit control's
        /// <see cref="IRichCalculatedFieldManagerService"/>, if one is registered.
        /// </summary>
        protected virtual void PopulateCalculatedFieldsColumns(ExpressionEditorContext context)
        {
            var calculatedColumns = _editControl.Designer.DisplayFields.GetAllCalculatedFields().Select(CreateCalculatedFieldColumn);

            context.Columns.AddRange(calculatedColumns);
        }

        /// <summary>
        /// Maps a single data field to an editor column info entry.
        /// </summary>
        protected static RichExpressionEditorColumnInfo CreateDataColumn(IRichDisplayField dataField)
        {
            return new(dataField.ParentGroup.DisplayName)
            {
                ColumnType = RichExpressionEditorColumnType.DataColumn,
                Name = dataField.FieldDataName,
                Description = dataField.DisplayName,
                DataMember = dataField.DataMember,
                IsDetailColumn = dataField.IsDetailField,
                Type = dataField.GetActualDataType(),
            };
        }

        /// <summary>
        /// Maps a single calculated field property to an editor column info entry.
        /// </summary>
        protected static RichExpressionEditorColumnInfo CreateCalculatedFieldColumn(IRichDisplayField fieldProperty)
        {
            return new(RichExpressionEditorCategories.CalculatedFields)
            {
                ColumnType = RichExpressionEditorColumnType.CalculatedColumn,
                Name = fieldProperty.Name,
                Description = fieldProperty.DisplayName,
                DataMember = fieldProperty.DataMember,
                IsDetailColumn = fieldProperty.IsDetailField,
                Type = fieldProperty.DataType,
            };
        }
    }
}
