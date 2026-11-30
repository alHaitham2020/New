namespace ISoft.RichEdit.RichProperties
{
    public interface IRichCalculatedFieldProperty : IRichProperty
    {
        string Expression { get; }

        string DataMember { get; }

        bool HasValidDataMember { get; }
    }
}
