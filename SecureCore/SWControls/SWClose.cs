using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SWControls
{
    public partial class SWClose : UserControl
    {
        public SWClose()
        {
            InitializeComponent();
            lblclose.Click += (s, e) => this.OnClick(e);

        }

        private void lblclose_MouseHover(object sender, EventArgs e)
        {
            lblclose.ForeColor = Color.Red;
        }

        private void lblclose_MouseLeave(object sender, EventArgs e)
        {
            lblclose.ForeColor = Color.Firebrick;

        }
    }
}
