using System;
using System.Drawing;
using System.Windows.Forms;

namespace Paint
{
    public partial class Form1 : Form
    {
        Bitmap a; Graphics aa; int b, bb; int c = 0; Color ccc = Color.Black;

        public Form1()
        {
            InitializeComponent();
            a = new Bitmap(4000, 4000); aa = Graphics.FromImage(a); aa.Clear(Color.White);
            button1.Text = "Цвет"; button2.Text = "Очистить"; Text = "Paint";
            numericUpDown1.Minimum = 1; numericUpDown1.Maximum = 100; numericUpDown1.Value = 5;
            panel1.BackColor = Color.White;
            panel1.Paint += (q, w) => { w.Graphics.DrawImage(a, 0, 0, a.Width, a.Height); };
            panel1.MouseDown += (q, w) => { if (w.Button == MouseButtons.Left) { c = 1; b = w.X; bb = w.Y; aa.FillEllipse(new SolidBrush(ccc), w.X - (int)numericUpDown1.Value / 2, w.Y - (int)numericUpDown1.Value / 2, (int)numericUpDown1.Value, (int)numericUpDown1.Value); panel1.Invalidate(); } };
            panel1.MouseMove += (q, w) => { if (c == 1) { if (c != 0) { Pen d = new Pen(ccc, (int)numericUpDown1.Value); d.StartCap = System.Drawing.Drawing2D.LineCap.Round; d.EndCap = System.Drawing.Drawing2D.LineCap.Round; aa.DrawLine(d, b, bb, w.X, w.Y); b = w.X; bb = w.Y; panel1.Invalidate(); } } };
            panel1.MouseUp += (q, w) => { if (c == 1) { c = 0; } else { c = 0; } };
            button1.Click += (q, w) => { ColorDialog dd = new ColorDialog(); if (dd.ShowDialog() == DialogResult.OK) { ccc = dd.Color; } };
            button2.Click += (q, w) => { aa.Clear(Color.White); panel1.Invalidate(); };
        }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}