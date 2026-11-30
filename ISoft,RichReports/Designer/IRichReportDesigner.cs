using ISoft.RichReports.Abstractions.Editor;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Designer.Fields;
using ISoft.RichReports.Models.Reports;
using System;
using System.Threading.Tasks;

namespace ISoft.RichReports.Designer
{
    public interface IRichReportDesigner
    {
        bool IsInDesignTime { get; }

        bool IsLoading { get; }

        bool IsReady { get; }

        IRichReportDesignerInnerEditor InnerEditor { get; }

        IRichDisplayFieldGroupCollection DisplayFields { get; }

        IRichReport Report { get; }

        IRichReportTemplate ActiveReportTemplate { get; }

        /// <summary>
        /// Find a service from current active report
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        T GetService<T>() where T : class;

        Task ShowPreviewAsync();

        bool CanShowPreview();

        Task SaveAsync();

        bool CanSave();

        void OnCalculatedDisplayFieldChanged(string fieldName);

        void OnCalculatedDisplayFieldRemoved(string fieldName);

        bool CanRemoveCalculatedField(string fieldName);

        void HandleException(Exception ex);
    }
}
