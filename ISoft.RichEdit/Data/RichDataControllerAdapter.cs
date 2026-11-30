using DevExpress.Data;
using DevExpress.Data.Filtering;
using DevExpress.Data.Filtering.Helpers;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.Native;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.Utils.Helpers;
using System.Collections.Generic;
using System.ComponentModel;

namespace ISoft.RichEdit.Data
{
    //public class RichUnbound
    //{
    //    public UnboundColumnInfoCollection GetUnboundColumns()
    //    {
    //        RichEditDocumentServer
    //    }
    //}

    public class RichDataControllerAdapter : RichEditDataControllerAdapter, IDataControllerData2
    {
        private readonly IRichEditCalculatedFieldPropertiesManagerService calculatedFieldManagerService;

        protected new RichEditDataController DataController => base.DataController as RichEditDataController;

        public RichDataControllerAdapter(BaseGridController dataController, IRichEditCalculatedFieldPropertiesManagerService fieldManagerService) : base(dataController)
        {
            calculatedFieldManagerService = fieldManagerService;
        }

        #region Actions
        public static RichDataControllerAdapter CreateDefault(IRichEditCalculatedFieldPropertiesManagerService fieldManagerService)
        {
            return new RichDataControllerAdapter(RichEditDataController.CreateDefault(), fieldManagerService);
        }

        protected PropertyDescriptorCollection Properties => DataController.Helper.DescriptorCollection;

        protected ExpressionEvaluator CreateExpressionEvaluator(string expression)
        {
            return DataController.CreateExpressionEvaluator(CriteriaOperator.TryParse(expression), setDataAccess: true, out _);
        }

        public IEnumerable<IDataColumnInfo> GetDataColumns() => DataController.Columns;

        public IEnumerable<IDataColumnInfo> GetDetailDataColumns() => DataController.DetailColumns;

        public DataColumnInfo GetDataColumn(string fieldName) => DataController.FindColumn(fieldName);

        public object GetCurrentRowValue(string fieldName) => DataController.GetCurrentRowValue(fieldName);

        public object GetFieldValueFromDataSource(string fieldName)
        {
            var currentRow = GetCurrentRow();
            if (currentRow == null) return null;
            return currentRow.GetPropertyValueFromPath(fieldName);
        }

        public object GetCurrentRowEvaluatedValue(string expression)
        {
            return GetRowEvaluatedValue(CurrentControllerRow, expression);
        }

        public object GetRowEvaluatedValue(int rowIndex, string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                return null;

            // Evaluate the expression against the current record row
            var evaluator = CreateExpressionEvaluator(expression);

            if (evaluator == null) return null;

            return evaluator.Evaluate(rowIndex);
        }
        #endregion

        #region IDataControllerData
        UnboundColumnInfoCollection IDataControllerData.GetUnboundColumns()
        {
            UnboundColumnInfoCollection result = new();
            
            foreach(var property in calculatedFieldManagerService.Properties)
            {
                result.Add(new UnboundColumnInfo(property.Name, property.PropertyType, false, property.Expression, property.IsVisible));
            }
           
            return result;
        }

        object IDataControllerData.GetUnboundData(int listSourceRow1, DataColumnInfo column, object value)
        {
            return value;
        }

        void IDataControllerData.SetUnboundData(int listSourceRow1, DataColumnInfo column, object value)
        {

        }

        #endregion
    }
}
