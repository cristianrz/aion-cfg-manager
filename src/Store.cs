using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;

namespace AionCfgManager
{
    /// <summary>Profiles are folders that hold one copy of each settings file.</summary>
    public class Store
    {
        public const string SystemName = "system.cfg", GraphicsName = "SystemOptionGraphics.cfg";
        public static readonly string[] FileNames = { SystemName, GraphicsName };
        const string DefaultFolder = @"C:\Games\Origin";

        readonly string root, settings;
        readonly ILocker locker;

        /// <summary>Full paths of the game's own files, in the order of FileNames.</summary>
        public string[] GameFiles;

        public Store(string root, ILocker locker)
        {
            this.root = root;
            this.locker = locker;
            settings = Path.Combine(root, "game-files.txt");
            GameFiles = new[] { Path.Combine(DefaultFolder, SystemName), Path.Combine(DefaultFolder, GraphicsName) };
            if (File.Exists(settings))
            {
                string[] lines = File.ReadAllLines(settings);
                if (lines.Length >= 2) GameFiles = new[] { lines[0], lines[1] };
            }
            UpdateStarterProfiles();
        }

        string ProfilesDir { get { return Path.Combine(root, "profiles"); } }
        public string BackupsDir { get { return Path.Combine(root, "backups"); } }

        public string FileOf(string profile, int which) { return Path.Combine(Path.Combine(ProfilesDir, profile), FileNames[which]); }

        public void SetGameFiles(string systemCfg, string graphicsCfg)
        {
            GameFiles = new[] { systemCfg, graphicsCfg };
            Directory.CreateDirectory(root);
            File.WriteAllLines(settings, GameFiles);
        }

        // ---- profiles ----

        const string StarterVersion = "3";

        /// <summary>SHA-256 of both files together, for starter profiles that a later version replaced.</summary>
        static readonly Dictionary<string, string> OldStarters = new Dictionary<string, string>
        {
            { "Max FPS", "1c6c7a9ae3af85de1fdde382127f06740de3037ff28a253e67360cd20ac77e7b" },
            { "My current settings", "2f6f6375bb3cd8e0387ad4873293b09b32a0f88b0cf53fd17e160a0d676d5e10" },
            { "Tuned (a friend lines)", "813c469d4296767fe4afa38623db08f5b04573598e9a83cb0023f412d6ff780c" },
            { "Claude's choice", "48af4da5f2666e373d158fc74180a7a91eefb78b2ec00bd138bf3bde305e5214" },
        };

        /// <summary>
        /// Adds the embedded starter profiles ("profile/NAME/FILE") once per version. Existing profiles are never
        /// overwritten, and an old starter profile is only removed if it was not edited.
        /// </summary>
        void UpdateStarterProfiles()
        {
            string mark = Path.Combine(root, "starter-version.txt");
            if (Directory.Exists(ProfilesDir) && File.Exists(mark) && File.ReadAllText(mark).Trim() == StarterVersion) return;
            Directory.CreateDirectory(ProfilesDir);
            foreach (KeyValuePair<string, string> o in OldStarters)
                if (File.Exists(FileOf(o.Key, 0)) && File.Exists(FileOf(o.Key, 1)) && Hash(o.Key) == o.Value) Delete(o.Key);

            Assembly a = Assembly.GetExecutingAssembly();
            List<string> kept = Profiles();
            foreach (string res in a.GetManifestResourceNames())
            {
                string[] p = res.Split('/');
                if (p.Length != 3 || p[0] != "profile" || kept.Contains(p[1])) continue;
                Directory.CreateDirectory(Path.Combine(ProfilesDir, p[1]));
                using (Stream s = a.GetManifestResourceStream(res))
                using (FileStream f = File.Create(Path.Combine(Path.Combine(ProfilesDir, p[1]), p[2])))
                    s.CopyTo(f);
            }
            File.WriteAllText(mark, StarterVersion);
        }

        string Hash(string profile)
        {
            using (MemoryStream m = new MemoryStream())
            using (SHA256 h = SHA256.Create())
            {
                for (int i = 0; i < 2; i++)
                {
                    byte[] b = File.ReadAllBytes(FileOf(profile, i));
                    m.Write(b, 0, b.Length);
                }
                return BitConverter.ToString(h.ComputeHash(m.ToArray())).Replace("-", "").ToLowerInvariant();
            }
        }

        /// <summary>The profile's description, or an empty string.</summary>
        public string NoteOf(string profile)
        {
            string f = Path.Combine(Path.Combine(ProfilesDir, profile), "note.txt");
            return File.Exists(f) ? File.ReadAllText(f).Trim() : "";
        }

        public List<string> Profiles()
        {
            List<string> l = new List<string>();
            foreach (string d in Directory.GetDirectories(ProfilesDir))
                if (File.Exists(Path.Combine(d, SystemName)) && File.Exists(Path.Combine(d, GraphicsName))) l.Add(Path.GetFileName(d));
            l.Sort(StringComparer.CurrentCultureIgnoreCase);
            return l;
        }

        string NewDir(string name)
        {
            name = (name ?? "").Trim();
            if (name == "" || name.Length > 60 || name.EndsWith(".") || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.IndexOfAny("\\/:*?\"<>|".ToCharArray()) >= 0)
                throw new ArgumentException("Use a name of up to 60 characters, without \\ / : * ? \" < > | and without a dot at the end.");
            string d = Path.Combine(ProfilesDir, name);
            if (Directory.Exists(d)) throw new ArgumentException("There is already a profile called " + name + ".");
            return d;
        }

        /// <summary>Checks that the two files are what they should be, and returns their bytes.</summary>
        public static byte[][] ReadPair(string systemCfg, string graphicsCfg)
        {
            byte[][] b = { File.ReadAllBytes(systemCfg), File.ReadAllBytes(graphicsCfg) };
            for (int i = 0; i < 2; i++)
            {
                CfgFile f;
                try { f = CfgFile.FromBytes(b[i]); }
                catch (InvalidDataException ex) { throw new InvalidDataException(FileNames[i] + ": " + ex.Message); }
                if (f.IsSystemCfg != (i == 0)) throw new InvalidDataException("The file chosen for " + FileNames[i] + " is the other kind of settings file.");
            }
            return b;
        }

        public void Create(string name, string systemCfg, string graphicsCfg)
        {
            string d = NewDir(name);
            byte[][] b = ReadPair(systemCfg, graphicsCfg);
            Directory.CreateDirectory(d);
            for (int i = 0; i < 2; i++) File.WriteAllBytes(Path.Combine(d, FileNames[i]), b[i]);
        }

        public void UpdateFromGame(string profile)
        {
            byte[][] b = ReadPair(GameFiles[0], GameFiles[1]);
            for (int i = 0; i < 2; i++) File.WriteAllBytes(FileOf(profile, i), b[i]);
        }

        public void Rename(string from, string to) { Directory.Move(Path.Combine(ProfilesDir, from), NewDir(to)); }

        public void Delete(string profile) { Directory.Delete(Path.Combine(ProfilesDir, profile), true); }

        // ---- game files ----

        public LockState StateOf(int which) { return locker.StateOf(GameFiles[which]); }
        /// <summary>Locks system.cfg only. The game must be able to write SystemOptionGraphics.cfg, or it shows an error at startup.</summary>
        public void LockGame() { locker.Unlock(GameFiles[1]); locker.Lock(GameFiles[0]); }
        public void UnlockGame() { foreach (string f in GameFiles) locker.Unlock(f); }

        /// <summary>The profile whose two files are identical to the game's, or null.</summary>
        public string ActiveProfile()
        {
            try
            {
                byte[] a = File.ReadAllBytes(GameFiles[0]), b = File.ReadAllBytes(GameFiles[1]);
                foreach (string p in Profiles())
                    if (Same(File.ReadAllBytes(FileOf(p, 0)), a) && Same(File.ReadAllBytes(FileOf(p, 1)), b)) return p;
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return null;
        }

        /// <summary>
        /// Backs up the game's files, replaces both with the profile's, locks system.cfg and checks the result.
        /// If any step fails, the previous files and their lock are put back. Returns the backup folder.
        /// </summary>
        public string Apply(string profile)
        {
            byte[][] next = ReadPair(FileOf(profile, 0), FileOf(profile, 1));
            foreach (string f in GameFiles)
                if (!File.Exists(f)) throw new FileNotFoundException("The game file was not found: " + f + "\n\nPress Change folder to choose your Aion folder.");

            LockState[] before = { StateOf(0), StateOf(1) };
            byte[][] old = new byte[2][];
            string backup = null;
            try
            {
                for (int i = 0; i < 2; i++)
                {
                    locker.Unlock(GameFiles[i]);
                    old[i] = File.ReadAllBytes(GameFiles[i]);
                }
                backup = Backup(old);
                for (int i = 0; i < 2; i++) File.WriteAllBytes(GameFiles[i], next[i]);
                LockGame();
                for (int i = 0; i < 2; i++)
                    if (!Same(File.ReadAllBytes(GameFiles[i]), next[i])) throw new IOException(GameFiles[i] + " does not hold the new settings.");
                CheckLocked(GameFiles[0]);
                return backup;
            }
            catch (Exception ex)
            {
                string failed = "";
                for (int i = 0; i < 2; i++)
                    try
                    {
                        if (old[i] != null)
                        {
                            locker.Unlock(GameFiles[i]);
                            File.WriteAllBytes(GameFiles[i], old[i]);
                        }
                        if (before[i] == LockState.Locked) locker.Lock(GameFiles[i]);
                    }
                    catch (Exception) { failed += "\n" + GameFiles[i]; }
                throw new IOException(ex.Message + (failed == ""
                    ? "\n\nYour previous files were put back."
                    : "\n\nThese files could not be put back:" + failed + (backup == null ? "" : "\n\nTheir backup is in " + backup)), ex);
            }
        }

        string Backup(byte[][] files)
        {
            string stem = Path.Combine(BackupsDir, DateTime.Now.ToString("yyyy-MM-dd HH.mm.ss", CultureInfo.InvariantCulture)), d = stem;
            for (int n = 2; Directory.Exists(d); n++) d = stem + " (" + n + ")";
            Directory.CreateDirectory(d);
            for (int i = 0; i < 2; i++) File.WriteAllBytes(Path.Combine(d, FileNames[i]), files[i]);
            return d;
        }

        /// <summary>The file must be locked and refuse writing.</summary>
        void CheckLocked(string path)
        {
            if (locker.StateOf(path) != LockState.Locked) throw new IOException(path + " could not be locked.");
            try { using (File.Open(path, FileMode.Open, FileAccess.Write, FileShare.ReadWrite)) { } }
            catch (UnauthorizedAccessException) { return; }
            throw new IOException(path + " can still be written to after locking.");
        }

        public static bool Same(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }
    }
}
