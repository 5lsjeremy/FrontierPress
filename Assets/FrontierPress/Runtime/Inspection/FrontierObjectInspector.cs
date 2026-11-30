#nullable enable

using System;
using System.Collections.Generic;
using System.Reflection;
using FrontierPress.Model;
using FrontierPress.Processing;
using FrontierPress.World;

namespace FrontierPress.Inspection
{
    /// <summary>
    /// Generic read-only inspector for living FrontierPress objects.
    ///
    /// Native public properties are read from the consumer object.
    /// Runtime-attached properties are read from authoritative QSL state.
    /// </summary>
    public sealed class FrontierObjectInspector :
        IFrontierObjectInspector
    {
        private static readonly HashSet<string> IdentityPropertyNames =
            new HashSet<string>(
                new[]
                {
                    nameof(IFrontierObject.Id),
                    nameof(IFrontierObject.Slug),
                    nameof(IFrontierObject.Type),
                    nameof(IFrontierObject.Types),
                    nameof(IFrontierObject.Status)
                },
                StringComparer.Ordinal);

        public FrontierObjectInspection Inspect(
            IFrontierWorldRuntime world,
            IFrontierObject value)
        {
            if (world == null)
            {
                throw new ArgumentNullException(
                    nameof(world));
            }

            if (value == null)
            {
                throw new ArgumentNullException(
                    nameof(value));
            }

            var nativeProperties =
                ReadNativeProperties(
                    value);

            var attachedProperties =
                ReadAttachedProperties(
                    world.Processing,
                    value);

            var policies =
                ReadPolicies(
                    value);

            return
                new FrontierObjectInspection(
                    value,
                    nativeProperties,
                    attachedProperties,
                    policies);
        }

        private static IReadOnlyList<FrontierPropertyInspection>
            ReadNativeProperties(
                IFrontierObject value)
        {
            var inspections =
                new List<FrontierPropertyInspection>();

            var properties =
                value.GetType()
                    .GetProperties(
                        BindingFlags.Instance |
                        BindingFlags.Public);

            Array.Sort(
                properties,
                (left, right) =>
                    string.Compare(
                        left.Name,
                        right.Name,
                        StringComparison.Ordinal));

            for (var index = 0;
                 index < properties.Length;
                 index++)
            {
                var property =
                    properties[index];

                if (!property.CanRead ||
                    property.GetIndexParameters().Length != 0 ||
                    IdentityPropertyNames.Contains(
                        property.Name))
                {
                    continue;
                }

                object? propertyValue;

                try
                {
                    propertyValue =
                        property.GetValue(
                            value);
                }
                catch (TargetInvocationException)
                {
                    continue;
                }

                inspections.Add(
                    new FrontierPropertyInspection(
                        property.Name,
                        propertyValue,
                        property.PropertyType,
                        FrontierPropertyOrigin.Native));
            }

            return
                inspections.ToArray();
        }

        private static IReadOnlyList<FrontierPropertyInspection>
            ReadAttachedProperties(
                IConsumerProcessingService processing,
                IFrontierObject value)
        {
            var inspections =
                new List<FrontierPropertyInspection>();

            if (!processing.TryGetHandle(
                    value,
                    out var handle) ||
                handle == null)
            {
                return
                    inspections;
            }

            var attachedState =
                processing.GetAttachedState(
                    handle);

            var names =
                new List<string>(
                    attachedState.Keys);

            names.Sort(
                StringComparer.Ordinal);

            for (var index = 0;
                 index < names.Count;
                 index++)
            {
                var name =
                    names[index];

                var propertyValue =
                    attachedState[name];

                inspections.Add(
                    new FrontierPropertyInspection(
                        name,
                        propertyValue,
                        propertyValue?.GetType()
                            ?? typeof(object),
                        FrontierPropertyOrigin.RuntimeAttached));
            }

            return
                inspections.ToArray();
        }

        private static IReadOnlyList<IFrontierPolicy> ReadPolicies(
            IFrontierObject value)
        {
            if (value is IFrontierCharacter character)
            {
                return
                    character.Policies;
            }

            return
                Array.Empty<IFrontierPolicy>();
        }
    }
}
