using DevExpress.Office.Services;

namespace ISoft.RichEdit.Services.Abstractions
{
    public interface IRichEditUriStreamRegistrationService
    {
        void RegisterUriStreamProviders(IUriStreamService uriStreamService);

        void UnRegisterUriStreamProviders(IUriStreamService uriStreamService);

    }
}
