using System.Collections.Generic;

namespace ISoft.RichEdit.RichProperties
{
    /// <summary>
    /// value based Proprties
    /// </summary>
    /// <typeparam name="TProperty"></typeparam>
    public interface IRichValueProperties<TProperty> : IRichProperties<TProperty>, IReadOnlyCollection<TProperty> where TProperty : class, IRichPropertyWithValue
    {
        void AddProperty(TProperty item);

        void UpdateProperty(TProperty item);

        void AddOrUpdateProperty(TProperty item);

        bool RemoveProperty(string name);

        void AddProperties(IEnumerable<TProperty> source);

        void UpdatePropertyValue(string name, object value);

        void LoadFrom(IEnumerable<TProperty> source);
    }
}