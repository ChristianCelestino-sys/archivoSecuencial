namespace archivoSecuencial
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btnOpenFile;
        private System.Windows.Forms.Button btnAddRow;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDeleteRow;
        private System.Windows.Forms.DataGridView dgvFile;
        private System.Windows.Forms.DataGridView dgvEdit;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnOpenFile = new Button();
            btnAddRow = new Button();
            btnSave = new Button();
            btnDeleteRow = new Button();
            dgvFile = new DataGridView();
            dgvEdit = new DataGridView();
            openFileDialog1 = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)dgvFile).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEdit).BeginInit();
            SuspendLayout();
            // 
            // btnOpenFile
            // 
            btnOpenFile.Location = new Point(12, 12);
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.Size = new Size(120, 30);
            btnOpenFile.TabIndex = 0;
            btnOpenFile.Text = "Abrir archivo";
            btnOpenFile.UseVisualStyleBackColor = true;
            btnOpenFile.Click += btnOpenFile_Click;
            // 
            // btnAddRow
            // 
            btnAddRow.Location = new Point(138, 12);
            btnAddRow.Name = "btnAddRow";
            btnAddRow.Size = new Size(120, 30);
            btnAddRow.TabIndex = 1;
            btnAddRow.Text = "Agregar renglón";
            btnAddRow.UseVisualStyleBackColor = true;
            btnAddRow.Click += btnAddRow_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(264, 12);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 30);
            btnSave.TabIndex = 2;
            btnSave.Text = "Guardar cambios";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnDeleteRow
            // 
            btnDeleteRow.Location = new Point(390, 12);
            btnDeleteRow.Name = "btnDeleteRow";
            btnDeleteRow.Size = new Size(160, 30);
            btnDeleteRow.TabIndex = 3;
            btnDeleteRow.Text = "Borrar renglón seleccionado";
            btnDeleteRow.UseVisualStyleBackColor = true;
            btnDeleteRow.Click += btnDeleteRow_Click;
            // 
            // dgvFile
            // 
            dgvFile.AllowUserToAddRows = false;
            dgvFile.AllowUserToDeleteRows = false;
            dgvFile.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvFile.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFile.Location = new Point(12, 60);
            dgvFile.MultiSelect = false;
            dgvFile.Name = "dgvFile";
            dgvFile.ReadOnly = true;
            dgvFile.RowHeadersVisible = false;
            dgvFile.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFile.Size = new Size(538, 378);
            dgvFile.TabIndex = 4;
            dgvFile.SelectionChanged += dgvFile_SelectionChanged;
            // 
            // dgvEdit
            // 
            dgvEdit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dgvEdit.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEdit.Location = new Point(604, 60);
            dgvEdit.MultiSelect = false;
            dgvEdit.Name = "dgvEdit";
            dgvEdit.RowHeadersVisible = false;
            dgvEdit.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvEdit.Size = new Size(408, 378);
            dgvEdit.TabIndex = 5;
            // 
            // openFileDialog1
            // 
            openFileDialog1.Filter = "Text files|*.txt|All files|*.*";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1024, 450);
            Controls.Add(dgvEdit);
            Controls.Add(dgvFile);
            Controls.Add(btnDeleteRow);
            Controls.Add(btnSave);
            Controls.Add(btnAddRow);
            Controls.Add(btnOpenFile);
            Name = "Form1";
            Text = "Editor de archivos secuenciales";
            ((System.ComponentModel.ISupportInitialize)dgvFile).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEdit).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
