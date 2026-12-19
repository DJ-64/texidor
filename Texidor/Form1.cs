using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Texidor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {


        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Title = "Save Text File";
            saveFileDialog1.FileName = "MyTexidorFile.txt";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog1.FileName, textBox1.Text);
            }
        }

        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Open Text File";
            saveFileDialog1.FileName = "MyTexidorFile.txt";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string content = File.ReadAllText(openFileDialog1.FileName);

                textBox1.Text = content;
            }
        }

        // Prefrences and Theme Options

        // Default Theme
        private void defaultToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Options
            Color WindowBack = Color.White;
            Color TextBack = Color.White;
            Color TextFore = Color.Black;
            Color ToolsBack = Color.White;
            Color ToolsFore = Color.Black;
            Font TextFont = new Font("Microsoft Sans Serif", 15.75f, FontStyle.Regular);

            // Setting it to the form
            Form1.ActiveForm.BackColor = WindowBack;
            textBox1.BackColor = TextBack;
            textBox1.ForeColor = TextFore;
            menuStrip1.BackColor = ToolsBack;
            menuStrip1.ForeColor = ToolsFore;
            textBox1.Font = TextFont;
        }

        // Dark Theme
        private void darkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Options
            Color WindowBack = Color.Black;
            Color TextBack = Color.Black;
            Color TextFore = Color.White;
            Color ToolsBack = Color.Gray;
            Color ToolsFore = Color.Black;
            Font TextFont = new Font("Microsoft Sans Serif", 15.75f, FontStyle.Regular);

            // Setting it to the form
            Form1.ActiveForm.BackColor = WindowBack;
            textBox1.BackColor = TextBack;
            textBox1.ForeColor = TextFore;
            menuStrip1.BackColor = ToolsBack;
            menuStrip1.ForeColor = ToolsFore;
            textBox1.Font = TextFont;
        }

        // BSoD Blue Theme
        private void bSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Options
            Color WindowBack = Color.DodgerBlue;
            Color TextBack = Color.DodgerBlue;
            Color TextFore = Color.White;
            Color ToolsBack = Color.SteelBlue;
            Color ToolsFore = Color.White;
            Font TextFont = new Font("Microsoft Sans Serif", 15.75f, FontStyle.Regular);

            // Setting it to the form
            Form1.ActiveForm.BackColor = WindowBack;
            textBox1.BackColor = TextBack;
            textBox1.ForeColor = TextFore;
            menuStrip1.BackColor = ToolsBack;
            menuStrip1.ForeColor = ToolsFore;
            textBox1.Font = TextFont;
        }

        // Compass R (Sharp) Theme
        private void sharpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Options
            Color WindowBack = Color.Black;
            Color TextBack = Color.Black;
            Color TextFore = Color.Red;
            Color ToolsBack = Color.Black;
            Color ToolsFore = Color.Red;
            Font TextFont = new Font("Microsoft Sans Serif", 15.75f, FontStyle.Regular);

            // Setting it to the form
            Form1.ActiveForm.BackColor = WindowBack;
            textBox1.BackColor = TextBack;
            textBox1.ForeColor = TextFore;
            menuStrip1.BackColor = ToolsBack;
            menuStrip1.ForeColor = ToolsFore;
            textBox1.Font = TextFont;
        }

        // Compass G Theme
        private void compassGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Options
            Color WindowBack = Color.Black;
            Color TextBack = Color.Black;
            Color TextFore = Color.Lime;
            Color ToolsBack = Color.Black;
            Color ToolsFore = Color.Lime;
            Font TextFont = new Font("Microsoft Sans Serif", 15.75f, FontStyle.Regular);

            // Setting it to the form
            Form1.ActiveForm.BackColor = WindowBack;
            textBox1.BackColor = TextBack;
            textBox1.ForeColor = TextFore;
            menuStrip1.BackColor = ToolsBack;
            menuStrip1.ForeColor = ToolsFore;
            textBox1.Font = TextFont;
        }

        // Cute Theme
        private void cuteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Options
            Color WindowBack = Color.LightPink;
            Color TextBack = Color.Pink;
            Color TextFore = Color.Black;
            Color ToolsBack = Color.Pink;
            Color ToolsFore = Color.Black;
            Font TextFont = new Font("Microsoft Sans Serif", 15.75f, FontStyle.Regular);

            // Setting it to the form
            Form1.ActiveForm.BackColor = WindowBack;
            textBox1.BackColor = TextBack;
            textBox1.ForeColor = TextFore;
            menuStrip1.BackColor = ToolsBack;
            menuStrip1.ForeColor = ToolsFore;
            textBox1.Font = TextFont;
        }


        // Insert
        private void bulletPointToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.AppendText("● ");
        }

        // BBCode/Steam Quick Formatting
        private void boldToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.AppendText("[b]text[/b]");
        }

        private void italicToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.AppendText("[i]text[/i]");
        }

        private void underlineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.AppendText("[u]text[/u]");
        }

        private void strikethroughToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.AppendText("[s]text[/s]");
        }

        // Markdown Quick Formatting
        private void headerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.AppendText("# text");
        }

        private void boldToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            textBox1.AppendText("**text**");
        }

        private void italicToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            textBox1.AppendText("*text*");
        }

        private void blockquoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.AppendText("> text");
        }

        private void imageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.AppendText("![alt text](/image.png)");
        }

        private void insertToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
