using ISoft.Office.Images;

namespace ISoft.RichEdit.RichProperties
{
    public interface IRichPropertyWithValue : IRichProperty
    {
        object Value { get; internal set; }

        ImageUriSchemeType ImageUriSchemeType { get; }

        /// <summary>
        /// Returns a propertyValue or defaultValue
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        T GetPropertyValue<T>();

        string GetStringValue();

        object GetValueOrDefault();
    }
}
