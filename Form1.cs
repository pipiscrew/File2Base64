using System;
using System.IO;
using System.Windows.Forms;

namespace File2Base64
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtFile_DragDrop(object sender, DragEventArgs e)
        {
            string[] FileList = (string[])e.Data.GetData(DataFormats.FileDrop, false);
            txtFile.Text = FileList[0];
        }
        private void txtFile_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;

        }

        private void btn2base64_Click(object sender, EventArgs e)
        {
            string f = GetFilename(true);
            File.WriteAllText(f, Convert.ToBase64String(File.ReadAllBytes(txtFile.Text)));
            PointFile(f);
        }

        private void btn2file_Click(object sender, EventArgs e)
        {
            string f =  GetFilename(false);
            File.WriteAllBytes(f, Convert.FromBase64String(File.ReadAllText(txtFile.Text)));
            PointFile(f);
        }

        private static string GetFilename(bool inputFile)
        {
            return Application.StartupPath + "\\" + (inputFile ? "inp-" : "out-") + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt";
        }

        private static void PointFile(string filePath)
        {
            System.Diagnostics.Process.Start("explorer.exe", string.Format("/select,\"{0}\"", filePath));
        }

    }
}
