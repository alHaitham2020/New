using ISoft.RichReports.Context;
using System;

namespace ISoft.RichReports.Factories
{
    public sealed class RichReportContextFactory : IRichReportContextFactory
    {
        public IRichReportContext Create(RichReportContextDependencies dependencies)
        {
            if (dependencies == null)
                throw new ArgumentNullException(nameof(dependencies));

            var builder = new RichReportContextBuilder()
                .WithReportInfo(dependencies.ReportInfo)
                .WithDataSource(dependencies.DataSource)
                .WithTemplateStorage(dependencies.TemplateStorage)
                .WithCalculatedFieldStorage(dependencies.CalculatedFieldStorage)
                .WithPermissionsInfo(dependencies.PermissionInfo)
                .WithProperties(dependencies.Properties)
                .WithDocumentProperties(dependencies.DocumentProperties)
                .WithCustomProperties(dependencies.CustomProperties)
                .WithVariableProperties(dependencies.VariableProperties);

            if (dependencies.TemplateInfoProvider != null)
            {
                builder.WithTemplateInfoProvider(
                    dependencies.TemplateInfoProvider);
            }

            if (dependencies.DefaultTemplateInfoProvider != null)
            {
                builder.WithDefaultTemplateInfoProvider(
                    dependencies.DefaultTemplateInfoProvider);
            }

            return builder.Build();
        }
    }
}
