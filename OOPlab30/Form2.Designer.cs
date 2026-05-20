namespace OOPlab30
{
    partial class Form2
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
            label1 = new Label();
            tbSettingsHost = new TextBox();
            label2 = new Label();
            tbSettingsUser = new TextBox();
            chkPassive = new CheckBox();
            label3 = new Label();
            tbSettingsTimeout = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 20);
            label1.Name = "label1";
            label1.Size = new Size(123, 15);
            label1.TabIndex = 0;
            label1.Text = "Хост за замовч.:";
            // 
            // tbSettingsHost
            // 
            tbSettingsHost.Location = new Point(150, 17);
            tbSettingsHost.Name = "tbSettingsHost";
            tbSettingsHost.Size = new Size(200, 23);
            tbSettingsHost.TabIndex = 1;
            tbSettingsHost.Text = "ftp://";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 50);
            label2.Name = "label2";
            label2.Size = new Size(128, 15);
            label2.TabIndex = 2;
            label2.Text = "Користувач за замовч.:";
            // 
            // tbSettingsUser
            // 
            tbSettingsUser.Location = new Point(150, 47);
            tbSettingsUser.Name = "tbSettingsUser";
            tbSettingsUser.Size = new Size(200, 23);
            tbSettingsUser.TabIndex = 3;
            // 
            // chkPassive
            // 
            chkPassive.AutoSize = true;
            chkPassive.Checked = true;
            chkPassive.CheckState = CheckState.Checked;
            chkPassive.Location = new Point(15, 80);
            chkPassive.Name = "chkPassive";
            chkPassive.Size = new Size(117, 19);
            chkPassive.TabIndex = 4;
            chkPassive.Text = "Пасивний режим";
            chkPassive.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 110);
            label3.Name = "label3";
            label3.Size = new Size(89, 15);
            label3.TabIndex = 5;
            label3.Text = "Таймаут (мс):";
            // 
            // tbSettingsTimeout
            // 
            tbSettingsTimeout.Location = new Point(150, 107);
            tbSettingsTimeout.Name = "tbSettingsTimeout";
            tbSettingsTimeout.Size = new Size(100, 23);
            tbSettingsTimeout.TabIndex = 6;
            tbSettingsTimeout.Text = "10000";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(150, 150);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 23);
            btnSave.TabIndex = 7;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(250, 150);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 23);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(370, 190);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(tbSettingsTimeout);
            Controls.Add(label3);
            Controls.Add(chkPassive);
            Controls.Add(tbSettingsUser);
            Controls.Add(label2);
            Controls.Add(tbSettingsHost);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Налаштування";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbSettingsHost;
        private Label label2;
        private TextBox tbSettingsUser;
        private CheckBox chkPassive;
        private Label label3;
        private TextBox tbSettingsTimeout;
        private Button btnSave;
        private Button btnCancel;
    }
}