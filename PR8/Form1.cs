using System;
using System.Drawing;
using System.Windows.Forms;

namespace PR8
{
    public partial class Form1 : Form
    {
        private readonly World w = new World();

        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
            DoubleBuffered = true;
            UpdateStatus();
        }

        // Світ малюється в OnPaint, тому не зникає після згортання чи перекриття вікна
        // (раніше малювався через CreateGraphics і "стирався" кольором фону).
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.DrawRectangle(Pens.LightGray, 0, 0, World.MaxX + World.Delta, World.MaxY + World.Delta);
            w.Draw(e.Graphics);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            w.Live();
            UpdateStatus();
            Invalidate();
        }

        private void UpdateStatus()
        {
            Text = string.Format(
                "Екосистема — крок {0} | дубів: {1}, гусениць: {2}, павуків: {3} | з'їдено дубів: {4}, гусениць: {5}",
                w.Step, w.OakCount, w.CaterpillarCount, w.SpiderCount, w.OakEaten, w.CaterpillarEaten);
        }
    }
}
