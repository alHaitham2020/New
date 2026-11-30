using ISoft.RichEdit.Fields.Formatting;
using ISoft.Utils.Constants;
using ISoft.Utils.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ISoft.RichEdit.RichProperties
{
    /// <summary>
    /// contains all the properties of type RichDocumentProperty for each devexpress DocumentProperties (this class can be inherted for custom customize
    /// </summary>
    public class RichDocumentProperties : IRichDocumentProperties
    {
        #region Fields
        private readonly Dictionary<RichDocumentPropertyId, IRichDocumentProperty> _properties;
        private readonly IRichDocumentPropertyDisplayNameProvider _displayNameProvider;
        #endregion

        public RichDocumentProperties(IRichDocumentPropertyDisplayNameProvider displayNameProvider = null)
        {
            _displayNameProvider = displayNameProvider ?? new RichDocumentPropertyDisplayNameProvider();
            _properties = new Dictionary<RichDocumentPropertyId, IRichDocumentProperty>();
            InitializeProperties();
        }

        #region Proptected Actions
        protected virtual void InitializeProperties()
        {
            AddProperty(RichDocumentPropertyId.Revision, RichDocumentPropertyNames.Revision, "0", typeof(int));

            AddStringProperty(RichDocumentPropertyId.Category, RichDocumentPropertyNames.Category);

            AddStringProperty(RichDocumentPropertyId.ContentStatus, RichDocumentPropertyNames.ContentStatus);

            AddStringProperty(RichDocumentPropertyId.ContentType, RichDocumentPropertyNames.ContentType);

            AddStringProperty(RichDocumentPropertyId.Author, RichDocumentPropertyNames.Author);

            AddStringProperty(RichDocumentPropertyId.Description, RichDocumentPropertyNames.Comments);

            AddStringProperty(RichDocumentPropertyId.Identifier, RichDocumentPropertyNames.Identifier);

            AddStringProperty(RichDocumentPropertyId.Keywords, RichDocumentPropertyNames.Keywords);

            AddStringProperty(RichDocumentPropertyId.Language, RichDocumentPropertyNames.Language);

            AddStringProperty(RichDocumentPropertyId.LastModifiedBy, RichDocumentPropertyNames.LastSavedBy, null, true);

            AddStringProperty(RichDocumentPropertyId.Subject, RichDocumentPropertyNames.Subject);

            AddStringProperty(RichDocumentPropertyId.Title, RichDocumentPropertyNames.Title);

            AddStringProperty(RichDocumentPropertyId.Version, RichDocumentPropertyNames.Version);

            AddStringProperty(RichDocumentPropertyId.Application, RichDocumentPropertyNames.NameOfApplication);

            AddStringProperty(RichDocumentPropertyId.AppVersion, RichDocumentPropertyNames.AppVersion);

            AddStringProperty(RichDocumentPropertyId.Company, RichDocumentPropertyNames.Company);

            AddStringProperty(RichDocumentPropertyId.Manager, RichDocumentPropertyNames.Manager);

            AddStringProperty(RichDocumentPropertyId.Template, RichDocumentPropertyNames.Template, null, true);

            AddDateTimeProperty(RichDocumentPropertyId.LastPrinted, RichDocumentPropertyNames.LastPrinted);

            AddDateTimeProperty(RichDocumentPropertyId.Modified, RichDocumentPropertyNames.LastSavedTime);

            AddDateTimeProperty(RichDocumentPropertyId.Created, RichDocumentPropertyNames.CreateTime);
        }

        protected virtual string GetDisplayName(RichDocumentPropertyId propertyId)
        {
            return _displayNameProvider.GetDisplayName(propertyId);
        }

        protected void AddStringProperty(
           RichDocumentPropertyId id,
           string name,
           RichEditFieldFormat? format = null,
           bool visible = false)
        {
            AddProperty(
                id: id,
                name: name,
                defaultValue: string.Empty,
                propertyType: typeof(string),
                format: format,
                visible: visible);
        }

        protected void AddDateTimeProperty(
           RichDocumentPropertyId id,
           string name,
           RichEditFieldFormat? format = null,
           bool visible = false)
        {
            AddProperty(
                id: id,
                name: name,
                defaultValue: DefaultNullDataTypes.NullDateTime,
                propertyType: typeof(DateTime),
                format: format.GetFormatOrDefault(typeof(DateTime)),
                visible: visible);
        }

        protected void AddProperty(
            RichDocumentPropertyId id,
            string name,
            object defaultValue,
            Type propertyType,
            RichEditFieldFormat? format = null,
            bool visible = false)
        {
            var property = new RichDocumentProperty(id, name, GetDisplayName(id), defaultValue, propertyType, format, visible);
            _properties.Add(id, property);
        }

        #endregion

        #region IRichDocumentProperties Implemnetation
        IRichDocumentProperty IRichDocumentProperties.GetProperty(RichDocumentPropertyId id)
        {
            return _properties.TryGetValue(id, out var property) ? property : null;
        }

        IEnumerable<IRichDocumentProperty> IRichDocumentProperties.GetAllProperties()
        {
            return _properties.Values;
        }

        IEnumerable<IRichDocumentProperty> IRichProperties<IRichDocumentProperty>.GetVisibleProperties()
        {
            return _properties.Values.Where(p => p.IsVisible);
        }

        void IRichDocumentProperties.UpdatePropertyVisiblity(RichDocumentPropertyId id, bool visible)
        {
            var property = ((IRichDocumentProperties)this).GetProperty(id);
            if (property == null) throw new InvalidOperationException($"{id}");

            if (property is RichDocumentProperty p)
            {
                p.IsVisible = visible;
                _properties[id] = p;
            }
        }

        T IRichDocumentProperties.GetPropertyDefaultValue<T>(RichDocumentPropertyId id)
        {
            var property = ((IRichDocumentProperties)this).GetProperty(id);
            if (property == null)
            {
                return default;
            }

            try
            {
                return property.DefaultValue.TryConvertValue<T>(property.PropertyType);
            }
            catch
            {
                return default;
            }
        }

        bool IRichProperties<IRichDocumentProperty>.Contains(string name)
        {
            return ((IRichDocumentProperties)this).GetProperty(name) != null;
        }

        IRichDocumentProperty IRichProperties<IRichDocumentProperty>.GetProperty(string name)
        {
            KeyValuePair<RichDocumentPropertyId, IRichDocumentProperty>? entry = _properties.FirstOrDefault(delegate (KeyValuePair<RichDocumentPropertyId, IRichDocumentProperty> pair)
            {
                if (pair.Value.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return true;
                else
                    return false;
            });

            return entry.HasValue ? entry.Value.Value : null;
        }

        bool IRichProperties<IRichDocumentProperty>.TryGetProperty(string name, out IRichDocumentProperty item)
        {
            item = ((IRichDocumentProperties)this).GetProperty(name);
            return item != null;
        }

        bool IRichProperties<IRichDocumentProperty>.HasVisibleProprties() => ((IRichDocumentProperties)this).GetVisibleProperties().Any();

        void IRichDocumentProperties.ForEachPropertyId(Action<IRichDocumentProperties, RichDocumentPropertyId> action)
        {
            RichDocumentPropertyId[] ids = new RichDocumentPropertyId[_properties.Count];
            _properties.Keys.CopyTo(ids, 0);

            foreach (var id in ids)
            {
                action(this, id);
            }
        }

        void IRichDocumentProperties.ForEachProperty(Action<IRichDocumentProperties, IRichDocumentProperty> action)
        {
            IRichDocumentProperty[] properties = new IRichDocumentProperty[_properties.Count];
            _properties.Values.CopyTo(properties, 0);

            foreach (var property in properties)
            {
                action(this, property);
            }
        }

        IRichDocumentProperty IRichProperties<IRichDocumentProperty>.this[string name] => ((IRichDocumentProperties)this).GetProperty(name);

        int IRichProperties<IRichDocumentProperty>.Count => _properties.Count;

        bool IRichProperties<IRichDocumentProperty>.HasProprties => _properties.Count > 0;

        IEnumerable<string> IRichProperties<IRichDocumentProperty>.Names => _properties.Values.Select(p => p.Name);

        #endregion
    }
}
