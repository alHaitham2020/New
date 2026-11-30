using ISoft.Utils.Data.AsyncData;
using System;
using System.Threading.Tasks;

namespace ISoft.RichEdit.Services.Abstractions
{
    public interface IRichEditWaitIndicationService
    {
        Task BeginAsync(string state);

        Task UpdateAsync(string state);

        Task<AsyncExecutionResult> ShowWaitIndicatorAsync(Func<Task> asyncAction, string state = null, bool throwExceptions = true);

        Task EndAsync();
    }
}
