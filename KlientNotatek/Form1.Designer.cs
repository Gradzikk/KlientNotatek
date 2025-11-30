namespace KlientNotatek
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ListBox lstNotes;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblTitle;
        public System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblDate;
        public System.Windows.Forms.TextBox txtDate;
        private System.Windows.Forms.Label lblBody;
        public System.Windows.Forms.TextBox txtBody;
        private System.Windows.Forms.Label lblTags;
        public System.Windows.Forms.TextBox txtTags;
        private System.Windows.Forms.Button btnSave;
        public System.Windows.Forms.Label lblServer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnClear = new Button();
            lstNotes = new ListBox();
            btnNew = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblDate = new Label();
            txtDate = new TextBox();
            lblBody = new Label();
            txtBody = new TextBox();
            lblTags = new Label();
            txtTags = new TextBox();
            btnSave = new Button();
            lblServer = new Label();
            SuspendLayout();
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(12, 12);
            lblSearch.Margin = new Padding(4, 0, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(43, 15);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Szukaj:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(58, 12);
            txtSearch.Margin = new Padding(4, 3, 4, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(233, 23);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(303, 12);
            btnSearch.Margin = new Padding(4, 3, 4, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(82, 27);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Szukaj";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(397, 12);
            btnClear.Margin = new Padding(4, 3, 4, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(82, 27);
            btnClear.TabIndex = 3;
            btnClear.Text = "Wyczyść";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lstNotes
            // 
            lstNotes.FormattingEnabled = true;
            lstNotes.ItemHeight = 15;
            lstNotes.Location = new Point(12, 46);
            lstNotes.Margin = new Padding(4, 3, 4, 3);
            lstNotes.Name = "lstNotes";
            lstNotes.Size = new Size(291, 424);
            lstNotes.TabIndex = 4;
            lstNotes.SelectedIndexChanged += lstNotes_SelectedIndexChanged;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(315, 46);
            btnNew.Margin = new Padding(4, 3, 4, 3);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(82, 35);
            btnNew.TabIndex = 5;
            btnNew.Text = "Nowa";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(315, 92);
            btnEdit.Margin = new Padding(4, 3, 4, 3);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(82, 35);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "Edytuj";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(315, 138);
            btnDelete.Margin = new Padding(4, 3, 4, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(82, 35);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Usuń";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(420, 46);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(36, 15);
            lblTitle.TabIndex = 9;
            lblTitle.Text = "Tytuł:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(420, 63);
            txtTitle.Margin = new Padding(4, 3, 4, 3);
            txtTitle.Name = "txtTitle";
            txtTitle.ReadOnly = true;
            txtTitle.Size = new Size(466, 23);
            txtTitle.TabIndex = 10;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(420, 98);
            lblDate.Margin = new Padding(4, 0, 4, 0);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(34, 15);
            lblDate.TabIndex = 11;
            lblDate.Text = "Data:";
            // 
            // txtDate
            // 
            txtDate.Location = new Point(420, 115);
            txtDate.Margin = new Padding(4, 3, 4, 3);
            txtDate.Name = "txtDate";
            txtDate.ReadOnly = true;
            txtDate.Size = new Size(466, 23);
            txtDate.TabIndex = 12;
            // 
            // lblBody
            // 
            lblBody.AutoSize = true;
            lblBody.Location = new Point(420, 150);
            lblBody.Margin = new Padding(4, 0, 4, 0);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(64, 15);
            lblBody.TabIndex = 13;
            lblBody.Text = "Zawartość:";
            // 
            // txtBody
            // 
            txtBody.Location = new Point(420, 167);
            txtBody.Margin = new Padding(4, 3, 4, 3);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ReadOnly = true;
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.Size = new Size(466, 230);
            txtBody.TabIndex = 14;
            // 
            // lblTags
            // 
            lblTags.AutoSize = true;
            lblTags.Location = new Point(420, 410);
            lblTags.Margin = new Padding(4, 0, 4, 0);
            lblTags.Name = "lblTags";
            lblTags.Size = new Size(32, 15);
            lblTags.TabIndex = 15;
            lblTags.Text = "Tagi:";
            // 
            // txtTags
            // 
            txtTags.Location = new Point(420, 427);
            txtTags.Margin = new Padding(4, 3, 4, 3);
            txtTags.Name = "txtTags";
            txtTags.ReadOnly = true;
            txtTags.Size = new Size(466, 23);
            txtTags.TabIndex = 16;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(315, 185);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(82, 35);
            btnSave.TabIndex = 8;
            btnSave.Text = "Zapisz XML";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // lblServer
            // 
            lblServer.AutoSize = true;
            lblServer.Location = new Point(420, 462);
            lblServer.Margin = new Padding(4, 0, 4, 0);
            lblServer.Name = "lblServer";
            lblServer.Size = new Size(68, 15);
            lblServer.TabIndex = 17;
            lblServer.Text = "Status: Brak";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 519);
            Controls.Add(lblServer);
            Controls.Add(txtTags);
            Controls.Add(lblTags);
            Controls.Add(txtBody);
            Controls.Add(lblBody);
            Controls.Add(txtDate);
            Controls.Add(lblDate);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnNew);
            Controls.Add(lstNotes);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Notatki";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}