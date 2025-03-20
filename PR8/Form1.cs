using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PR8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            w = new World();
            World.g = this.CreateGraphics();
            World.bkcolor = this.BackColor;
        }
        World w; 

        private void button1_Click(object sender, EventArgs e)
        {
            w.live();
        }
    }
}
