using System.Net;

namespace OOPlab30
{
    public partial class Form1 : Form
    {
        private bool usePassive = true;
        private int timeout = 10000;

        public Form1()
        {
            InitializeComponent();
            LoadSettings();
        }

        private void LoadSettings()
        {
            string path = Path.Combine(Application.StartupPath, "settings.txt");
            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);
                foreach (string line in lines)
                {
                    string[] parts = line.Split('=', 2);
                    if (parts.Length == 2)
                    {
                        switch (parts[0].Trim())
                        {
                            case "Host": tbHost.Text = parts[1].Trim(); break;
                            case "User": tbUser.Text = parts[1].Trim(); break;
                            case "Passive": usePassive = bool.Parse(parts[1].Trim()); break;
                            case "Timeout": timeout = int.Parse(parts[1].Trim()); break;
                        }
                    }
                }
            }
        }

        private FtpWebRequest CreateRequest(string uri)
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uri);
            request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);
            request.UsePassive = usePassive;
            request.Timeout = timeout;
            return request;
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            treeView1.Nodes.Clear();

            FtpWebRequest request = CreateRequest(tbHost.Text + tbPath.Text);

            if (radioFull.Checked)
                request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
            else
                request.Method = WebRequestMethods.Ftp.ListDirectory;

            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            Stream responseStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(responseStream);

            while (!reader.EndOfStream)
            {
                treeView1.Nodes.Add(reader.ReadLine());
            }

            MessageBox.Show(response.WelcomeMessage);
            reader.Close();
            response.Close();
        }

        private void btnSize_Click(object sender, EventArgs e)
        {
            FtpWebRequest request = CreateRequest(tbHost.Text + tbSizeFile.Text);
            request.Method = WebRequestMethods.Ftp.GetFileSize;
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            MessageBox.Show("Розмір файлу: " + response.ContentLength + " байт");
            response.Close();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            FtpWebRequest request = CreateRequest(tbHost.Text + tbNewDir.Text);
            request.Method = WebRequestMethods.Ftp.MakeDirectory;
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            MessageBox.Show("Каталог " + tbNewDir.Text + " створено");
            response.Close();
        }

        private void btnRemoveDir_Click(object sender, EventArgs e)
        {
            FtpWebRequest request = CreateRequest(tbHost.Text + tbRemoveDir.Text);
            request.Method = WebRequestMethods.Ftp.RemoveDirectory;
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            MessageBox.Show("Каталог " + tbRemoveDir.Text + " видалено");
            response.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            FtpWebRequest request = CreateRequest(tbHost.Text + tbDeleteFile.Text);
            request.Method = WebRequestMethods.Ftp.DeleteFile;
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            MessageBox.Show("Файл " + tbDeleteFile.Text + " видалено");
            response.Close();
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            openFileDialog1.FilterIndex = 1;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FtpWebRequest request = CreateRequest(tbHost.Text + tbUpload.Text + openFileDialog1.SafeFileName);
                request.Method = WebRequestMethods.Ftp.UploadFile;
                byte[] file = File.ReadAllBytes(openFileDialog1.FileName);
                Stream strz = request.GetRequestStream();
                strz.Write(file, 0, file.Length);
                strz.Close();
                strz.Dispose();

                MessageBox.Show(openFileDialog1.SafeFileName + " завантажено");
            }
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.FileName = Path.GetFileName(tbDownloadFile.Text);
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FtpWebRequest request = CreateRequest(tbHost.Text + tbDownloadFile.Text);
                request.Method = WebRequestMethods.Ftp.DownloadFile;
                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                Stream responseStream = response.GetResponseStream();

                FileStream fs = new FileStream(saveFileDialog1.FileName, FileMode.Create);
                byte[] buffer = new byte[1024];
                int bytesRead;
                while ((bytesRead = responseStream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    fs.Write(buffer, 0, bytesRead);
                }
                fs.Close();
                responseStream.Close();
                response.Close();

                MessageBox.Show(tbDownloadFile.Text + " завантажено");
            }
        }

        private void btnAppend_Click(object sender, EventArgs e)
        {
            openFileDialog1.FilterIndex = 1;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FtpWebRequest request = CreateRequest(tbHost.Text + tbAppendFile.Text);
                request.Method = WebRequestMethods.Ftp.AppendFile;
                byte[] file = File.ReadAllBytes(openFileDialog1.FileName);
                Stream strz = request.GetRequestStream();
                strz.Write(file, 0, file.Length);
                strz.Close();
                strz.Dispose();

                MessageBox.Show(openFileDialog1.SafeFileName + " дописано до " + tbAppendFile.Text);
            }
        }

        private void btnGetDate_Click(object sender, EventArgs e)
        {
            FtpWebRequest request = CreateRequest(tbHost.Text + tbDateFile.Text);
            request.Method = WebRequestMethods.Ftp.GetDateTimestamp;
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            MessageBox.Show("Дата модифікації: " + response.LastModified);
            response.Close();
        }

        private void btnRename_Click(object sender, EventArgs e)
        {
            FtpWebRequest request = CreateRequest(tbHost.Text + tbRenameFrom.Text);
            request.Method = WebRequestMethods.Ftp.Rename;
            request.RenameTo = tbRenameTo.Text;
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            MessageBox.Show(tbRenameFrom.Text + " перейменовано на " + tbRenameTo.Text);
            response.Close();
        }

        private void btnUploadUnique_Click(object sender, EventArgs e)
        {
            openFileDialog1.FilterIndex = 1;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FtpWebRequest request = CreateRequest(tbHost.Text + tbUpload.Text);
                request.Method = WebRequestMethods.Ftp.UploadFileWithUniqueName;
                byte[] file = File.ReadAllBytes(openFileDialog1.FileName);
                Stream strz = request.GetRequestStream();
                strz.Write(file, 0, file.Length);
                strz.Close();
                strz.Dispose();

                MessageBox.Show(openFileDialog1.SafeFileName + " завантажено з унікальним ім'ям");
            }
        }

        private void btnUploadGroup_Click(object sender, EventArgs e)
        {
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.Multiselect = true;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                foreach (string fileName in openFileDialog1.FileNames)
                {
                    string safeName = Path.GetFileName(fileName);
                    FtpWebRequest request = CreateRequest(tbHost.Text + tbUpload.Text + safeName);
                    request.Method = WebRequestMethods.Ftp.UploadFile;
                    byte[] file = File.ReadAllBytes(fileName);
                    Stream strz = request.GetRequestStream();
                    strz.Write(file, 0, file.Length);
                    strz.Close();
                    strz.Dispose();
                }
                openFileDialog1.Multiselect = false;

                MessageBox.Show("Завантажено " + openFileDialog1.FileNames.Length + " файлів");
            }
        }

        private void btnUploadDir_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedPath = folderBrowserDialog1.SelectedPath;
                string dirName = Path.GetFileName(selectedPath);
                UploadDirectory(selectedPath, tbUpload.Text + dirName + "/");
                MessageBox.Show("Каталог " + dirName + " завантажено");
            }
        }

        private void UploadDirectory(string localPath, string ftpPath)
        {
            try
            {
                FtpWebRequest mkdRequest = CreateRequest(tbHost.Text + ftpPath);
                mkdRequest.Method = WebRequestMethods.Ftp.MakeDirectory;
                FtpWebResponse mkdResponse = (FtpWebResponse)mkdRequest.GetResponse();
                mkdResponse.Close();
            }
            catch { }

            string[] files = Directory.GetFiles(localPath);
            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                FtpWebRequest request = CreateRequest(tbHost.Text + ftpPath + fileName);
                request.Method = WebRequestMethods.Ftp.UploadFile;
                byte[] fileBytes = File.ReadAllBytes(file);
                Stream strz = request.GetRequestStream();
                strz.Write(fileBytes, 0, fileBytes.Length);
                strz.Close();
                strz.Dispose();
            }

            string[] dirs = Directory.GetDirectories(localPath);
            foreach (string dir in dirs)
            {
                string subDirName = Path.GetFileName(dir);
                UploadDirectory(dir, ftpPath + subDirName + "/");
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
            LoadSettings();
        }
    }
}
