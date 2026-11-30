using ISoft.RichReports.Fields;
using ISoft.Utils.Drawing;
using System;
using System.Drawing;
using System.Linq;

namespace ISoft.RichReports.Designer.Fields
{
    public class RichDisplayFieldGroup : RichFieldGroupNodeBase, IRichDisplayFieldGroup, IDrawingTextPaletteColorsOwner
    {
        #region Fields
        private readonly RichDisplayFieldCollection _fields;
        private Color _fontColor;
        private Color _backgroundColor;
        #endregion

        #region Proprites
        public IRichDisplayFieldsCollection Fields => _fields;

        public Color FontColor
        {
            get => _fontColor;
            set => _fontColor = value;
        }

        public Color BackgroundColor
        {
            get => _backgroundColor;
            set => _backgroundColor = value;
        }

        public new IRichDisplayFieldGroup ParentGroup
        {
            get
            {
                return base.ParentGroup as IRichDisplayFieldGroup;
            }
            set
            {
                base.ParentGroup = value;
            }
        }

        #endregion

        public RichDisplayFieldGroup(
            string name,
            string displayName,
            string path,
            RichFieldGroupCategory groupCategory,
            Type dataType = null,
            IRichDisplayFieldGroup parentGroup = null,
            bool? isVisible = null)
            : base(name, displayName, path, groupCategory, dataType, parentGroup, isVisible)
        {
            _fields = new();
        }

        #region Actions

        internal void AddField(IRichDisplayField field)
        {
            _fields.Add(field);
        }

        internal void AddOrUpdateField(IRichDisplayField field)
        {
            _fields.AddOrUpdate(field);
        }

        internal void RemoveField(IRichDisplayField field)
        {
            if (field == null) return;

            _fields.RemoveByKey(field.Path);
        }

        internal void EnsureInVisible()
        {
            if (!_fields.Any(x => x.IsVisible))
            {
                IsVisible = false;
            }
        }

        internal void EnsureVisible()
        {
            if (_fields.Any(x => x.IsVisible))
            {
                IsVisible = true;
            }
        }

        #endregion
    }
}
