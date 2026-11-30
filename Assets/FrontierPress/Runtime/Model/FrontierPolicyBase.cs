#nullable enable

using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrontierPress.Model
{
    /// <summary>
    /// Asset-authored FrontierPress policy definition.
    ///
    /// Policies are reusable definitions shared by world objects.
    /// Runtime evaluation results and consumer state never mutate
    /// this asset.
    /// </summary>
    public abstract class FrontierPolicyBase :
        ScriptableObject,
        IFrontierPolicy
    {
        [SerializeField]
        private string _id = string.Empty;

        [SerializeField]
        private string _slug = string.Empty;

        [SerializeField]
        private string _policyKind = string.Empty;

        [SerializeField]
        private string _status = "active";

        [SerializeField]
        private List<FrontierObjectType> _additionalTypes =
            new List<FrontierObjectType>();

        public Guid Id
        {
            get
            {
                if (!Guid.TryParse(
                        _id,
                        out var id) ||
                    id == Guid.Empty)
                {
                    return Guid.Empty;
                }

                return id;
            }
        }

        public string Slug =>
            _slug;

        public FrontierObjectType Type =>
            FrontierObjectType.Policy;

        public IReadOnlyList<FrontierObjectType> Types
        {
            get
            {
                var types =
                    new List<FrontierObjectType>
                    {
                        FrontierObjectType.Policy
                    };

                for (var index = 0;
                     index < _additionalTypes.Count;
                     index++)
                {
                    var type =
                        _additionalTypes[index];

                    if (!types.Contains(
                            type))
                    {
                        types.Add(
                            type);
                    }
                }

                return
                    types.ToArray();
            }
        }

        public string Status =>
            _status;

        public string PolicyKind =>
            _policyKind;

        /// <summary>
        /// Editor/import tooling uses this method to establish stable
        /// authored identity and definition metadata.
        ///
        /// Runtime gameplay should treat the resulting asset as immutable.
        /// </summary>
        public void ConfigureDefinition(
            Guid id,
            string slug,
            string policyKind,
            string status = "active")
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException(
                    "Policy identity cannot be empty.",
                    nameof(id));
            }

            if (string.IsNullOrWhiteSpace(
                    slug))
            {
                throw new ArgumentException(
                    "Policy slug cannot be empty.",
                    nameof(slug));
            }

            if (string.IsNullOrWhiteSpace(
                    policyKind))
            {
                throw new ArgumentException(
                    "Policy kind cannot be empty.",
                    nameof(policyKind));
            }

            if (string.IsNullOrWhiteSpace(
                    status))
            {
                throw new ArgumentException(
                    "Policy status cannot be empty.",
                    nameof(status));
            }

            _id =
                id.ToString(
                    "D");

            _slug =
                slug.Trim();

            _policyKind =
                policyKind.Trim();

            _status =
                status.Trim();
        }

        public bool HasType(
            FrontierObjectType type)
        {
            if (type ==
                FrontierObjectType.Policy)
            {
                return true;
            }

            return
                _additionalTypes.Contains(
                    type);
        }

        public bool AddDefinitionType(
            FrontierObjectType type)
        {
            if (type ==
                FrontierObjectType.Policy)
            {
                return false;
            }

            if (_additionalTypes.Contains(
                    type))
            {
                return false;
            }

            _additionalTypes.Add(
                type);

            return true;
        }

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(
                    _id) ||
                !Guid.TryParse(
                    _id,
                    out var id) ||
                id == Guid.Empty)
            {
                _id =
                    Guid.NewGuid()
                        .ToString("D");
            }

            _slug =
                _slug?.Trim()
                ?? string.Empty;

            _policyKind =
                _policyKind?.Trim()
                ?? string.Empty;

            _status =
                string.IsNullOrWhiteSpace(
                    _status)
                    ? "active"
                    : _status.Trim();
        }
#endif
    }
}
