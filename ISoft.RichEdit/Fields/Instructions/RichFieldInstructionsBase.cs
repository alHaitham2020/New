using ISoft.Utils.Helpers;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ISoft.RichEdit.Fields.Instructions
{
    public abstract class RichFieldInstructionsBase
    {
        #region Nested Components

        /// <summary>
        /// Thread-safe cache for property metadata per type to avoid repeated reflection.
        /// </summary>
        protected static class PropertyInfoCache
        {
            private static readonly ConcurrentDictionary<Type, IReadOnlyList<PropertyMetadata>> _cache = new();

            public static IReadOnlyList<PropertyMetadata> GetProperties(Type type)
            {
                return _cache.GetOrAdd(type, t =>
                        t.GetPublicInstanceValueTypeProperties()
                         .Select(p => new PropertyMetadata(p))
                         .Where(m => m.HasBehaviorAttribute)
                         .ToList()
                );
            }
        }

        /// <summary>
        /// Precomputed metadata for a property, identifying its singular active attribute based on precedence.
        /// </summary>
        protected class PropertyMetadata
        {
            public PropertyInfo Property { get; }

            public RichFieldArgumentAttribute ArgumentAttribute { get; }

            public RichFieldSwitchAttribute SwitchAttribute { get; }

            public RichFieldFormatSwitchAttribute FormatSwitchAttribute { get; }

            public InstructionsBuilderTargets Target { get; }

            public bool HasBehaviorAttribute => Target != 0;

            public PropertyMetadata(PropertyInfo property)
            {
                Property = property;
                var attributes = DataAnnotationsHelper.GetAllAttributes(property);

                // Establish priority hierarchy: Argument > Switch > FormatSwitch
                if ((ArgumentAttribute = attributes.OfType<RichFieldArgumentAttribute>().FirstOrDefault()) != null)
                {
                    Target = InstructionsBuilderTargets.Arguments;
                }
                else if ((SwitchAttribute = attributes.OfType<RichFieldSwitchAttribute>().FirstOrDefault()) != null)
                {
                    Target = InstructionsBuilderTargets.Switches;
                }
                else if ((FormatSwitchAttribute = attributes.OfType<RichFieldFormatSwitchAttribute>().FirstOrDefault()) != null)
                {
                    Target = InstructionsBuilderTargets.Switches;
                }
            }
        }
        #endregion
    }
}
