#nullable enable

using System;
using System.Collections.Generic;

namespace FrontierPress.Model
{
    /// <summary>
    /// Reusable consumer-owned character foundation.
    ///
    /// Characters have stable identity, stable primary Character type,
    /// flexible role/status, controlled additional classifications, and
    /// composable consumer-owned policies.
    ///
    /// The class intentionally contains no universal personality statistics
    /// and no dynamic property bag. Runtime vocabulary is attached through
    /// QSL only when an exact character legitimately receives it.
    /// </summary>
    public abstract class FrontierCharacterBase :
        FrontierObjectBase,
        IFrontierCharacter
    {
        private readonly List<IFrontierPolicy> _policies =
            new List<IFrontierPolicy>();

        protected FrontierCharacterBase(
            string slug,
            string displayName,
            string role = "unknown",
            string status = "unknown")
            : base(
                slug,
                FrontierObjectType.Character,
                status)
        {
            DisplayName =
                RequireText(
                    displayName,
                    nameof(displayName));

            Role =
                RequireText(
                    role,
                    nameof(role));
        }

        protected FrontierCharacterBase(
            Guid id,
            string slug,
            string displayName,
            string role = "unknown",
            string status = "unknown")
            : base(
                id,
                slug,
                FrontierObjectType.Character,
                status)
        {
            DisplayName =
                RequireText(
                    displayName,
                    nameof(displayName));

            Role =
                RequireText(
                    role,
                    nameof(role));
        }

        public string DisplayName { get; }

        public string Role { get; private set; }

        public IReadOnlyList<IFrontierPolicy> Policies =>
            _policies.ToArray();

        public bool HasPolicy(
            string policySlug)
        {
            if (string.IsNullOrWhiteSpace(
                    policySlug))
            {
                return false;
            }

            for (var index = 0;
                 index < _policies.Count;
                 index++)
            {
                if (string.Equals(
                        _policies[index].Slug,
                        policySlug,
                        StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        protected bool AddCharacterType(
            FrontierObjectType type)
        {
            return
                AddType(
                    type);
        }

        protected bool AddPolicy(
            IFrontierPolicy policy)
        {
            if (policy == null)
            {
                throw new ArgumentNullException(
                    nameof(policy));
            }

            if (HasPolicy(
                    policy.Slug))
            {
                return false;
            }

            _policies.Add(
                policy);

            return true;
        }

        protected bool SetRole(
            string role)
        {
            var next =
                RequireText(
                    role,
                    nameof(role));

            if (string.Equals(
                    Role,
                    next,
                    StringComparison.Ordinal))
            {
                return false;
            }

            Role =
                next;

            return true;
        }

        protected bool SetCharacterStatus(
            string status)
        {
            return
                SetStatus(
                    status);
        }
    }
}
