using ISoft.Mvvm.Extentions;
using ISoft.Mvvm.Services;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.Utils.Data.AsyncData;
using ISoft.Utils.Helpers;
using System;
using System.Threading.Tasks;

namespace ISoft.Wpf.RichReports.Services.Editor
{
    public class XpfRichWaitIndicationService : IRichEditWaitIndicationService
    {
        private readonly ISplashScreenManagerServicePlus _ssms;
        private readonly TimeSpan _delay;

        public XpfRichWaitIndicationService(ISplashScreenManagerServicePlus ssms = null, TimeSpan? delay = null)
        {
            _ssms = ssms ?? DomainServiceContainerHelper.GetService<ISplashScreenManagerServicePlus>();
            _delay = delay ?? TimeSpan.Zero;
        }

        public async Task BeginAsync(string state) => await _ssms.ShowWaitIndicatorAsync(state, _delay);

        public async Task UpdateAsync(string state) => await _ssms.UpdateWaitIndicatorAsync(state, _delay);

        public async Task EndAsync() => await _ssms.CloseAsync(_delay);

        public async Task<AsyncExecutionResult> ShowWaitIndicatorAsync(Func<Task> asyncAction, string state = null, bool throwExceptions = true)
            => await _ssms.ExecuteWithWaitIndicatorAsync(asyncAction, state, throwExceptions);
    }
}
