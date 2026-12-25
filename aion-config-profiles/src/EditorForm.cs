using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;


namespace AionCfgManager
{
    /// <summary>Edits one settings file inside a profile. The game's own files are never touched here.</summary>
    public class EditorForm : Form
    {
        static readonly Color ChangedBack = Color.FromArgb(74, 60, 28);

        CfgFile cfg;
        readonly string path, title;
        bool filling;

        readonly ListBox groups = new ListBox();
        readonly DataGridView grid = new DataGridView();
        readonly TextBox search = new TextBox();
        readonly Label status = new Label();
        readonly Button save, undo;

        public EditorForm(string path, string title)
        {
            this.path = path;
            this.title = title;
            Font = Theme.Body;
            BackColor = Theme.Back;
            ForeColor = Theme.Text;
            AutoScaleMode = AutoScaleMode.None; // every size below goes through Theme.Px instead
            Theme.SizeWindow(this, 960, 600, 820, 460);
            ShowInTaskbar = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            FlowLayoutPanel bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = Theme.Pad(12, 12, 12, 0) };
            save = Make(bar, "Save", delegate { SaveFile(); });
            undo = Make(bar, "Undo all changes", delegate { if (ConfirmDiscard()) LoadFile(); });
            Make(bar, "Add setting...", delegate { AddSetting(); });
            Make(bar, "Remove setting", delegate { RemoveSetting(); });
            Make(bar, "Export text...", delegate { ExportText(); });
            Make(bar, "Import text...", delegate { ImportText(); });

            FlowLayoutPanel row = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = Theme.Pad(12, 6, 12, 10) };
            row.Controls.Add(new Label { Text = "Search", AutoSize = true, ForeColor = Theme.Dim, Margin = Theme.Pad(3, 6, 6, 3) });
            search.Width = Theme.Px(260);
            Theme.Input(search);
            search.TextChanged += delegate { Fill(); };
            row.Controls.Add(search);
            groups.Dock = DockStyle.Left;
            groups.Width = Theme.Px(170);
            Theme.List(groups, 30);
            groups.IntegralHeight = false;
            groups.Items.AddRange(Info.Groups);
            groups.SelectedIndex = 0;
            groups.SelectedIndexChanged += delegate { Fill(); };

            grid.Dock = DockStyle.Fill;
            grid.AllowUserToAddRows = grid.AllowUserToDeleteRows = grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            Theme.Grid(grid);
            grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            grid.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Column("Setting", 30, true);
            Column("Value", 11, false);
            Column("Saved value", 11, true);
            Column("What it is", 48, true);
            Column("Source", 11, true);
            grid.Columns[4].ToolTipText = Info.SourceHelp;
            grid.CellClick += delegate(object s, DataGridViewCellEventArgs e)
            { if (e.RowIndex >= 0 && e.ColumnIndex == 1) grid.BeginEdit(true); };
            grid.CellValidating += ValidateCell;
            grid.CellEndEdit += delegate(object s, DataGridViewCellEventArgs e) { ApplyCell(e.RowIndex); };

            status.Dock = DockStyle.Bottom;
            status.Height = Theme.Px(34);
            status.TextAlign = ContentAlignment.MiddleLeft;
            status.Padding = Theme.Pad(12, 0, 0, 0);

            Controls.Add(grid);
            Controls.Add(groups);
            Controls.Add(row);
            Controls.Add(bar);
            Controls.Add(status);

            Theme.DarkFrame(this);
            KeyPreview = true;
            KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (!e.Control) return;
                if (e.KeyCode == Keys.S) { e.SuppressKeyPress = true; if (cfg != null) SaveFile(); }
                else if (e.KeyCode == Keys.F) { e.SuppressKeyPress = true; search.Focus(); }
            };
            FormClosing += delegate(object s, FormClosingEventArgs e) { if (!ConfirmDiscard()) e.Cancel = true; };
            cfg = CfgFile.FromBytes(File.ReadAllBytes(path));
            Fill();
        }

        static Button Make(Control parent, string text, EventHandler click)
        {
            FlatButton b = new FlatButton { Text = text };
            b.Click += click;
            parent.Controls.Add(b);
            return b;
        }

        void Column(string title, int weight, bool ro)
        {
            DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn { HeaderText = title, FillWeight = weight, ReadOnly = ro };
            if (ro && title != "Setting") c.DefaultCellStyle.ForeColor = Theme.Dim;
            grid.Columns.Add(c);
        }

        void LoadFile()
        {
            try { cfg = CfgFile.FromBytes(File.ReadAllBytes(path)); }
            catch (Exception ex) { Error("Could not open the file", ex); }
            Fill();
        }

        void SaveFile()
        {
            if (!EndEdit() || !cfg.Dirty) return;
            try { File.WriteAllBytes(path, cfg.ToBytes()); }
            catch (Exception ex) { Error("Could not save", ex); return; }
            LoadFile();
            status.Text = "Saved in the profile. Press Apply and lock in the main window to use it in the game.";
        }

        void ExportText()
        {
            if (!EndEdit()) return;
            using (SaveFileDialog d = new SaveFileDialog { Title = "Export decoded text", FileName = Path.GetFileNameWithoutExtension(path) + "_decoded.txt", Filter = "Text file (*.txt)|*.txt" })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    if (string.Equals(Path.GetFullPath(d.FileName), path, StringComparison.OrdinalIgnoreCase))
                        throw new IOException("Choose another name. This would replace the profile file itself.");
                    File.WriteAllText(d.FileName, cfg.ToPlainText(), CfgFile.Latin1);
                    status.Text = "Exported to " + d.FileName;
                }
                catch (Exception ex) { Error("Could not export", ex); }
            }
        }

        void ImportText()
        {
            if (!EndEdit()) return;
            using (OpenFileDialog d = new OpenFileDialog { Title = "Import decoded text", Filter = "Text file (*.txt)|*.txt|All files|*.*" })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    CfgFile t = CfgFile.FromPlainText(File.ReadAllText(d.FileName, CfgFile.Latin1));
                    // Validate everything before touching the open file, so a bad line changes nothing.
                    List<string[]> todo = new List<string[]>();
                    foreach (CfgFile.Entry n in t.Entries)
                    {
                        if (n.Name == null) continue;
                        CfgFile.Entry e = cfg.Find(n.Name);
                        try { todo.Add(new[] { n.Name, CfgFile.Normalise(e == null ? null : e.SavedValue, n.Value) }); }
                        catch (ArgumentException ex) { throw new InvalidDataException(n.Name + ": " + ex.Message); }
                    }
                    foreach (string[] s in todo)
                    {
                        CfgFile.Entry e = cfg.Find(s[0]);
                        if (e == null) cfg.Add(s[0], s[1]); else e.Value = s[1];
                    }
                    search.Text = ""; groups.SelectedItem = "Changed";
                    Fill();
                    status.Text = "Imported. Review the changed settings, then press Save.";
                }
                catch (Exception ex) { Fill(); Error("Could not import", ex); }
            }
        }

        // ---- editing ----

        void AddSetting()
        {
            if (!EndEdit()) return;
            using (Form f = new Form { Text = "Add setting", FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, Font = Font, BackColor = Theme.Back, ForeColor = Theme.Text, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = Theme.Pad(10) })
            {
                TableLayoutPanel t = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Dock = DockStyle.Fill };
                TextBox name = new TextBox { Width = Theme.Px(280) }, value = new TextBox { Width = Theme.Px(280) };
                Theme.Input(name);
                Theme.Input(value);
                FlatButton ok = new FlatButton { Text = "Add", Primary = true, Anchor = AnchorStyles.Right };
                Theme.DarkFrame(f);
                t.Controls.Add(new Label { Text = "Name", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
                t.Controls.Add(name, 1, 0);
                t.Controls.Add(new Label { Text = "Value", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
                t.Controls.Add(value, 1, 1);
                t.Controls.Add(ok, 1, 2);
                f.Controls.Add(t);
                f.AcceptButton = ok;
                ok.Click += delegate
                {
                    try { cfg.Add(name.Text, value.Text); f.DialogResult = DialogResult.OK; }
                    catch (ArgumentException ex) { MessageBox.Show(f, ex.Message, Text); }
                };
                if (f.ShowDialog(this) == DialogResult.OK) { search.Text = ""; groups.SelectedItem = "Changed"; Fill(); }
            }
        }

        void RemoveSetting()
        {
            if (!EndEdit() || grid.CurrentRow == null) return;
            CfgFile.Entry e = (CfgFile.Entry)grid.CurrentRow.Tag;
            if (!Ask("Remove " + e.Name + " from the file?")) return;
            cfg.Remove(e);
            Fill();
        }

        void ValidateCell(object s, DataGridViewCellValidatingEventArgs e)
        {
            if (filling || e.ColumnIndex != 1 || !grid.IsCurrentCellInEditMode) return;
            CfgFile.Entry en = (CfgFile.Entry)grid.Rows[e.RowIndex].Tag;
            try { CfgFile.Normalise(en.SavedValue, Convert.ToString(e.FormattedValue)); }
            catch (ArgumentException ex)
            {
                e.Cancel = true;
                status.Text = en.Name + ": " + ex.Message + " Press Esc to cancel.";
                status.ForeColor = Theme.Bad;
            }
        }

        void ApplyCell(int row)
        {
            if (filling) return;
            DataGridViewRow r = grid.Rows[row];
            CfgFile.Entry e = (CfgFile.Entry)r.Tag;
            e.Value = CfgFile.Normalise(e.SavedValue, Convert.ToString(r.Cells[1].Value));
            r.Cells[1].Value = e.Value;
            Highlight(r);
            UpdateState();
        }

        bool EndEdit() { return cfg != null && (!grid.IsCurrentCellInEditMode || grid.EndEdit()); }

        // ---- display ----

        void Fill()
        {
            filling = true;
            try
            {
                if (grid.IsCurrentCellInEditMode) grid.CancelEdit();
                grid.Rows.Clear();
                if (cfg != null)
                {
                    string g = (string)groups.SelectedItem, q = search.Text.Trim();
                    foreach (CfgFile.Entry e in cfg.Entries)
                    {
                        if (e.Name == null) continue;
                        if (g == "Changed" ? !e.Changed : g != "All settings" && Info.GroupOf(e.Name) != g) continue;
                        string from, d = Info.Describe(e.Name, out from);
                        if (q != "" && (e.Name + " " + d).IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0) continue;
                        DataGridViewRow r = grid.Rows[grid.Rows.Add(e.Name, e.Value, e.SavedValue ?? "(new)", d, from)];
                        r.Tag = e;
                        r.Cells[3].ToolTipText = d; // the column may be too narrow for all of it
                        Highlight(r);
                    }
                }
            }
            finally { filling = false; }
            UpdateState();
        }

        static void Highlight(DataGridViewRow r)
        {
            r.DefaultCellStyle.BackColor = ((CfgFile.Entry)r.Tag).Changed ? ChangedBack : Color.Empty;
        }

        void UpdateState()
        {
            bool has = cfg != null, dirty = has && cfg.Dirty;
            save.Enabled = undo.Enabled = dirty;
            Text = (dirty ? "* " : "") + title;
            status.ForeColor = Theme.Dim;
            int changed = has ? cfg.Entries.FindAll(delegate(CfgFile.Entry e) { return e.Changed; }).Count : 0;
            status.Text = !has ? "" : dirty ? changed + " edited. Not saved yet." : grid.Rows.Count + (grid.Rows.Count == 1 ? " setting shown." : " settings shown.") + " Click a value to change it.";
        }

        bool ConfirmDiscard()
        {
            if (cfg != null && grid.IsCurrentCellInEditMode && !grid.EndEdit()) grid.CancelEdit();
            return cfg == null || !cfg.Dirty || Ask("You have changes that are not saved. Discard them?");
        }

        bool Ask(string q) { return MessageBox.Show(this, q, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes; }

        void Error(string what, Exception ex)
        {
            MessageBox.Show(this, what + ".\n\n" + ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
