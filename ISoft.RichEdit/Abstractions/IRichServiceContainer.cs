
namespace ISoft.RichEdit.Abstractions
{
    public interface IRichServiceContainer : IRichEditorServicesProvider
    {
        T GetService<T>() where T : class;

        T ReplaceService<T>(T newService) where T : class;

        T GetRequiredService<T>() where T : class;

        bool TryGetService<T>(out T service) where T : class;

        bool HasService<T>() where T : class;
    }
}
