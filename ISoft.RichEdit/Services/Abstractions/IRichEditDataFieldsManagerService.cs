using ISoft.RichEdit.Data;

namespace ISoft.RichEdit.Services.Abstractions
{
    public interface IRichEditDataFieldsManagerService
    {
        string GeFieldActualDataName(string fieldName);

        string GetFieldDisplayName(string fieldName);

        object GetFieldDisplayValue(string fieldName, object fieldValue);

        IRichFieldDataInfo GetFieldInfo(string fieldName);
    }
}