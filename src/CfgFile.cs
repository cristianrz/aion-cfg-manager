using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace AionCfgManager
{
    /// <summary>
    /// Codec and model for Aion's two settings files.
    /// SystemOptionGraphics.cfg is plain text. In system.cfg:
    /// Lines are separated by CRLF. Lines starting with "--" and empty lines are plain text;
    /// in every other line each byte is XORed with 0xFF. Decoded lines look like: name = "value"
    /// </summary>
    public class CfgFile
    {
        public static readonly Encoding Latin1 = Encoding.GetEncoding(28591);
        static readonly Regex SettingLine = new Regex("^\\s*([^\\s=\"]+)\\s*=\\s*\"([^\"]*)\"\\s*$");
        static readonly Regex NameRule = new Regex("^[A-Za-z][A-Za-z0-9_.]*$");

        public class Entry
        {
            public string Text;        // decoded line
            public string Name;        // null when the line is not a setting
            public string Value;
            public string SavedValue;  // value on disk, null when newly added

            public bool Changed { get { return Name != null && Value != SavedValue; } }
        }

        public readonly List<Entry> Entries = new List<Entry>();
        readonly bool encoded;
        bool removedAny;

        CfgFile(bool encoded) { this.encoded = encoded; }

        public bool Dirty
        {
            get { return removedAny || Entries.Exists(delegate(Entry e) { return e.Changed; }); }
        }

        /// <summary>XOR is its own inverse, so this both decodes and encodes one line.</summary>
        static string Flip(string line)
        {
            if (line.StartsWith("--", StringComparison.Ordinal)) return line;
            char[] c = line.ToCharArray();
            for (int i = 0; i < c.Length; i++) c[i] = (char)(c[i] ^ 0xFF);
            return new string(c);
        }

        /// <summary>Reads either file. The kind is told apart by content, not by name.</summary>
        public static CfgFile FromBytes(byte[] data)
        {
            string raw = Latin1.GetString(data);
            if (raw.Contains("\u00EF\u00BF\u00BD"))
                throw new InvalidDataException("This copy of system.cfg is damaged. Another program saved it as text, which destroyed the encoded settings. Use the original file or a backup.");
            CfgFile f = Parse(raw, !raw.TrimStart().StartsWith("[AION]", StringComparison.OrdinalIgnoreCase));
            if (!f.Entries.Exists(delegate(Entry e) { return e.Name != null; }))
                throw new InvalidDataException("No Aion settings were found in this file.");
            return f;
        }

        /// <summary>True for system.cfg, false for SystemOptionGraphics.cfg.</summary>
        public bool IsSystemCfg { get { return encoded; } }

        /// <summary>Reads text made by Export, to take its values from.</summary>
        public static CfgFile FromPlainText(string text)
        {
            CfgFile f = Parse(text.Replace("\r\n", "\n").Replace("\n", "\r\n"), false);
            if (!f.Entries.Exists(delegate(Entry e) { return e.Name != null; }))
                throw new InvalidDataException("No settings were found in this text file.");
            return f;
        }

        static CfgFile Parse(string raw, bool encoded)
        {
            CfgFile f = new CfgFile(encoded);
            foreach (string line in raw.Split(new[] { "\r\n" }, StringSplitOptions.None))
            {
                Entry e = new Entry();
                e.Text = encoded ? Flip(line) : line;
                Match m = e.Text.StartsWith("--", StringComparison.Ordinal) ? Match.Empty : SettingLine.Match(e.Text);
                if (m.Success)
                {
                    e.Name = m.Groups[1].Value;
                    e.Value = e.SavedValue = m.Groups[2].Value;
                }
                f.Entries.Add(e);
            }
            return f;
        }

        static string LineOf(Entry e)
        {
            // Untouched lines are written back exactly as they were read.
            return e.Changed ? e.Name + " = \"" + e.Value + "\"" : e.Text;
        }

        public string ToPlainText()
        {
            return string.Join("\r\n", Entries.ConvertAll<string>(LineOf).ToArray());
        }

        public byte[] ToBytes()
        {
            return Latin1.GetBytes(string.Join("\r\n",
                Entries.ConvertAll<string>(delegate(Entry e) { return encoded ? Flip(LineOf(e)) : LineOf(e); }).ToArray()));
        }

        public Entry Find(string name)
        {
            return Entries.Find(delegate(Entry e)
            { return e.Name != null && string.Equals(e.Name, name, StringComparison.OrdinalIgnoreCase); });
        }

        public Entry Add(string name, string value)
        {
            name = (name ?? "").Trim();
            if (!NameRule.IsMatch(name)) throw new ArgumentException("A setting name can only use letters, digits, _ and ., and must start with a letter.");
            if (Find(name) != null) throw new ArgumentException(name + " is already in the file.");
            Entry e = new Entry();
            e.Name = name;
            e.Value = Normalise(null, value);
            int at = Entries.Count;
            while (at > 0 && Entries[at - 1].Text == "") at--;
            Entries.Insert(at, e);
            if (at == Entries.Count - 1) Entries.Add(new Entry { Text = "" });
            return e;
        }

        public void Remove(Entry e)
        {
            Entries.Remove(e);
            if (e.SavedValue != null) removedAny = true;
        }

        /// <summary>Checks a typed value against the saved one and keeps the game's number format.</summary>
        public static string Normalise(string saved, string typed)
        {
            typed = (typed ?? "").Trim();
            foreach (char c in typed)
                if (c == '"' || c < ' ' || c > 0xFF)
                    throw new ArgumentException("Values cannot contain quotes, line breaks or characters outside Latin-1.");
            if (saved == null || typed == saved) return typed;
            if (Regex.IsMatch(saved, "^-?\\d+$"))
            {
                if (!Regex.IsMatch(typed, "^-?\\d+$")) throw new ArgumentException("This setting needs a whole number.");
            }
            else if (Regex.IsMatch(saved, "^-?\\d+\\.\\d+$"))
            {
                decimal d;
                if (!decimal.TryParse(typed, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out d))
                    throw new ArgumentException("This setting needs a number, with a dot for decimals (for example 0.5).");
                return d.ToString("F" + (saved.Length - saved.IndexOf('.') - 1), CultureInfo.InvariantCulture);
            }
            return typed;
        }
    }
}
