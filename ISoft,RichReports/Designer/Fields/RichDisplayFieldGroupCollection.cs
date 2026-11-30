using ISoft.RichEdit.Fields.Codes;
using ISoft.RichEdit.Fields.Core;
using ISoft.RichReports.Fields;
using ISoft.Utils.Data.Collection;
using ISoft.Utils.Helpers;
using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace ISoft.RichReports.Designer.Fields
{
    public class RichDisplayFieldGroupCollection : ObservableUniqueDataCollectionBase<string, IRichDisplayFieldGroup> , IRichDisplayFieldGroupCollection
    {
        private static readonly Func<IRichDisplayFieldGroup, string> Selector = static x => x.Path;

        // Lazy caches — rebuilt on demand after mutations
        private FrozenDictionary<string, IRichDisplayField> _fieldsByPath;
        private bool _cacheValid;

        public RichDisplayFieldGroupCollection() : base(Selector) { }

        public RichDisplayFieldGroupCollection(IEnumerable<IRichDisplayFieldGroup> collection)
            : base(collection, Selector) { }

        protected override IRichDisplayFieldGroup CloneItem(IRichDisplayFieldGroup item)
            => item.CreateClone();

        #region Cache Building

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void EnsureCache()
        {
            if (_cacheValid) return;

            // Build all three lookups in a single pass where possible
            var fieldsByPath = new Dictionary<string, IRichDisplayField>(StringComparer.OrdinalIgnoreCase);

            foreach (var group in Values)
            {
                foreach (var field in group.Fields)
                {
                    if (!string.IsNullOrEmpty(field.Path))
                    {
                        fieldsByPath.Add(field.Path, field);
                    }
                }
            }

            _fieldsByPath = fieldsByPath.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
            _cacheValid = true;
        }

        #endregion

        #region IRichDisplayFieldGroupCollection

        public void InvalidateCache()
        {
            _cacheValid = false;
        }

        public IEnumerable<string> GroupPaths => Keys;

        public IRichDisplayField FindFieldByPath(string fieldPath)
        {
            if (string.IsNullOrEmpty(fieldPath)) return null;

            EnsureCache();

            return _fieldsByPath!.TryGetValue(fieldPath, out var field) ? field : null;
        }

        public IRichDisplayField FindField(IRichFieldCode code)
        {
            if (!code.IsValid()) return null;

            foreach (var g in Values)
            {
                foreach (var f in g.Fields)
                {
                    if (f.IsMatch(code)) return f;
                }
            }

            return null;
        }

        public IRichDisplayField FindNoneDataFieldByKey(string fieldKey)
            => FindFieldByKeyInCategory(fieldKey, RichFieldGroupCategory.DataFields, negate: true);

        public IRichDisplayField FindDataFieldByKey(string fieldKey)
            => FindFieldByKeyInCategory(fieldKey, RichFieldGroupCategory.DataFields, negate: false);

        private IRichDisplayField FindFieldByKeyInCategory(
            string fieldKey,
            RichFieldGroupCategory category,
            bool negate)
        {
            foreach (var group in Values)
            {
                if (negate == (group.Category == category)) continue;
                if (group.Fields.TryGetField(fieldKey, out var field))
                    return field;
            }
            return null;
        }

        public IRichDisplayField FindDataFieldByPath(string fieldPath)
        {
            if (string.IsNullOrEmpty(fieldPath)) return null;

            EnsureCache();

            return _fieldsByPath!.TryGetValue(fieldPath, out var field)
                   && field.FieldType == RichEditFieldType.MergeField
                ? field
                : null;
        }

        public IRichDisplayFieldGroup FindGroupContainingField(string fieldKey)
        {
            EnsureCache();

            return _fieldsByPath!.TryGetValue(fieldKey, out var group) ? group?.ParentGroup : null;
        }

        public IRichDisplayFieldGroup FindGroupByCategory(RichFieldGroupCategory category)
        {
            if (category == RichFieldGroupCategory.DataFields)
                throw new InvalidOperationException("Data category can return multiple groups.");

            return Values.SingleOrDefault(x => x.Category == category);
        }

        public IRichDisplayFieldGroupReadOnlyCollection GetDataFieldGroups()
            => GetGroupsIn(RichFieldGroupCategory.DataFields);

        public IRichDisplayFieldGroupReadOnlyCollection GetNoneDataFieldGroups()
            => GetGroupsNotIn(RichFieldGroupCategory.DataFields);

        public IReadOnlyCollection<IRichDisplayField> GetNoneDataFields()
            => Values
                .Where(static x => x.Category != RichFieldGroupCategory.DataFields)
                .SelectMany(static x => x.Fields)
                .ToArray();

        public IEnumerable<IRichDisplayField> GetAllCalculatedFields()
        {
            var group = FindGroupByCategory(RichFieldGroupCategory.CalculatedFields);
            if (group == null) return [];
            return group.Fields;
        }

        public IEnumerable<IRichDisplayField> GetAllDataFields()
        {
            return [.. Values.Where(x => x.Category == RichFieldGroupCategory.DataFields).SelectMany(x => x.Fields)];
        }

        public IReadOnlyCollection<IRichDisplayField> GetAllFields()
        {
            EnsureCache();
            return _fieldsByPath.Values;
        }

        public IRichDisplayFieldGroupReadOnlyCollection GetGroupsIn(params RichFieldGroupCategory[] categories)
        {
            ArgumentGuardHelper.ArgumentNotNull(categories);
            if (categories.Length == 0) return new RichDisplayFieldGroupCollection();

            var set = categories.ToHashSet();
            return FilterGroups(g => set.Contains(g.Category));
        }

        public IRichDisplayFieldGroupReadOnlyCollection GetGroupsNotIn(params RichFieldGroupCategory[] categories)
        {
            ArgumentGuardHelper.ArgumentNotNull(categories);
            if (categories.Length == 0) return new RichDisplayFieldGroupCollection();

            var set = categories.ToHashSet();
            return FilterGroups(g => !set.Contains(g.Category));
        }

        private IRichDisplayFieldGroupReadOnlyCollection FilterGroups(Func<IRichDisplayFieldGroup, bool> predicate)
        {
            var result = new RichDisplayFieldGroupCollection();
            var groups = Values.Where(predicate).ToArray();
            if (groups.Length > 0) result.AddRange(groups);
            return result;
        }

        public IRichDisplayFieldGroup FindGroup(string path)
            => GetItem(path);

        public bool ContainsGroup(string path)
            => ContainsKey(path);

        public bool TryGetGroup(
            string path,
            out IRichDisplayFieldGroup item)
            => TryGetItem(path, out item);

        public void LoadFromSource(IEnumerable<IRichDisplayFieldGroup> source)
        {
            LoadFrom(source);
            _cacheValid = false;
        }
        #endregion
    }

}
