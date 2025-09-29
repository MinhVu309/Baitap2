using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Baitap2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Nạp tất cả font hệ thống vào comboBoxFont
            foreach (FontFamily font in System.Drawing.FontFamily.Families)
            {
                cmbFont.Items.Add(font.Name);
            }

            // Nạp size chuẩn vào comboBoxSize
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int size in sizes)
            {
                cmbSize.Items.Add(size.ToString());
            }

            // Giá trị mặc định ban đầu
            cmbFont.SelectedItem = "Tahoma";
            cmbSize.SelectedItem = "14";
        }
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            richTextBox1.Font = new Font("Tahoma", 14);
        }
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text file (*.txt)|*.txt|Rich Text File (*.rtf)|*.rtf";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (ofd.FileName.EndsWith(".rtf"))
                    richTextBox1.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                else
                    richTextBox1.LoadFile(ofd.FileName, RichTextBoxStreamType.PlainText);
            }
        }
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Rich Text File (*.rtf)|*.rtf|Text file (*.txt)|*.txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (sfd.FileName.EndsWith(".rtf"))
                    richTextBox1.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                else
                    richTextBox1.SaveFile(sfd.FileName, RichTextBoxStreamType.PlainText);
            }
        }
        // Bold
        private void btnBold_Click(object sender, EventArgs e)
        {
            Font currentFont = richTextBox1.SelectionFont;
            FontStyle newFontStyle = currentFont.Style ^ FontStyle.Bold; // bật/tắt Bold
            richTextBox1.SelectionFont = new Font(currentFont, newFontStyle);
        }

        // Italic
        private void btnItalic_Click(object sender, EventArgs e)
        {
            Font currentFont = richTextBox1.SelectionFont;
            FontStyle newFontStyle = currentFont.Style ^ FontStyle.Italic; // bật/tắt Italic
            richTextBox1.SelectionFont = new Font(currentFont, newFontStyle);
        }
        // Chọn font
        private void comboBoxFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                richTextBox1.SelectionFont = new Font(cmbFont.Text, richTextBox1.SelectionFont.Size);
            }
        }

        // Chọn size
        private void comboBoxSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (float.TryParse(cmbSize.Text, out float newSize))
            {
                if (richTextBox1.SelectionFont != null)
                {
                    richTextBox1.SelectionFont = new Font(
                        richTextBox1.SelectionFont.FontFamily,
                        newSize,
                        richTextBox1.SelectionFont.Style
                    );
                }
            }
        }
        private void formatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;

            if (fontDlg.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionFont = fontDlg.Font;
                richTextBox1.SelectionColor = fontDlg.Color;
            }
        }
        private void btnUnderline_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                Font currentFont = richTextBox1.SelectionFont;
                FontStyle newFontStyle;

                // Nếu đang có gạch chân thì bỏ, nếu chưa có thì thêm
                if (currentFont.Underline)
                {
                    newFontStyle = currentFont.Style & ~FontStyle.Underline;
                }
                else
                {
                    newFontStyle = currentFont.Style | FontStyle.Underline;
                }

                richTextBox1.SelectionFont = new Font(currentFont, newFontStyle);
            }
        }
        private void Out_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
