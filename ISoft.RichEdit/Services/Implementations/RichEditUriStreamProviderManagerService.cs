using DevExpress.Office.Services;
using ISoft.Office.Images;
using ISoft.RichEdit.Services.Abstractions;

namespace ISoft.RichEdit.Services.Implementations
{
    public class RichEditUriStreamProviderManagerService : IRichEditUriStreamRegistrationService
    {
        public RichEditUriStreamProviderManagerService()
        {

        }

        public virtual void RegisterUriStreamProviders(IUriStreamService uriStreamService)
        {
            uriStreamService.RegisterProvider(ImageUriStreamProvidersManager.CreateDefault());
        }

        public virtual void UnRegisterUriStreamProviders(IUriStreamService uriStreamService)
        {

        }
    }
}
