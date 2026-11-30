using System;
using System.ComponentModel.Design;

namespace ISoft.RichReports.Models.Reports
{
    /// <summary>
    /// Owns the DevExpress service container for one report instance.
    /// </summary>
    public interface IRichReportManager : IServiceProvider, IServiceContainer, IDisposable
    {
        bool IsInitialized { get; }

        void PerformWithServiceIfNotNull<T>(Action<T> callback) where T : class;
    }
}
