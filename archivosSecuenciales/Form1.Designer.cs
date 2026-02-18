namespace archivosSecuenciales
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI controls
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnMove;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnRename;
        private System.Windows.Forms.Button btnAddToGrid;
        private System.Windows.Forms.Button btnShowProperties;
        private System.Windows.Forms.DataGridView dgvFiles;
        private System.Windows.Forms.DataGridView dgvProperties;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;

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
            txtName = new TextBox();
            txtDescription = new TextBox();
            btnCreate = new Button();
            btnOpen = new Button();
            btnDelete = new Button();
            btnMove = new Button();
            btnCopy = new Button();
            btnRename = new Button();
            btnAddToGrid = new Button();
            btnShowProperties = new Button();
            dgvFiles = new DataGridView();
            dgvProperties = new DataGridView();
            openFileDialog1 = new OpenFileDialog();
            folderBrowserDialog1 = new FolderBrowserDialog();
            ((System.ComponentModel.ISupportInitialize)dgvFiles).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProperties).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(12, 12);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Nombre de archivo (sin ruta)";
            txtName.Size = new Size(200, 23);
            txtName.TabIndex = 0;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(12, 41);
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Descripción";
            txtDescription.Size = new Size(200, 23);
            txtDescription.TabIndex = 1;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(220, 12);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(120, 23);
            btnCreate.TabIndex = 2;
            btnCreate.Text = "Crear archivo";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnOpen
            // 
            btnOpen.Location = new Point(12, 80);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(120, 23);
            btnOpen.TabIndex = 4;
            btnOpen.Text = "Abrir archivo";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += btnOpen_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(138, 80);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 23);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Eliminar";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnMove
            // 
            btnMove.Location = new Point(264, 80);
            btnMove.Name = "btnMove";
            btnMove.Size = new Size(120, 23);
            btnMove.TabIndex = 6;
            btnMove.Text = "Mover a...";
            btnMove.UseVisualStyleBackColor = true;
            btnMove.Click += btnMove_Click;
            // 
            // btnCopy
            // 
            btnCopy.Location = new Point(390, 80);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(120, 23);
            btnCopy.TabIndex = 7;
            btnCopy.Text = "Copiar a...";
            btnCopy.UseVisualStyleBackColor = true;
            btnCopy.Click += btnCopy_Click;
            // 
            // btnRename
            // 
            btnRename.Location = new Point(516, 80);
            btnRename.Name = "btnRename";
            btnRename.Size = new Size(120, 23);
            btnRename.TabIndex = 8;
            btnRename.Text = "Renombrar";
            btnRename.UseVisualStyleBackColor = true;
            btnRename.Click += btnRename_Click;
            // 
            // btnAddToGrid
            // 
            btnAddToGrid.Location = new Point(220, 41);
            btnAddToGrid.Name = "btnAddToGrid";
            btnAddToGrid.Size = new Size(120, 23);
            btnAddToGrid.TabIndex = 3;
            btnAddToGrid.Text = "Agregar al Grid";
            btnAddToGrid.UseVisualStyleBackColor = true;
            btnAddToGrid.Click += btnAddToGrid_Click;
            // 
            // btnShowProperties
            // 
            btnShowProperties.Location = new Point(642, 80);
            btnShowProperties.Name = "btnShowProperties";
            btnShowProperties.Size = new Size(120, 23);
            btnShowProperties.TabIndex = 9;
            btnShowProperties.Text = "Propiedades";
            btnShowProperties.UseVisualStyleBackColor = true;
            btnShowProperties.Click += btnShowProperties_Click;
            // 
            // dgvFiles
            // 
            dgvFiles.AllowUserToAddRows = false;
            dgvFiles.AllowUserToDeleteRows = false;
            dgvFiles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFiles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFiles.Location = new Point(12, 120);
            dgvFiles.MultiSelect = false;
            dgvFiles.Name = "dgvFiles";
            dgvFiles.ReadOnly = true;
            dgvFiles.RowHeadersVisible = false;
            dgvFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFiles.Size = new Size(750, 160);
            dgvFiles.TabIndex = 10;
            dgvFiles.SelectionChanged += dgvFiles_SelectionChanged;
            // 
            // dgvProperties
            // 
            dgvProperties.AllowUserToAddRows = false;
            dgvProperties.AllowUserToDeleteRows = false;
            dgvProperties.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProperties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProperties.Location = new Point(12, 290);
            dgvProperties.MultiSelect = false;
            dgvProperties.Name = "dgvProperties";
            dgvProperties.ReadOnly = true;
            dgvProperties.RowHeadersVisible = false;
            dgvProperties.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProperties.Size = new Size(750, 150);
            dgvProperties.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(txtName);
            Controls.Add(txtDescription);
            Controls.Add(btnCreate);
            Controls.Add(btnAddToGrid);
            Controls.Add(btnOpen);
            Controls.Add(btnDelete);
            Controls.Add(btnMove);
            Controls.Add(btnCopy);
            Controls.Add(btnRename);
            Controls.Add(btnShowProperties);
            Controls.Add(dgvFiles);
            Controls.Add(dgvProperties);
            Name = "Form1";
            Text = "Manejo de archivos";
            ((System.ComponentModel.ISupportInitialize)dgvFiles).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProperties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
