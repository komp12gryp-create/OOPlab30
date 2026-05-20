namespace OOPlab30
{
    partial class Form1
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
            label1 = new Label();
            tbHost = new TextBox();
            label2 = new Label();
            tbUser = new TextBox();
            label3 = new Label();
            tbPass = new TextBox();
            btnConnect = new Button();
            groupBox1 = new GroupBox();
            btnSize = new Button();
            label4 = new Label();
            tbSizeFile = new TextBox();
            btnCreate = new Button();
            label5 = new Label();
            tbNewDir = new TextBox();
            btnRemoveDir = new Button();
            label6 = new Label();
            tbRemoveDir = new TextBox();
            btnDelete = new Button();
            label7 = new Label();
            tbDeleteFile = new TextBox();
            btnUpload = new Button();
            label8 = new Label();
            tbUpload = new TextBox();
            btnDownload = new Button();
            label9 = new Label();
            tbDownloadFile = new TextBox();
            btnAppend = new Button();
            label10 = new Label();
            tbAppendFile = new TextBox();
            btnGetDate = new Button();
            label11 = new Label();
            tbDateFile = new TextBox();
            btnRename = new Button();
            label12 = new Label();
            tbRenameFrom = new TextBox();
            label13 = new Label();
            tbRenameTo = new TextBox();
            btnUploadUnique = new Button();
            btnUploadGroup = new Button();
            btnUploadDir = new Button();
            label14 = new Label();
            treeView1 = new TreeView();
            radioFull = new RadioButton();
            radioShort = new RadioButton();
            label15 = new Label();
            tbPath = new TextBox();
            btnSettings = new Button();
            openFileDialog1 = new OpenFileDialog();
            folderBrowserDialog1 = new FolderBrowserDialog();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 0;
            label1.Text = "Хост:";
            // 
            // tbHost
            // 
            tbHost.Location = new Point(130, 15);
            tbHost.Name = "tbHost";
            tbHost.Size = new Size(200, 23);
            tbHost.TabIndex = 1;
            tbHost.Text = "ftp://";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 47);
            label2.Name = "label2";
            label2.Size = new Size(109, 15);
            label2.TabIndex = 2;
            label2.Text = "Ім'я користувача:";
            // 
            // tbUser
            // 
            tbUser.Location = new Point(130, 44);
            tbUser.Name = "tbUser";
            tbUser.Size = new Size(200, 23);
            tbUser.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 76);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 4;
            label3.Text = "Пароль:";
            // 
            // tbPass
            // 
            tbPass.Location = new Point(130, 73);
            tbPass.Name = "tbPass";
            tbPass.PasswordChar = '*';
            tbPass.Size = new Size(200, 23);
            tbPass.TabIndex = 5;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(340, 15);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(140, 81);
            btnConnect.TabIndex = 6;
            btnConnect.Text = "Підключитися та\r\nотримати список\r\nфайлів та каталогів";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnUploadDir);
            groupBox1.Controls.Add(btnUploadGroup);
            groupBox1.Controls.Add(btnUploadUnique);
            groupBox1.Controls.Add(btnRename);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(tbRenameFrom);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(tbRenameTo);
            groupBox1.Controls.Add(btnGetDate);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(tbDateFile);
            groupBox1.Controls.Add(btnAppend);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(tbAppendFile);
            groupBox1.Controls.Add(btnDownload);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(tbDownloadFile);
            groupBox1.Controls.Add(btnUpload);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(tbUpload);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(tbDeleteFile);
            groupBox1.Controls.Add(btnRemoveDir);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(tbRemoveDir);
            groupBox1.Controls.Add(btnCreate);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(tbNewDir);
            groupBox1.Controls.Add(btnSize);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(tbSizeFile);
            groupBox1.Location = new Point(12, 105);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(468, 400);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Операції з FTP";
            // 
            // btnSize
            // 
            btnSize.Location = new Point(10, 25);
            btnSize.Name = "btnSize";
            btnSize.Size = new Size(130, 23);
            btnSize.TabIndex = 0;
            btnSize.Text = "Розмір файлу";
            btnSize.UseVisualStyleBackColor = true;
            btnSize.Click += btnSize_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(145, 28);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 1;
            label4.Text = "Файл:";
            // 
            // tbSizeFile
            // 
            tbSizeFile.Location = new Point(188, 25);
            tbSizeFile.Name = "tbSizeFile";
            tbSizeFile.Size = new Size(265, 23);
            tbSizeFile.TabIndex = 2;
            tbSizeFile.Text = "/";
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(10, 55);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(130, 23);
            btnCreate.TabIndex = 3;
            btnCreate.Text = "Створити каталог";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(145, 58);
            label5.Name = "label5";
            label5.Size = new Size(54, 15);
            label5.TabIndex = 4;
            label5.Text = "Каталог:";
            // 
            // tbNewDir
            // 
            tbNewDir.Location = new Point(205, 55);
            tbNewDir.Name = "tbNewDir";
            tbNewDir.Size = new Size(248, 23);
            tbNewDir.TabIndex = 5;
            tbNewDir.Text = "/";
            // 
            // btnRemoveDir
            // 
            btnRemoveDir.Location = new Point(10, 85);
            btnRemoveDir.Name = "btnRemoveDir";
            btnRemoveDir.Size = new Size(130, 23);
            btnRemoveDir.TabIndex = 6;
            btnRemoveDir.Text = "Видалити каталог";
            btnRemoveDir.UseVisualStyleBackColor = true;
            btnRemoveDir.Click += btnRemoveDir_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(145, 88);
            label6.Name = "label6";
            label6.Size = new Size(54, 15);
            label6.TabIndex = 7;
            label6.Text = "Каталог:";
            // 
            // tbRemoveDir
            // 
            tbRemoveDir.Location = new Point(205, 85);
            tbRemoveDir.Name = "tbRemoveDir";
            tbRemoveDir.Size = new Size(248, 23);
            tbRemoveDir.TabIndex = 8;
            tbRemoveDir.Text = "/";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(10, 115);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(130, 23);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Видалити файл";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(145, 118);
            label7.Name = "label7";
            label7.Size = new Size(38, 15);
            label7.TabIndex = 10;
            label7.Text = "Файл:";
            // 
            // tbDeleteFile
            // 
            tbDeleteFile.Location = new Point(188, 115);
            tbDeleteFile.Name = "tbDeleteFile";
            tbDeleteFile.Size = new Size(265, 23);
            tbDeleteFile.TabIndex = 11;
            tbDeleteFile.Text = "/";
            // 
            // btnUpload
            // 
            btnUpload.Location = new Point(10, 145);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(130, 23);
            btnUpload.TabIndex = 12;
            btnUpload.Text = "Завантажити на FTP";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(145, 148);
            label8.Name = "label8";
            label8.Size = new Size(54, 15);
            label8.TabIndex = 13;
            label8.Text = "Каталог:";
            // 
            // tbUpload
            // 
            tbUpload.Location = new Point(205, 145);
            tbUpload.Name = "tbUpload";
            tbUpload.Size = new Size(248, 23);
            tbUpload.TabIndex = 14;
            tbUpload.Text = "/";
            // 
            // btnDownload
            // 
            btnDownload.Location = new Point(10, 175);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(130, 23);
            btnDownload.TabIndex = 15;
            btnDownload.Text = "Завантажити з FTP";
            btnDownload.UseVisualStyleBackColor = true;
            btnDownload.Click += btnDownload_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(145, 178);
            label9.Name = "label9";
            label9.Size = new Size(38, 15);
            label9.TabIndex = 16;
            label9.Text = "Файл:";
            // 
            // tbDownloadFile
            // 
            tbDownloadFile.Location = new Point(188, 175);
            tbDownloadFile.Name = "tbDownloadFile";
            tbDownloadFile.Size = new Size(265, 23);
            tbDownloadFile.TabIndex = 17;
            tbDownloadFile.Text = "/";
            // 
            // btnAppend
            // 
            btnAppend.Location = new Point(10, 205);
            btnAppend.Name = "btnAppend";
            btnAppend.Size = new Size(130, 23);
            btnAppend.TabIndex = 18;
            btnAppend.Text = "Дописати до файлу";
            btnAppend.UseVisualStyleBackColor = true;
            btnAppend.Click += btnAppend_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(145, 208);
            label10.Name = "label10";
            label10.Size = new Size(38, 15);
            label10.TabIndex = 19;
            label10.Text = "Файл:";
            // 
            // tbAppendFile
            // 
            tbAppendFile.Location = new Point(188, 205);
            tbAppendFile.Name = "tbAppendFile";
            tbAppendFile.Size = new Size(265, 23);
            tbAppendFile.TabIndex = 20;
            tbAppendFile.Text = "/";
            // 
            // btnGetDate
            // 
            btnGetDate.Location = new Point(10, 235);
            btnGetDate.Name = "btnGetDate";
            btnGetDate.Size = new Size(130, 23);
            btnGetDate.TabIndex = 21;
            btnGetDate.Text = "Дата модифікації";
            btnGetDate.UseVisualStyleBackColor = true;
            btnGetDate.Click += btnGetDate_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(145, 238);
            label11.Name = "label11";
            label11.Size = new Size(38, 15);
            label11.TabIndex = 22;
            label11.Text = "Файл:";
            // 
            // tbDateFile
            // 
            tbDateFile.Location = new Point(188, 235);
            tbDateFile.Name = "tbDateFile";
            tbDateFile.Size = new Size(265, 23);
            tbDateFile.TabIndex = 23;
            tbDateFile.Text = "/";
            // 
            // btnRename
            // 
            btnRename.Location = new Point(10, 265);
            btnRename.Name = "btnRename";
            btnRename.Size = new Size(130, 23);
            btnRename.TabIndex = 24;
            btnRename.Text = "Перейменувати";
            btnRename.UseVisualStyleBackColor = true;
            btnRename.Click += btnRename_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(145, 268);
            label12.Name = "label12";
            label12.Size = new Size(18, 15);
            label12.TabIndex = 25;
            label12.Text = "З:";
            // 
            // tbRenameFrom
            // 
            tbRenameFrom.Location = new Point(165, 265);
            tbRenameFrom.Name = "tbRenameFrom";
            tbRenameFrom.Size = new Size(120, 23);
            tbRenameFrom.TabIndex = 26;
            tbRenameFrom.Text = "/";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(290, 268);
            label13.Name = "label13";
            label13.Size = new Size(24, 15);
            label13.TabIndex = 27;
            label13.Text = "На:";
            // 
            // tbRenameTo
            // 
            tbRenameTo.Location = new Point(318, 265);
            tbRenameTo.Name = "tbRenameTo";
            tbRenameTo.Size = new Size(135, 23);
            tbRenameTo.TabIndex = 28;
            tbRenameTo.Text = "/";
            // 
            // btnUploadUnique
            // 
            btnUploadUnique.Location = new Point(10, 295);
            btnUploadUnique.Name = "btnUploadUnique";
            btnUploadUnique.Size = new Size(160, 23);
            btnUploadUnique.TabIndex = 29;
            btnUploadUnique.Text = "Завант. з унік. ім'ям";
            btnUploadUnique.UseVisualStyleBackColor = true;
            btnUploadUnique.Click += btnUploadUnique_Click;
            // 
            // btnUploadGroup
            // 
            btnUploadGroup.Location = new Point(10, 325);
            btnUploadGroup.Name = "btnUploadGroup";
            btnUploadGroup.Size = new Size(160, 23);
            btnUploadGroup.TabIndex = 30;
            btnUploadGroup.Text = "Завант. групу файлів";
            btnUploadGroup.UseVisualStyleBackColor = true;
            btnUploadGroup.Click += btnUploadGroup_Click;
            // 
            // btnUploadDir
            // 
            btnUploadDir.Location = new Point(10, 355);
            btnUploadDir.Name = "btnUploadDir";
            btnUploadDir.Size = new Size(160, 23);
            btnUploadDir.TabIndex = 31;
            btnUploadDir.Text = "Завант. каталог";
            btnUploadDir.UseVisualStyleBackColor = true;
            btnUploadDir.Click += btnUploadDir_Click;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(495, 15);
            label14.Name = "label14";
            label14.Size = new Size(30, 15);
            label14.TabIndex = 8;
            label14.Text = "FTP:";
            // 
            // treeView1
            // 
            treeView1.Location = new Point(495, 60);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(420, 445);
            treeView1.TabIndex = 9;
            // 
            // radioFull
            // 
            radioFull.AutoSize = true;
            radioFull.Checked = true;
            radioFull.Location = new Point(495, 35);
            radioFull.Name = "radioFull";
            radioFull.Size = new Size(68, 19);
            radioFull.TabIndex = 10;
            radioFull.TabStop = true;
            radioFull.Text = "Повний";
            radioFull.UseVisualStyleBackColor = true;
            // 
            // radioShort
            // 
            radioShort.AutoSize = true;
            radioShort.Location = new Point(570, 35);
            radioShort.Name = "radioShort";
            radioShort.Size = new Size(90, 19);
            radioShort.TabIndex = 11;
            radioShort.Text = "Скорочений";
            radioShort.UseVisualStyleBackColor = true;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(12, 518);
            label15.Name = "label15";
            label15.Size = new Size(38, 15);
            label15.TabIndex = 12;
            label15.Text = "Шлях:";
            // 
            // tbPath
            // 
            tbPath.Location = new Point(55, 515);
            tbPath.Name = "tbPath";
            tbPath.Size = new Size(350, 23);
            tbPath.TabIndex = 13;
            // 
            // btnSettings
            // 
            btnSettings.Location = new Point(415, 515);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(100, 23);
            btnSettings.TabIndex = 14;
            btnSettings.Text = "Налаштування";
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.Filter = "Всі файли|*.*|png files|*.png|jpg files|*.jpg|gif files|*.gif|bmp files|*.bmp|exe files|*.exe|rar files|*.rar|zip files|*.zip|txt files|*.txt";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(930, 550);
            Controls.Add(btnSettings);
            Controls.Add(tbPath);
            Controls.Add(label15);
            Controls.Add(radioShort);
            Controls.Add(radioFull);
            Controls.Add(treeView1);
            Controls.Add(label14);
            Controls.Add(groupBox1);
            Controls.Add(btnConnect);
            Controls.Add(tbPass);
            Controls.Add(label3);
            Controls.Add(tbUser);
            Controls.Add(label2);
            Controls.Add(tbHost);
            Controls.Add(label1);
            Name = "Form1";
            Text = "FtpClient";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbHost;
        private Label label2;
        private TextBox tbUser;
        private Label label3;
        private TextBox tbPass;
        private Button btnConnect;
        private GroupBox groupBox1;
        private Button btnSize;
        private Label label4;
        private TextBox tbSizeFile;
        private Button btnCreate;
        private Label label5;
        private TextBox tbNewDir;
        private Button btnRemoveDir;
        private Label label6;
        private TextBox tbRemoveDir;
        private Button btnDelete;
        private Label label7;
        private TextBox tbDeleteFile;
        private Button btnUpload;
        private Label label8;
        private TextBox tbUpload;
        private Button btnDownload;
        private Label label9;
        private TextBox tbDownloadFile;
        private Button btnAppend;
        private Label label10;
        private TextBox tbAppendFile;
        private Button btnGetDate;
        private Label label11;
        private TextBox tbDateFile;
        private Button btnRename;
        private Label label12;
        private TextBox tbRenameFrom;
        private Label label13;
        private TextBox tbRenameTo;
        private Button btnUploadUnique;
        private Button btnUploadGroup;
        private Button btnUploadDir;
        private Label label14;
        private TreeView treeView1;
        private RadioButton radioFull;
        private RadioButton radioShort;
        private Label label15;
        private TextBox tbPath;
        private Button btnSettings;
        private OpenFileDialog openFileDialog1;
        private FolderBrowserDialog folderBrowserDialog1;
    }
}
