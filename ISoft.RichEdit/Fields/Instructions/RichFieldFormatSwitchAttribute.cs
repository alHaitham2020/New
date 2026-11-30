using ISoft.Utils.DataAnnotations;
using System;

namespace ISoft.RichEdit.Fields.Instructions
{
    [AttributeUsage(AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
    public class RichFieldFormatSwitchAttribute : AttributeBase
    {
        public RichFieldFormatSwitchAttribute()
        {

        }

    }
}
