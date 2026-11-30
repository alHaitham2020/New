using DevExpress.XtraRichEdit.API.Native;
using ISoft.RichEdit.Documents.Native;
using ISoft.RichEdit.Fields.Codes;
using ISoft.RichEdit.Fields.Search;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.Utils.Helpers;

namespace ISoft.RichEdit.Extensions
{
    public static class RichEditDocumentFieldsManagerServiceExtensions
    {
        public static IRichFieldFindResultCollection FindDocumentFields(
            this IRichEditDocumentFieldManagerService service,
            Document document,
            ISupportRichFieldCodeEqualityComparer comparer,
            RichDocumentSearchScope scope = RichDocumentSearchScope.All)
        {
            ArgumentGuardHelper.ArgumentNotNull(service, nameof(service));
            ArgumentGuardHelper.ArgumentNotNull(comparer, nameof(comparer));
            return service.FindDocumentFields(document, comparer.IsMatch, scope);
        }

        public static bool IsDocumentContainsField(
            this IRichEditDocumentFieldManagerService service,
            Document document,
            ISupportRichFieldCodeEqualityComparer comparer,
            RichDocumentSearchScope scope = RichDocumentSearchScope.All)
        {
            ArgumentGuardHelper.ArgumentNotNull(service, nameof(service));
            ArgumentGuardHelper.ArgumentNotNull(comparer, nameof(comparer));

            return service.IsDocumentContainsField(document, comparer.IsMatch, scope);
        }
    }
}
