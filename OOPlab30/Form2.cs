using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OOPlab30
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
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
                            case "Host": tbSettingsHost.Text = parts[1].Trim(); break;
                            case "User": tbSettingsUser.Text = parts[1].Trim(); break;
                            case "Passive": chkPassive.Checked = bool.Parse(parts[1].Trim()); break;
                            case "Timeout": tbSettingsTimeout.Text = parts[1].Trim(); break;
                        }
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(Application.StartupPath, "settings.txt");
            string[] lines = new string[]
            {
                "Host=" + tbSettingsHost.Text,
                "User=" + tbSettingsUser.Text,
                "Passive=" + chkPassive.Checked,
                "Timeout=" + tbSettingsTimeout.Text
            };
            File.WriteAllLines(path, lines);
            MessageBox.Show("Налаштування збережено");
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
