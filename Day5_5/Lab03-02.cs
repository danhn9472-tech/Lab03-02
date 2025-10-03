using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day5_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;
            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richText.ForeColor = fontDlg.Color;
                richText.Font = fontDlg.Font;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            richText.Font = new Font("Tahoma", 14);
            cmbFonts.Text = "Tahoma";
            cmbSize.Text = "14";
            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                cmbFonts.Items.Add(font.Name);
            }
            List<int> listSize = new List<int> { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (var s in listSize)
            {
                cmbSize.Items.Add(s);
            }
        }

        private void tạoVănBảnMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richText.Clear();
            richText.Font = new Font("Tahoma", 14);
            cmbFonts.Text = "Tahoma";
            cmbSize.Text = "14";
        }

        private void mởTệpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog oFile1 = new OpenFileDialog();
            oFile1.Filter = "Text Files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf";
            if (oFile1.ShowDialog() == DialogResult.OK)
            {
                string filePath = oFile1.FileName;
                if (Path.GetExtension(filePath).ToLower() == ".rtf")
                {
                    richText.LoadFile(filePath, RichTextBoxStreamType.RichText);
                }
                else
                {
                    richText.LoadFile(filePath, RichTextBoxStreamType.PlainText);
                }
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            richText.Clear();
            richText.Font = new Font("Tahoma", 14);
            cmbFonts.Text = "Tahoma";
            cmbSize.Text = "14";
        }

        private void mởTệpTinToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenFileDialog oFile1 = new OpenFileDialog();
            oFile1.Filter = "Text Files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf";
            if (oFile1.ShowDialog() == DialogResult.OK)
            {
                string filePath = oFile1.FileName;
                if (Path.GetExtension(filePath).ToLower() == ".rtf")
                {
                    richText.LoadFile(filePath, RichTextBoxStreamType.RichText);
                }
                else
                {
                    richText.LoadFile(filePath, RichTextBoxStreamType.PlainText);
                }
            }
        }

        private void lưuNộiDungVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sFile = new SaveFileDialog();
            sFile.Filter = "text Files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf";
            sFile.FilterIndex = 1;
            sFile.RestoreDirectory = true;
            sFile.Title = "Lưu file";
            sFile.DefaultExt = "txt";

            if(sFile.ShowDialog() == DialogResult.OK)
            {
               string filePath = sFile.FileName;
               File.WriteAllText(filePath, richText.Text);
               MessageBox.Show("Lưu file thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            SaveFileDialog sFile = new SaveFileDialog();
            sFile.Filter = "text Files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf";
            sFile.FilterIndex = 1;
            sFile.RestoreDirectory = true;
            sFile.Title = "Lưu file";
            sFile.DefaultExt = "txt";

            if (sFile.ShowDialog() == DialogResult.OK)
            {
                string filePath = sFile.FileName;
                File.WriteAllText(filePath, richText.Text);
                MessageBox.Show("Lưu file thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            if (richText.SelectionLength > 0)
            {
                bool isCurrentBold = richText.SelectionFont?.Bold ?? false;
                FontStyle newStyle = isCurrentBold ? FontStyle.Regular : FontStyle.Bold;
                Font currentFont = richText.SelectionFont ?? richText.Font;

                richText.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }

        private void btnItalics_Click(object sender, EventArgs e)
        {
            if (richText.SelectionLength > 0)
            {
                bool isCurrentItalic = richText.SelectionFont?.Italic ?? false;
                FontStyle newStyle = isCurrentItalic ? FontStyle.Regular : FontStyle.Italic;
                Font currentFont = richText.SelectionFont ?? richText.Font;

                richText.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            if (richText.SelectionLength > 0)
            {
                bool isCurrentUnderline = richText.SelectionFont?.Bold ?? false;
                FontStyle newStyle = isCurrentUnderline ? FontStyle.Regular : FontStyle.Underline;
                Font currentFont = richText.SelectionFont ?? richText.Font;

                richText.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }
    }
}
