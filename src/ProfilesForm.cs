using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AionCfgManager
{
    public class ProfilesForm : Form
    {
        const string AppName = "Aion Config Profiles";

        readonly Store store;
        readonly ListBox list = new ListBox();
        readonly Label name = new Label(), note = new Label(), folder = new Label(), status = new Label();
        readonly Tile resolution = new Tile("Resolution", false), terrain = new Tile("Terrain distance", false), particles = new Tile("Particle limit", false), count = new Tile("Settings", false);
        readonly Tile inUse = new Tile("In use", true);
        readonly Tile[] state = { new Tile(Store.SystemName, true), new Tile(Store.GraphicsName, true) };
        readonly Button apply, lockBtn, unlockBtn;
        readonly List<Button> needProfile = new List<Button>();
        string activeProfile;

        public ProfilesForm(Store store)
        {
            this.store = store;
            Text = AppName;
            Font = Theme.Body;
            BackColor = Theme.Back;
            ForeColor = Theme.Text;
            AutoScaleMode = AutoScaleMode.None; // every size below goes through Theme.Px instead
            Theme.SizeWindow(this, 980, 640, 900, 560);
            StartPosition = FormStartPosition.CenterScreen;
            Theme.DarkFrame(this);

            // Sidebar
            Panel side = new Panel { Dock = DockStyle.Left, Width = Theme.Px(250), BackColor = Theme.Side };
            Theme.List(list, 52);
            list.Dock = DockStyle.Fill;
            list.IntegralHeight = false;
            list.Font = Theme.Strong;
            list.DrawItem += DrawInUse;
            list.SelectedIndexChanged += delegate { ShowProfile(); };
            list.DoubleClick += delegate { if (apply.Enabled) Apply(); };
            FlowLayoutPanel make = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = Theme.Pad(14, 10, 6, 8), BackColor = Theme.Side };
            Make(make, "New from game", delegate { NewFromGame(); });
            Make(make, "Import...", delegate { Import(); });
            side.Controls.Add(list);
            side.Controls.Add(new Label { Text = "PROFILES", Dock = DockStyle.Top, Height = Theme.Px(46), Font = Theme.Small, ForeColor = Theme.Dim, TextAlign = ContentAlignment.MiddleLeft, Padding = Theme.Pad(12, 6, 0, 0) });
            side.Controls.Add(make);

            // Selected profile
            TableLayoutPanel main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, AutoScroll = true, Padding = Theme.Pad(28, 20, 18, 0) };
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            name.AutoSize = true;
            name.UseMnemonic = false;
            name.Font = Theme.Title;
            name.Margin = new Padding(0);
            note.AutoSize = false;
            note.UseMnemonic = false;
            note.Dock = DockStyle.Fill;
            note.Height = Math.Max(Theme.Px(26), Theme.Body.Height + Theme.Px(4));
            note.ForeColor = Theme.Dim;
            note.Margin = Theme.Pad(3, 2, 0, 12);
            Row(main, name, 0);
            Row(main, note, 0);
            Row(main, Tiles(resolution, terrain, particles, count), Tile.HeightFor(false));

            FlowLayoutPanel act = Flow(18);
            FlatButton big = new FlatButton { Text = "Apply and lock", Primary = true, Font = Theme.Strong };
            big.Click += delegate { Apply(); };
            act.Controls.Add(big);
            apply = big;
            Row(main, act, 0);

            FlowLayoutPanel edit = Flow(2);
            needProfile.Add(Make(edit, "Edit system.cfg", delegate { Edit(0); }));
            needProfile.Add(Make(edit, "Edit graphics options", delegate { Edit(1); }));
            needProfile.Add(Make(edit, "Duplicate", delegate { Duplicate(); }));
            needProfile.Add(Make(edit, "Rename", delegate { RenameProfile(); }));
            needProfile.Add(Make(edit, "Delete", delegate { DeleteProfile(); }));
            Row(main, edit, 0);

            // Game files
            Row(main, new Panel { BackColor = Theme.Line, Height = 1, Dock = DockStyle.Fill, Margin = Theme.Pad(0, 14, 10, 14) }, 0);
            Row(main, new Label { Text = "Game files", AutoSize = true, Font = Theme.Strong, Margin = new Padding(0) }, 0);
            folder.AutoSize = true;
            folder.UseMnemonic = false;
            folder.ForeColor = Theme.Dim;
            folder.Margin = Theme.Pad(1, 2, 0, 10);
            Row(main, folder, 0);
            Row(main, Tiles(inUse, state[0], state[1]), Tile.HeightFor(true));
            FlowLayoutPanel gb = Flow(12);
            unlockBtn = Make(gb, "Unlock", delegate { Do("Could not unlock the game files", delegate { store.UnlockGame(); }, "Unlocked. The game can now change its settings files."); });
            lockBtn = Make(gb, "Lock", delegate { Do("Could not lock the game files", delegate { store.LockGame(); }, "system.cfg is locked. SystemOptionGraphics.cfg stays open for the game."); });
            needProfile.Add(Make(gb, "Save game settings to this profile", delegate { UpdateProfile(); }));
            Make(gb, "Change folder", delegate { ChooseFolder(); });
            Make(gb, "Backups", delegate { OpenBackups(); });
            Row(main, gb, 0);
            Row(main, new Panel { Height = 1, Margin = new Padding(0) }, 0); // takes up the spare height

            status.Dock = DockStyle.Bottom;
            status.Height = Theme.Px(38);
            status.UseMnemonic = false;
            status.ForeColor = Theme.Dim;
            status.TextAlign = ContentAlignment.MiddleLeft;
            status.Padding = Theme.Pad(28, 0, 10, 0);

            Controls.Add(main);
            Controls.Add(status);
            Controls.Add(side);
            Activated += delegate { ShowGame(); };
            Reload(store.ActiveProfile());
            ShowGame();
        }

        /// <summary>A height of 0 lets the row fit its content.</summary>
        static void Row(TableLayoutPanel t, Control c, int height)
        {
            t.RowStyles.Add(height == 0 ? new RowStyle(SizeType.AutoSize) : new RowStyle(SizeType.Absolute, height));
            t.Controls.Add(c, 0, t.RowStyles.Count - 1);
        }

        static FlowLayoutPanel Flow(int top)
        {
            return new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, Margin = Theme.Pad(0, top, 0, 0) };
        }

        static TableLayoutPanel Tiles(params Tile[] tiles)
        {
            TableLayoutPanel t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = tiles.Length, RowCount = 1, Margin = new Padding(0) };
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            for (int i = 0; i < tiles.Length; i++)
            {
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / tiles.Length));
                t.Controls.Add(tiles[i], i, 0);
            }
            return t;
        }

        /// <summary>Marks the selected row and the profile that the game is using.</summary>
        void DrawInUse(object s, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            if ((e.State & DrawItemState.Selected) != 0)
                using (SolidBrush b = new SolidBrush(Theme.Accent)) e.Graphics.FillRectangle(b, e.Bounds.X, e.Bounds.Y, Theme.Px(3), e.Bounds.Height);
            if (!Equals(list.Items[e.Index], activeProfile)) return;
            Size t = TextRenderer.MeasureText("In use", Theme.Small);
            Rectangle r = new Rectangle(e.Bounds.Right - t.Width - Theme.Px(22), e.Bounds.Y + (e.Bounds.Height - t.Height - Theme.Px(4)) / 2, t.Width + Theme.Px(8), t.Height + Theme.Px(4));
            Theme.Fill(e.Graphics, r, r.Height / 2, Color.FromArgb(28, 66, 46));
            TextRenderer.DrawText(e.Graphics, "In use", Theme.Small, r, Theme.Good, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        static Button Make(Control parent, string text, EventHandler click)
        {
            FlatButton b = new FlatButton { Text = text };
            b.Click += click;
            parent.Controls.Add(b);
            return b;
        }

        string Selected { get { return (string)list.SelectedItem; } }

        // ---- display ----

        void Reload(string select)
        {
            list.Items.Clear();
            foreach (string p in store.Profiles()) list.Items.Add(p);
            if (select != null) list.SelectedItem = select;
            if (list.SelectedIndex < 0 && list.Items.Count > 0) list.SelectedIndex = 0;
            ShowProfile();
        }

        void ShowProfile()
        {
            string p = Selected;
            foreach (Button b in needProfile) b.Enabled = p != null;
            name.Text = p ?? "No profile selected";
            note.Text = p == null ? "Make one from the game's current files, or import a pair of files." : store.NoteOf(p);
            string res = "-", ter = "-", par = "-", num = "-";
            if (p != null)
                try
                {
                    CfgFile s = CfgFile.FromBytes(File.ReadAllBytes(store.FileOf(p, 0)));
                    res = V(s, "r_Width") + " x " + V(s, "r_Height");
                    ter = V(s, "e_maxdistance_terrain");
                    par = V(s, "e_particles_max_count");
                    num = s.Entries.FindAll(delegate(CfgFile.Entry e) { return e.Name != null; }).Count.ToString();
                }
                catch (Exception ex) { note.Text = "This profile cannot be read: " + ex.Message; }
            resolution.Show(res, Color.Empty);
            terrain.Show(ter, Color.Empty);
            particles.Show(par, Color.Empty);
            count.Show(num, Color.Empty);
            apply.Enabled = p != null && unlockBtn.Enabled;
        }

        static string V(CfgFile f, string setting)
        {
            CfgFile.Entry e = f.Find(setting);
            return e == null ? "Default" : e.Value;
        }

        void ShowGame()
        {
            folder.Text = Path.GetDirectoryName(store.GameFiles[0]);
            bool allThere = true, systemLocked = false;
            for (int i = 0; i < 2; i++)
            {
                LockState s;
                try { s = store.StateOf(i); }
                catch (Exception) { s = LockState.Blocked; }
                allThere &= s != LockState.Missing;
                if (i == 0) systemLocked = s == LockState.Locked;
                // Only system.cfg should be locked. The game needs to write SystemOptionGraphics.cfg.
                LockState wanted = i == 0 ? LockState.Locked : LockState.Unlocked;
                string locked = i == 0 ? "Locked" : "Locked, press Unlock", unlocked = i == 0 ? "Not locked" : "Open for the game";
                state[i].Show(s == LockState.Missing ? "Not found" : s == LockState.Locked ? locked : s == LockState.Unlocked ? unlocked : "Bad lock, press Unlock",
                    s == wanted ? Theme.Good : s == LockState.Locked || s == LockState.Unlocked ? Theme.Warn : Theme.Bad);
            }
            activeProfile = allThere ? store.ActiveProfile() : null;
            inUse.Show(!allThere ? "Press Change folder" : activeProfile ?? "Not a saved profile", Color.Empty);
            unlockBtn.Enabled = allThere;
            lockBtn.Enabled = allThere && !systemLocked;
            apply.Enabled = allThere && Selected != null;
            list.Invalidate();
        }

        // ---- actions ----

        void Do(string failure, Action action, string done)
        {
            try { action(); status.Text = done; }
            catch (Exception ex)
            {
                status.Text = "";
                MessageBox.Show(this, failure + ".\n\n" + ex.Message, AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            ShowGame();
        }

        bool Ask(string q) { return MessageBox.Show(this, q, AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes; }

        static bool GameRunning()
        {
            // The game's process image is "aion.bin", which Windows reports with its extension.
            foreach (string n in new[] { "aion.bin", "aion", "OriginAion" })
                if (Process.GetProcessesByName(n).Length > 0) return true;
            return false;
        }

        void Apply()
        {
            string p = Selected;
            if (GameRunning() && !Ask("Aion or its launcher is running. The profile will only take effect after you restart them.\n\nApply it anyway?")) return;
            Do("Could not apply " + p, delegate { store.Apply(p); }, p + " is applied and system.cfg is locked. The previous files were backed up.");
        }

        void NewFromGame()
        {
            string n = AskName("New profile from the game's current files", "");
            if (n == null) return;
            Do("Could not make the profile", delegate { store.Create(n, store.GameFiles[0], store.GameFiles[1]); Reload(n.Trim()); }, "Profile saved.");
        }

        void Import()
        {
            string s = PickFile("Step 1 of 2: choose the system.cfg to import", null);
            if (s == null) return;
            string beside = Path.Combine(Path.GetDirectoryName(s), Store.GraphicsName);
            string g = File.Exists(beside) && Ask("Use the SystemOptionGraphics.cfg from the same folder too?") ? beside
                : PickFile("Step 2 of 2: choose the SystemOptionGraphics.cfg to go with it", Selected == null ? null : Path.GetDirectoryName(store.FileOf(Selected, 1)));
            if (g == null) return;
            string n = AskName("Name for the imported profile", "");
            if (n == null) return;
            Do("Could not import", delegate { store.Create(n, s, g); Reload(n.Trim()); }, "Profile imported.");
        }

        string PickFile(string title, string dir)
        {
            using (OpenFileDialog d = new OpenFileDialog { Title = title, Filter = "Aion settings (*.cfg;*.bak)|*.cfg;*.bak|All files|*.*" })
            {
                if (dir != null) d.InitialDirectory = dir;
                return d.ShowDialog(this) == DialogResult.OK ? d.FileName : null;
            }
        }

        void Edit(int which)
        {
            string p = Selected;
            try
            {
                using (EditorForm f = new EditorForm(store.FileOf(p, which), p + " - " + Store.FileNames[which])) f.ShowDialog(this);
            }
            catch (Exception ex) { MessageBox.Show(this, "Could not open the file.\n\n" + ex.Message, AppName); }
            ShowProfile();
            ShowGame();
        }

        void Duplicate()
        {
            string p = Selected, n = AskName("Name for the copy of " + p, p + " copy");
            if (n != null) Do("Could not copy the profile", delegate { store.Create(n, store.FileOf(p, 0), store.FileOf(p, 1)); Reload(n.Trim()); }, "Profile copied.");
        }

        void RenameProfile()
        {
            string p = Selected, n = AskName("New name for " + p, p);
            if (n != null && n.Trim() != p) Do("Could not rename the profile", delegate { store.Rename(p, n); Reload(n.Trim()); }, "Profile renamed.");
        }

        void UpdateProfile()
        {
            string p = Selected;
            if (!Ask("Replace the settings in " + p + " with the game's current files?")) return;
            Do("Could not update the profile", delegate { store.UpdateFromGame(p); ShowProfile(); }, p + " now holds the game's current settings.");
        }

        void DeleteProfile()
        {
            string p = Selected;
            if (!Ask("Delete the profile " + p + "? The game's own files are not changed.")) return;
            Do("Could not delete the profile", delegate { store.Delete(p); Reload(null); }, "Profile deleted.");
        }

        void ChooseFolder()
        {
            using (FolderBrowserDialog d = new FolderBrowserDialog { Description = "Choose your Aion folder (the one that holds system.cfg)", ShowNewFolderButton = false })
            {
                if (Directory.Exists(folder.Text)) d.SelectedPath = folder.Text;
                if (d.ShowDialog(this) != DialogResult.OK) return;
                string s = Path.Combine(d.SelectedPath, Store.SystemName), g = Path.Combine(d.SelectedPath, Store.GraphicsName);
                if (!File.Exists(s)) { MessageBox.Show(this, "There is no system.cfg in that folder.", AppName); return; }
                if (!File.Exists(g))
                {
                    MessageBox.Show(this, "SystemOptionGraphics.cfg is not in that folder. Choose where it is next.", AppName);
                    g = PickFile("Choose the game's SystemOptionGraphics.cfg", d.SelectedPath);
                    if (g == null) return;
                }
                Do("Could not use that folder", delegate { store.SetGameFiles(s, g); }, "Game folder saved.");
            }
        }

        void OpenBackups()
        {
            Do("Could not open the backups folder", delegate { Directory.CreateDirectory(store.BackupsDir); Process.Start(store.BackupsDir); }, "To go back to a backup, import its two files as a profile and apply it.");
        }

        string AskName(string title, string initial)
        {
            using (Form f = new Form { Text = title, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, StartPosition = FormStartPosition.CenterParent, Font = Font, BackColor = Theme.Back, ForeColor = Theme.Text, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = Theme.Pad(14) })
            {
                TextBox t = new TextBox { Text = initial, Width = Theme.Px(380), Margin = Theme.Pad(0, 0, 0, 12) };
                Theme.Input(t);
                Theme.DarkFrame(f);
                FlatButton ok = new FlatButton { Text = "OK", Primary = true, DialogResult = DialogResult.OK };
                FlatButton cancel = new FlatButton { Text = "Cancel", DialogResult = DialogResult.Cancel, Anchor = AnchorStyles.Left };
                FlowLayoutPanel buttons = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0) };
                buttons.Controls.AddRange(new Control[] { ok, cancel });
                TableLayoutPanel all = new TableLayoutPanel { AutoSize = true, ColumnCount = 1, Dock = DockStyle.Fill };
                all.Controls.Add(t);
                all.Controls.Add(buttons);
                f.Controls.Add(all);
                f.AcceptButton = ok;
                f.CancelButton = cancel;
                return f.ShowDialog(this) == DialogResult.OK ? t.Text : null;
            }
        }
    }
}
