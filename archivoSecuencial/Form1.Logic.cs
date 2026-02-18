using System;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace archivoSecuencial
{
    public partial class Form1
    {
        private BindingList<string[]> rows = new BindingList<string[]>();
        private string[] headers;
        private string currentFilePath;
        private bool eventsAttached = false;

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!eventsAttached)
            {
                AttachEvents();
                eventsAttached = true;
            }
        }

        private void AttachEvents()
        {
            // Do not reattach designer events here to avoid double-invocation.
            // Only configure runtime-only properties.
            dgvFile.AutoGenerateColumns = false;
            dgvEdit.AutoGenerateColumns = false;

            // Prefer CSV files in dialog
            openFileDialog1.Filter = "CSV files|*.csv|Text files|*.txt|All files|*.*";
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
            currentFilePath = openFileDialog1.FileName;
            LoadFile(currentFilePath);
        }

        private void LoadFile(string path)
        {
            rows.Clear();
            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.Default);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer el archivo: {ex.Message}");
                return;
            }

            if (lines.Length == 0)
            {
                headers = new string[0];
                dgvFile.DataSource = null;
                dgvEdit.Columns.Clear();
                return;
            }

            // Parse using CSV semantics (commas, quoted fields)
            var firstParts = ParseCsvLine(lines[0]);
            int maxCols = firstParts.Length;
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = ParseCsvLine(lines[i]);
                if (parts.Length > maxCols) maxCols = parts.Length;
            }

            // if first line looks like header (multiple columns) use it, otherwise create generic headers
            if (firstParts.Length > 1)
            {
                headers = new string[maxCols];
                for (int i = 0; i < maxCols; i++)
                {
                    headers[i] = i < firstParts.Length && !string.IsNullOrWhiteSpace(firstParts[i]) ? firstParts[i] : $"Col{i + 1}";
                }
                // data lines start at 1
                for (int i = 1; i < lines.Length; i++)
                {
                    var parts = ParseCsvLine(lines[i]);
                    if (parts.Length != headers.Length) Array.Resize(ref parts, headers.Length);
                    rows.Add(parts);
                }
            }
            else
            {
                // no header present -> create generic headers and treat all lines as data
                headers = Enumerable.Range(1, maxCols).Select(i => $"Col{i}").ToArray();
                for (int i = 0; i < lines.Length; i++)
                {
                    var parts = ParseCsvLine(lines[i]);
                    if (parts.Length != headers.Length) Array.Resize(ref parts, headers.Length);
                    rows.Add(parts);
                }
            }

            dgvFile.Columns.Clear();
            for (int i = 0; i < headers.Length; i++)
            {
                var col = new DataGridViewTextBoxColumn();
                col.HeaderText = headers[i];
                col.DataPropertyName = headers[i];
                col.Name = "col" + i;
                dgvFile.Columns.Add(col);
            }

            // Ensure edit grid has its columns before any SelectionChanged events fire
            SetupEditGrid();

            // Now bind the data source. After binding, select the first row and populate the edit grid.
            dgvFile.DataSource = ToDataTable(rows);

            if (dgvFile.Rows.Count > 0)
            {
                dgvFile.ClearSelection();
                dgvFile.Rows[0].Selected = true;
                PopulateEditGridFromSelected();
            }
            else
            {
                dgvEdit.Rows.Clear();
            }
        }

        private void SetupEditGrid()
        {
            // Create or refresh edit grid columns based on headers. Do not trigger selection changes here.
            dgvEdit.Columns.Clear();
            if (headers == null || headers.Length == 0) return;
            for (int i = 0; i < headers.Length; i++)
            {
                var col = new DataGridViewTextBoxColumn();
                col.HeaderText = headers[i];
                col.Name = "editCol" + i;
                dgvEdit.Columns.Add(col);
            }

            // Leave row population to the selection changed handler or explicit calls.
            dgvEdit.Rows.Clear();
        }

        private void EnsureEditColumns()
        {
            if (headers == null || headers.Length == 0) return;
            if (dgvEdit.Columns.Count == headers.Length) return;

            // Recreate columns to match headers
            dgvEdit.Columns.Clear();
            for (int i = 0; i < headers.Length; i++)
            {
                var col = new DataGridViewTextBoxColumn();
                col.HeaderText = headers[i];
                col.Name = "editCol" + i;
                dgvEdit.Columns.Add(col);
            }
        }

        private void PopulateEditGridFromSelected()
        {
            // Defensive: ensure edit grid has columns before adding rows
            EnsureEditColumns();

            dgvEdit.Rows.Clear();
            if (dgvFile.SelectedRows.Count == 0) return;
            var row = dgvFile.SelectedRows[0];
            var values = new string[headers.Length];
            for (int i = 0; i < headers.Length; i++)
            {
                values[i] = row.Cells[i].Value?.ToString() ?? string.Empty;
            }

            if (dgvEdit.Columns.Count == 0) return; // extra safety
            dgvEdit.Rows.Add(values);
        }

        private void dgvFile_SelectionChanged(object sender, EventArgs e)
        {
            PopulateEditGridFromSelected();
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (headers == null || headers.Length == 0)
            {
                MessageBox.Show("Abra primero un archivo con encabezado.");
                return;
            }

            var empty = Enumerable.Repeat(string.Empty, headers.Length).ToArray();
            rows.Add(empty);
            dgvFile.DataSource = ToDataTable(rows);
            if (dgvFile.Rows.Count > 0)
            {
                dgvFile.ClearSelection();
                dgvFile.Rows[dgvFile.Rows.Count - 1].Selected = true;
            }
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            if (dgvFile.SelectedRows.Count == 0) return;
            int index = dgvFile.SelectedRows[0].Index;
            if (index >= 0 && index < rows.Count)
            {
                rows.RemoveAt(index);
                dgvFile.DataSource = ToDataTable(rows);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                MessageBox.Show("No hay archivo abierto.");
                return;
            }

            // Ensure any in-progress edits in the grids are committed before reading values
            try
            {
                dgvEdit.EndEdit();
                dgvEdit.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
            catch { }
            try
            {
                dgvFile.EndEdit();
                dgvFile.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
            catch { }

            if (dgvFile.SelectedRows.Count > 0 && dgvEdit.Rows.Count > 0)
            {
                int sel = dgvFile.SelectedRows[0].Index;
                for (int i = 0; i < headers.Length; i++)
                {
                    var val = dgvEdit.Rows[0].Cells[i].Value?.ToString() ?? string.Empty;
                    rows[sel][i] = val;
                }
            }

            var sb = new StringBuilder();
            // write header with proper CSV escaping
            sb.AppendLine(string.Join(",", headers.Select(h => EscapeCsvField(h))));
            foreach (var r in rows)
            {
                sb.AppendLine(string.Join(",", r.Select(v => EscapeCsvField(v))));
            }

            try
            {
                File.WriteAllText(currentFilePath, sb.ToString(), Encoding.Default);
                // refresh view after save
                dgvFile.DataSource = ToDataTable(rows);
                MessageBox.Show("Archivo guardado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el archivo: {ex.Message}");
            }
        }

        private string[] ParseCsvLine(string line)
        {
            if (string.IsNullOrEmpty(line)) return new string[0];

            var fields = new System.Collections.Generic.List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        // If double quote escape ("") -> add quote and skip next
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            sb.Append('"');
                            i++; // skip next quote
                        }
                        else
                        {
                            inQuotes = false; // end quote
                        }
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == ',')
                    {
                        fields.Add(sb.ToString());
                        sb.Clear();
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }
            }
            fields.Add(sb.ToString());
            return fields.ToArray();
        }

        private string EscapeCsvField(string s)
        {
            if (s == null) s = string.Empty;
            // remove CR/LF to keep single-line records
            s = s.Replace("\r", "").Replace("\n", "");
            bool mustQuote = s.Contains(',') || s.Contains('"') || s.Contains('\n') || s.Contains('\r');
            if (s.Contains('"')) s = s.Replace("\"", "\"\""); // escape quotes
            return mustQuote ? $"\"{s}\"" : s;
        }

        private DataTable ToDataTable(BindingList<string[]> list)
        {
            var dt = new DataTable();
            if (headers == null) return dt;
            foreach (var h in headers) dt.Columns.Add(h);
            foreach (var r in list)
            {
                var row = dt.NewRow();
                for (int i = 0; i < headers.Length; i++) row[i] = i < r.Length ? r[i] : string.Empty;
                dt.Rows.Add(row);
            }
            return dt;
        }
    }
}
