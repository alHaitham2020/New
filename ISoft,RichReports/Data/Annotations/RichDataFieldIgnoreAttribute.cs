using ISoft.Utils.DataAnnotations;
using System;

namespace ISoft.RichReports.Data.Annotations
{
    [AttributeUsage(AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
    public sealed class RichDataFieldIgnoreAttribute : AttributeBase
    {

    }
}
