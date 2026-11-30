#nullable enable

using System;
using System.Collections.Generic;
using FrontierPress.Model;

namespace FrontierPress.World
{
    public interface IFrontierObjectRegistry
    {
        int Count { get; }

        IReadOnlyList<IFrontierObject> Objects { get; }

        bool Register(
            IFrontierObject value);

        bool ContainsSlug(
            string slug);

        bool ContainsId(
            Guid id);

        bool TryGet(
            string slug,
            out IFrontierObject? value);

        bool TryGet(
            Guid id,
            out IFrontierObject? value);

        bool TryGet<T>(
            string slug,
            out T? value)
            where T : class, IFrontierObject;

        bool TryGet<T>(
            Guid id,
            out T? value)
            where T : class, IFrontierObject;

        IReadOnlyList<IFrontierObject> GetByPrimaryType(
            FrontierObjectType type);

        IReadOnlyList<IFrontierObject> GetByType(
            FrontierObjectType type);

        IReadOnlyList<IFrontierObject> GetByTypes(
            IReadOnlyCollection<FrontierObjectType> types,
            FrontierTypeMatch match = FrontierTypeMatch.Any);

        IReadOnlyList<T> GetByTypes<T>(
            IReadOnlyCollection<FrontierObjectType> types,
            FrontierTypeMatch match = FrontierTypeMatch.Any)
            where T : class, IFrontierObject;

        void Clear();
    }
}
