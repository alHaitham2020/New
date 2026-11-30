namespace ISoft.RichEdit.Fields.Arguments
{
    public interface IRichFieldArgumentBuilder
    {
        IRichFieldArgumentBuilder Add(object value);

        string Build();
    }
}

   

