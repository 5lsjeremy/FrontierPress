#nullable enable

using System;
using System.IO;
using FrontierPress.World;
using UnityEngine;

namespace FrontierPress.Persistence
{
    /// <summary>
    /// Durable JSON-backed world snapshot store.
    ///
    /// Logical world capture/hydration remains the responsibility of
    /// IFrontierWorldSnapshotService. This class owns only slot/file
    /// persistence.
    /// </summary>
    public sealed class FrontierJsonSaveStore :
        IFrontierSaveStore
    {
        private const string SaveFolderName =
            "FrontierPress";

        private const string SaveExtension =
            ".json";

        private const string TemporaryExtension =
            ".tmp";

        private readonly string _rootPath;

        public FrontierJsonSaveStore()
            : this(
                Path.Combine(
                    Application.persistentDataPath,
                    SaveFolderName))
        {
        }

        public FrontierJsonSaveStore(
            string rootPath)
        {
            if (string.IsNullOrWhiteSpace(
                    rootPath))
            {
                throw new ArgumentException(
                    "A save root path is required.",
                    nameof(rootPath));
            }

            _rootPath =
                Path.GetFullPath(
                    rootPath);
        }

        public string RootPath =>
            _rootPath;

        public bool Exists(
            string slot)
        {
            return
                File.Exists(
                    GetSlotPath(
                        slot));
        }

        public void Save(
            string slot,
            FrontierWorldSnapshot snapshot)
        {
            if (snapshot == null)
            {
                throw new ArgumentNullException(
                    nameof(snapshot));
            }

            ValidateSnapshot(
                snapshot);

            Directory.CreateDirectory(
                _rootPath);

            var path =
                GetSlotPath(
                    slot);

            var temporaryPath =
                path +
                TemporaryExtension;

            var json =
                JsonUtility.ToJson(
                    snapshot,
                    true);

            if (string.IsNullOrWhiteSpace(
                    json))
            {
                throw new InvalidOperationException(
                    "World snapshot serialization produced empty JSON.");
            }

            File.WriteAllText(
                temporaryPath,
                json);

            try
            {
                if (File.Exists(
                        path))
                {
                    File.Delete(
                        path);
                }

                File.Move(
                    temporaryPath,
                    path);
            }
            finally
            {
                if (File.Exists(
                        temporaryPath))
                {
                    File.Delete(
                        temporaryPath);
                }
            }
        }

        public FrontierWorldSnapshot Load(
            string slot)
        {
            var path =
                GetSlotPath(
                    slot);

            if (!File.Exists(
                    path))
            {
                throw new FileNotFoundException(
                    $"FrontierPress save slot '{slot}' does not exist.",
                    path);
            }

            var json =
                File.ReadAllText(
                    path);

            if (string.IsNullOrWhiteSpace(
                    json))
            {
                throw new InvalidDataException(
                    $"FrontierPress save slot '{slot}' is empty.");
            }

            FrontierWorldSnapshot? snapshot;

            try
            {
                snapshot =
                    JsonUtility.FromJson<FrontierWorldSnapshot>(
                        json);
            }
            catch (Exception exception)
            {
                throw new InvalidDataException(
                    $"FrontierPress save slot '{slot}' contains invalid JSON.",
                    exception);
            }

            if (snapshot == null)
            {
                throw new InvalidDataException(
                    $"FrontierPress save slot '{slot}' produced no snapshot.");
            }

            ValidateSnapshot(
                snapshot);

            return
                snapshot;
        }

        public bool Delete(
            string slot)
        {
            var path =
                GetSlotPath(
                    slot);

            if (!File.Exists(
                    path))
            {
                return false;
            }

            File.Delete(
                path);

            return true;
        }

        private string GetSlotPath(
            string slot)
        {
            var safeSlot =
                ValidateSlot(
                    slot);

            var combined =
                Path.GetFullPath(
                    Path.Combine(
                        _rootPath,
                        safeSlot +
                        SaveExtension));

            var rootWithSeparator =
                _rootPath.TrimEnd(
                    Path.DirectorySeparatorChar,
                    Path.AltDirectorySeparatorChar) +
                Path.DirectorySeparatorChar;

            if (!combined.StartsWith(
                    rootWithSeparator,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Save slot resolved outside the FrontierPress save root.");
            }

            return
                combined;
        }

        private static string ValidateSlot(
            string slot)
        {
            if (string.IsNullOrWhiteSpace(
                    slot))
            {
                throw new ArgumentException(
                    "Save slot cannot be empty.",
                    nameof(slot));
            }

            var value =
                slot.Trim();

            if (value == "." ||
                value == "..")
            {
                throw new ArgumentException(
                    "Save slot is invalid.",
                    nameof(slot));
            }

            var invalid =
                Path.GetInvalidFileNameChars();

            for (var index = 0;
                 index < value.Length;
                 index++)
            {
                var character =
                    value[index];

                for (var invalidIndex = 0;
                     invalidIndex < invalid.Length;
                     invalidIndex++)
                {
                    if (character ==
                        invalid[invalidIndex])
                    {
                        throw new ArgumentException(
                            $"Save slot contains invalid character '{character}'.",
                            nameof(slot));
                    }
                }
            }

            if (value.Contains("/") ||
                value.Contains(@"\"))
            {
                throw new ArgumentException(
                    "Save slot cannot contain path separators.",
                    nameof(slot));
            }

            return
                value;
        }

        private static void ValidateSnapshot(
            FrontierWorldSnapshot snapshot)
        {
            if (snapshot.Version !=
                FrontierWorldSnapshot.CurrentVersion)
            {
                throw new InvalidDataException(
                    $"Unsupported FrontierPress save version " +
                    $"'{snapshot.Version}'.");
            }

            if (snapshot.Objects == null)
            {
                throw new InvalidDataException(
                    "FrontierPress snapshot has no object collection.");
            }
        }
    }
}
