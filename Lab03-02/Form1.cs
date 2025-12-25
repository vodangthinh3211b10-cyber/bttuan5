using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            // Load Font
            foreach (FontFamily font in FontFamily.Families)
            {
                cboFont.Items.Add(font.Name);
            }

            // Load Size
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int s in sizes)
            {
                cboSize.Items.Add(s);
            }

            cboFont.Text = "Tahoma";
            cboSize.Text = "14";
            rtbVanBan.Font = new Font("Tahoma", 14);
        }
        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;

            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                rtbVanBan.Font = fontDlg.Font;
                rtbVanBan.ForeColor = fontDlg.Color;
            }
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            FontStyle style = rtbVanBan.SelectionFont.Style ^ FontStyle.Bold;
            rtbVanBan.SelectionFont = new Font(rtbVanBan.SelectionFont, style);
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            FontStyle style = rtbVanBan.SelectionFont.Style ^ FontStyle.Italic;
            rtbVanBan.SelectionFont = new Font(rtbVanBan.SelectionFont, style);
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            FontStyle style = rtbVanBan.SelectionFont.Style ^ FontStyle.Underline;
            rtbVanBan.SelectionFont = new Font(rtbVanBan.SelectionFont, style);
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text files|*.txt;*.rtf";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (ofd.FileName.EndsWith(".rtf"))
                    rtbVanBan.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                else
                    rtbVanBan.LoadFile(ofd.FileName, RichTextBoxStreamType.PlainText);
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Rich Text|*.rtf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                rtbVanBan.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                MessageBox.Show("Lưu thành công");
            }
        }

     

        private void cboFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rtbVanBan.SelectionFont != null)
            {
                rtbVanBan.SelectionFont = new Font(
                    cboFont.Text,
                    rtbVanBan.SelectionFont.Size,
                    rtbVanBan.SelectionFont.Style
                );
            }
        }

        private void cboSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rtbVanBan.SelectionFont != null)
            {
                rtbVanBan.SelectionFont = new Font(
                    rtbVanBan.SelectionFont.FontFamily,
                    float.Parse(cboSize.Text),
                    rtbVanBan.SelectionFont.Style
                );
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
