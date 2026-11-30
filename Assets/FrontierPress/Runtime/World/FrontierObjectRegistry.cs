#nullable enable

using System;
using System.Collections.Generic;
using FrontierPress.Model;

namespace FrontierPress.World
{
    public sealed class FrontierObjectRegistry :
        IFrontierObjectRegistry
    {
        private readonly Dictionary<string, IFrontierObject> _bySlug =
            new Dictionary<string, IFrontierObject>(
                StringComparer.Ordinal);

        private readonly Dictionary<Guid, IFrontierObject> _byId =
            new Dictionary<Guid, IFrontierObject>();

        private readonly List<IFrontierObject> _objects =
            new List<IFrontierObject>();

        public int Count =>
            _objects.Count;

        public IReadOnlyList<IFrontierObject> Objects =>
            _objects.ToArray();

        public bool Register(
            IFrontierObject value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(
                    nameof(value));
            }

            if (value.Id == Guid.Empty)
            {
                throw new ArgumentException(
                    "Registered Frontier objects require a non-empty Id.",
                    nameof(value));
            }

            if (string.IsNullOrWhiteSpace(
                    value.Slug))
            {
                throw new ArgumentException(
                    "Registered Frontier objects require a slug.",
                    nameof(value));
            }

            if (_bySlug.TryGetValue(
                    value.Slug,
                    out var bySlug))
            {
                return
                    ReferenceEquals(
                        bySlug,
                        value);
            }

            if (_byId.TryGetValue(
                    value.Id,
                    out var byId))
            {
                return
                    ReferenceEquals(
                        byId,
                        value);
            }

            _bySlug.Add(
                value.Slug,
                value);

            _byId.Add(
                value.Id,
                value);

            _objects.Add(
                value);

            return true;
        }

        public bool ContainsSlug(
            string slug)
        {
            if (string.IsNullOrWhiteSpace(
                    slug))
            {
                return false;
            }

            return
                _bySlug.ContainsKey(
                    slug);
        }

        public bool ContainsId(
            Guid id)
        {
            if (id == Guid.Empty)
            {
                return false;
            }

            return
                _byId.ContainsKey(
                    id);
        }

        public bool TryGet(
            string slug,
            out IFrontierObject? value)
        {
            if (string.IsNullOrWhiteSpace(
                    slug))
            {
                value =
                    null;

                return false;
            }

            return
                _bySlug.TryGetValue(
                    slug,
                    out value);
        }

        public bool TryGet(
            Guid id,
            out IFrontierObject? value)
        {
            if (id == Guid.Empty)
            {
                value =
                    null;

                return false;
            }

            return
                _byId.TryGetValue(
                    id,
                    out value);
        }

        public bool TryGet<T>(
            string slug,
            out T? value)
            where T : class, IFrontierObject
        {
            value =
                null;

            if (!TryGet(
                    slug,
                    out var candidate))
            {
                return false;
            }

            value =
                candidate as T;

            return
                value != null;
        }

        public bool TryGet<T>(
            Guid id,
            out T? value)
            where T : class, IFrontierObject
        {
            value =
                null;

            if (!TryGet(
                    id,
                    out var candidate))
            {
                return false;
            }

            value =
                candidate as T;

            return
                value != null;
        }

        public IReadOnlyList<IFrontierObject> GetByPrimaryType(
            FrontierObjectType type)
        {
            var matches =
                new List<IFrontierObject>();

            for (var index = 0;
                 index < _objects.Count;
                 index++)
            {
                var value =
                    _objects[index];

                if (value.Type ==
                    type)
                {
                    matches.Add(
                        value);
                }
            }

            return
                matches.ToArray();
        }

        public IReadOnlyList<IFrontierObject> GetByType(
            FrontierObjectType type)
        {
            var matches =
                new List<IFrontierObject>();

            for (var index = 0;
                 index < _objects.Count;
                 index++)
            {
                var value =
                    _objects[index];

                if (ContainsType(
                        value,
                        type))
                {
                    matches.Add(
                        value);
                }
            }

            return
                matches.ToArray();
        }

        public IReadOnlyList<IFrontierObject> GetByTypes(
            IReadOnlyCollection<FrontierObjectType> types,
            FrontierTypeMatch match = FrontierTypeMatch.Any)
        {
            ValidateTypes(
                types);

            var matches =
                new List<IFrontierObject>();

            for (var index = 0;
                 index < _objects.Count;
                 index++)
            {
                var value =
                    _objects[index];

                if (MatchesTypes(
                        value,
                        types,
                        match))
                {
                    matches.Add(
                        value);
                }
            }

            return
                matches.ToArray();
        }

        public IReadOnlyList<T> GetByTypes<T>(
            IReadOnlyCollection<FrontierObjectType> types,
            FrontierTypeMatch match = FrontierTypeMatch.Any)
            where T : class, IFrontierObject
        {
            ValidateTypes(
                types);

            var matches =
                new List<T>();

            for (var index = 0;
                 index < _objects.Count;
                 index++)
            {
                var typed =
                    _objects[index] as T;

                if (typed == null)
                {
                    continue;
                }

                if (MatchesTypes(
                        typed,
                        types,
                        match))
                {
                    matches.Add(
                        typed);
                }
            }

            return
                matches.ToArray();
        }

        public void Clear()
        {
            _objects.Clear();
            _bySlug.Clear();
            _byId.Clear();
        }

        private static bool MatchesTypes(
            IFrontierObject value,
            IReadOnlyCollection<FrontierObjectType> types,
            FrontierTypeMatch match)
        {
            if (match ==
                FrontierTypeMatch.All)
            {
                foreach (var type in types)
                {
                    if (!ContainsType(
                            value,
                            type))
                    {
                        return false;
                    }
                }

                return true;
            }

            foreach (var type in types)
            {
                if (ContainsType(
                        value,
                        type))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ContainsType(
            IFrontierObject value,
            FrontierObjectType type)
        {
            for (var index = 0;
                 index < value.Types.Count;
                 index++)
            {
                if (value.Types[index] ==
                    type)
                {
                    return true;
                }
            }

            return false;
        }

        private static void ValidateTypes(
            IReadOnlyCollection<FrontierObjectType> types)
        {
            if (types == null)
            {
                throw new ArgumentNullException(
                    nameof(types));
            }

            if (types.Count == 0)
            {
                throw new ArgumentException(
                    "At least one Frontier object type is required.",
                    nameof(types));
            }
        }
    }
}
