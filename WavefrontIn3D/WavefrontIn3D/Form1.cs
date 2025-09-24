using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WavefrontIn3D
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ReadObjFile readObjFile = new ReadObjFile();
            readObjFile.ReadOBJ("block.obj");
            //Object block = new Object();
            _3dSpaceCal asd = new _3dSpaceCal();
            double a, b;
            (a, b) = asd.RelativeRotationZ(285, -1, 6, -2, -3);
            MessageBox.Show(Convert.ToString(a));
            MessageBox.Show(Convert.ToString(b));
        }
    }
}
