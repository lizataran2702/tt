namespace MyWindowList
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnContactView = new Button();
            mHeadMenuFile = new MenuStrip();
            exitToolStripMenuItem = new ToolStripMenuItem();
            FileExit = new ToolStripMenuItem();
            button1 = new Button();
            mHelp = new ToolStripMenuItem();
            contactsToolStripMenuItem = new ToolStripMenuItem();
            mHeadMenuFile.SuspendLayout();
            SuspendLayout();
            // 
            // btnContactView
            // 
            btnContactView.BackColor = SystemColors.ActiveCaptionText;
            btnContactView.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnContactView.ForeColor = SystemColors.ButtonHighlight;
            btnContactView.Location = new Point(114, 186);
            btnContactView.Name = "btnContactView";
            btnContactView.Size = new Size(145, 50);
            btnContactView.TabIndex = 0;
            btnContactView.Text = "Контакти";
            btnContactView.UseVisualStyleBackColor = false;
            btnContactView.Click += btnContactView_Click;
            // 
            // mHeadMenuFile
            // 
            mHeadMenuFile.Items.AddRange(new ToolStripItem[] { exitToolStripMenuItem, mHelp });
            mHeadMenuFile.Location = new Point(0, 0);
            mHeadMenuFile.Name = "mHeadMenuFile";
            mHeadMenuFile.Size = new Size(384, 24);
            mHeadMenuFile.TabIndex = 1;
            mHeadMenuFile.Text = "menuStrip1";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { FileExit });
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(37, 20);
            exitToolStripMenuItem.Text = "File";
            // 
            // FileExit
            // 
            FileExit.Name = "FileExit";
            FileExit.ShortcutKeys = Keys.Control | Keys.X;
            FileExit.Size = new Size(180, 22);
            FileExit.Text = "Exit";
            FileExit.Click += FileExit_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaptionText;
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(115, 121);
            button1.Name = "button1";
            button1.Size = new Size(144, 48);
            button1.TabIndex = 9;
            button1.Text = "Вихід";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // mHelp
            // 
            mHelp.DropDownItems.AddRange(new ToolStripItem[] { contactsToolStripMenuItem });
            mHelp.Name = "mHelp";
            mHelp.Size = new Size(44, 20);
            mHelp.Text = "Help";
            mHelp.Click += helpToolStripMenuItem_Click;
            // 
            // contactsToolStripMenuItem
            // 
            contactsToolStripMenuItem.Name = "contactsToolStripMenuItem";
            contactsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            contactsToolStripMenuItem.Size = new Size(180, 22);
            contactsToolStripMenuItem.Text = "Contacts";
            contactsToolStripMenuItem.Click += contactsToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(384, 332);
            Controls.Add(button1);
            Controls.Add(btnContactView);
            Controls.Add(mHeadMenuFile);
            MainMenuStrip = mHeadMenuFile;
            Name = "MainForm";
            Text = "Головне вікно";
            Load += MainForm_Load;
            mHeadMenuFile.ResumeLayout(false);
            mHeadMenuFile.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnContactView;
        private MenuStrip mHeadMenuFile;
        private ToolStripMenuItem exitToolStripMenuItem;
        private Button button1;
        private ToolStripMenuItem FileExit;
        private ToolStripMenuItem mHelp;
        private ToolStripMenuItem contactsToolStripMenuItem;
    }
}