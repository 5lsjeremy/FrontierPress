#nullable enable

using System;
using System.Collections.Generic;

namespace FrontierPress.Model
{
    /// <summary>
    /// Base identity and classification for FrontierPress objects.
    ///
    /// Id, Slug, and the primary Type are immutable.
    /// Additional classifications and Status change only through
    /// controlled methods.
    ///
    /// Runtime properties do not belong here. QSL attached state remains
    /// the authoritative mechanism for vocabulary introduced by experience.
    /// </summary>
    public abstract class FrontierObjectBase :
        IFrontierObject
    {
        private readonly List<FrontierObjectType> _types =
            new List<FrontierObjectType>();

        protected FrontierObjectBase(
            string slug,
            FrontierObjectType type,
            string status)
            : this(
                Guid.NewGuid(),
                slug,
                type,
                status)
        {
        }

        protected FrontierObjectBase(
            Guid id,
            string slug,
            FrontierObjectType type,
            string status)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException(
                    "Frontier object identity cannot be empty.",
                    nameof(id));
            }

            Id =
                id;

            Slug =
                RequireText(
                    slug,
                    nameof(slug));

            Type =
                type;

            Status =
                RequireText(
                    status,
                    nameof(status));

            _types.Add(
                type);
        }

        public Guid Id { get; }

        public string Slug { get; }

        public FrontierObjectType Type { get; }

        public IReadOnlyList<FrontierObjectType> Types =>
            _types.ToArray();

        public string Status { get; private set; }

        public bool HasType(
            FrontierObjectType type)
        {
            return
                _types.Contains(
                    type);
        }

        protected bool AddType(
            FrontierObjectType type)
        {
            if (_types.Contains(
                    type))
            {
                return false;
            }

            _types.Add(
                type);

            return true;
        }

        protected bool SetStatus(
            string status)
        {
            var next =
                RequireText(
                    status,
                    nameof(status));

            if (string.Equals(
                    Status,
                    next,
                    StringComparison.Ordinal))
            {
                return false;
            }

            Status =
                next;

            return true;
        }

        protected static string RequireText(
            string value,
            string parameterName)
        {
            if (string.IsNullOrWhiteSpace(
                    value))
            {
                throw new ArgumentException(
                    "A non-empty value is required.",
                    parameterName);
            }

            return
                value.Trim();
        }
    }
}
