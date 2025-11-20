namespace laba_3
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            miOpen = new ToolStripMenuItem();
            miSave = new ToolStripMenuItem();
            miAdd = new ToolStripMenuItem();
            cmiEdit = new ContextMenuStrip(components);
            dataGridView1 = new DataGridView();
            button1 = new Button();
            bsOrganizations = new BindingSource(components);
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colFoundationDate = new DataGridViewTextBoxColumn();
            colAnnualRevenue = new DataGridViewTextBoxColumn();
            colIsActive = new DataGridViewCheckBoxColumn();
            cmiEditItem = new ToolStripMenuItem();
            cmiDeleteItem = new ToolStripMenuItem();
            btnAdd = new Button();
            btnDelete = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            menuStrip1.SuspendLayout();
            cmiEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bsOrganizations).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { miOpen, miSave, miAdd });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(58, 24);
            файлToolStripMenuItem.Text = "файл";
            // 
            // miOpen
            // 
            miOpen.Name = "miOpen";
            miOpen.ShortcutKeys = Keys.Control | Keys.O;
            miOpen.Size = new Size(224, 26);
            miOpen.Text = "открыть";
            // 
            // miSave
            // 
            miSave.Name = "miSave";
            miSave.ShortcutKeys = Keys.Control | Keys.S;
            miSave.Size = new Size(224, 26);
            miSave.Text = "сохранить";
            // 
            // miAdd
            // 
            miAdd.Name = "miAdd";
            miAdd.ShortcutKeys = Keys.Control | Keys.N;
            miAdd.Size = new Size(224, 26);
            miAdd.Text = "добавить";
            // 
            // cmiEdit
            // 
            cmiEdit.ImageScalingSize = new Size(20, 20);
            cmiEdit.Items.AddRange(new ToolStripItem[] { cmiEditItem, cmiDeleteItem });
            cmiEdit.Name = "cmiEdit";
            cmiEdit.Size = new Size(181, 52);
            cmiEdit.Opening += contextMenuStrip1_Opening;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colFoundationDate, colAnnualRevenue, colIsActive });
            dataGridView1.ContextMenuStrip = cmiEdit;
            dataGridView1.DataSource = bsOrganizations;
            dataGridView1.Location = new Point(0, 28);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(800, 188);
            dataGridView1.TabIndex = 2;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            // 
            // button1
            // 
            button1.Enabled = false;
            button1.Location = new Point(26, 403);
            button1.Name = "button1";
            button1.Size = new Size(146, 29);
            button1.TabIndex = 3;
            button1.Text = "Редактировать";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.HeaderText = "Id";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.Width = 125;
            // 
            // colName
            // 
            colName.DataPropertyName = "Name";
            colName.HeaderText = "Название";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.Width = 125;
            // 
            // colFoundationDate
            // 
            colFoundationDate.DataPropertyName = "FoundationDate";
            colFoundationDate.HeaderText = "Дата основания";
            colFoundationDate.MinimumWidth = 6;
            colFoundationDate.Name = "colFoundationDate";
            colFoundationDate.Width = 125;
            // 
            // colAnnualRevenue
            // 
            colAnnualRevenue.DataPropertyName = "AnnualRevenue";
            colAnnualRevenue.HeaderText = "Годовой доход";
            colAnnualRevenue.MinimumWidth = 6;
            colAnnualRevenue.Name = "colAnnualRevenue";
            colAnnualRevenue.Width = 125;
            // 
            // colIsActive
            // 
            colIsActive.DataPropertyName = "IsActive";
            colIsActive.HeaderText = "Активна";
            colIsActive.MinimumWidth = 6;
            colIsActive.Name = "colIsActive";
            colIsActive.Width = 125;
            // 
            // cmiEditItem
            // 
            cmiEditItem.Name = "cmiEditItem";
            cmiEditItem.Size = new Size(210, 24);
            cmiEditItem.Text = "Редактировать";
            cmiEditItem.Click += cmiEditItem_Click;
            // 
            // cmiDeleteItem
            // 
            cmiDeleteItem.Name = "cmiDeleteItem";
            cmiDeleteItem.Size = new Size(210, 24);
            cmiDeleteItem.Text = "Удалить";
            cmiDeleteItem.Click += cmiDeleteItem_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(193, 403);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += button2_Click;
            // 
            // btnDelete
            // 
            btnDelete.Enabled = false;
            btnDelete.Location = new Point(310, 403);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.InsetDouble;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(menuStrip1);
            Controls.Add(tableLayoutPanel1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "Form1";
            Load += MainForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            cmiEdit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)bsOrganizations).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem miOpen;
        private ToolStripMenuItem miSave;
        private ToolStripMenuItem miAdd;
        private ContextMenuStrip cmiEdit;
        private DataGridView dataGridView1;
        private Button button1;
        private BindingSource bsOrganizations;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colFoundationDate;
        private DataGridViewTextBoxColumn colAnnualRevenue;
        private DataGridViewCheckBoxColumn colIsActive;
        private ToolStripMenuItem cmiEditItem;
        private ToolStripMenuItem cmiDeleteItem;
        private Button btnAdd;
        private Button btnDelete;
        private TableLayoutPanel tableLayoutPanel1;
    }
}
