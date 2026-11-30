using DevExpress.Mvvm.DataAnnotations;
using ISoft.RichReports.Validation;
using ISoft.Utils.DataModel;
using System;
using System.Collections.Generic;

namespace ISoft.Wpf.RichReports.ViewModels
{
    public class RichReportCalculatedFieldRowItem : ObservableObject
    {
        private RichReportCalculatedFieldImportAction _action;
        private string _renamedTo;

        public RichReportCalculatedFieldRowItem(
            RichReportCalculatedFieldConflict conflict,
            string suggestedRename)
        {
            Conflict = conflict;
            _action = conflict.KindToImportAction();
            _renamedTo = suggestedRename;
        }

        public RichReportCalculatedFieldImportAction Action
        {
            get => _action;
            set
            {
                SetProperty(ref _action, value, ()=>
                {
                    RaisePropertyChanged(nameof(IsRenameSelected));
                    RaisePropertyChanged(nameof(IsRenameNotSelected));
                });
            }
        }

        public string RenamedTo
        {
            get => _renamedTo;
            set => SetProperty(ref _renamedTo, value);
        }

        public RichReportCalculatedFieldConflict Conflict { get; }

        public Guid? FieldId => Conflict.PackageField.Id;

        public string FieldDisplayName => Conflict.PackageField.DisplayName;

        public string ReportDisplayName => Conflict.ReportField?.DisplayName;

        public string PackageExpression => Conflict.PackageField.Expression;

        public string ReportExpression => Conflict.ReportField?.Expression;

        public IReadOnlyList<string> DifferingProperties => Conflict.DifferingProperties;

        public bool RequiresDecision => Conflict.RequiresUserDecision;

        [DependsOnProperties(nameof(Action))]
        public bool IsRenameSelected
            => Action == RichReportCalculatedFieldImportAction.Rename;

        [DependsOnProperties(nameof(Action))]
        public bool IsRenameNotSelected => !IsRenameSelected;

        public bool IsActionReadOnly => Kind != RichReportCalculatedFieldConflictKind.NewInPackage;

        // A short, human-readable description of *what* differs,
        // so the grid can show one summary cell instead of many.
        public string DifferenceSummary => Conflict.Summary;

        // Optional: expose the kind so the grid can color-code rows.
        public RichReportCalculatedFieldConflictKind Kind => Conflict.Kind;

        public bool IsDifferent => Conflict.Kind == RichReportCalculatedFieldConflictKind.Different;

        public bool IsNew => Conflict.Kind == RichReportCalculatedFieldConflictKind.NewInPackage;

        public RichReportCalculatedFieldImportItem ToImportItem()
        {
            return new()
            {
                Id = FieldId,
                Action = Action,
                RenamedFieldDisplayName = Action == RichReportCalculatedFieldImportAction.Rename ? RenamedTo : null
            };
        }
    }
}
