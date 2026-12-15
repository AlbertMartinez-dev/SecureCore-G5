using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Reflection;

namespace SecureCore
{
    public partial class frmPrincipal : Form
    {


        public frmPrincipal(string usuari, string nivell)
        {
            InitializeComponent();
            label1.Text = usuari + " - Nivell " + nivell;
            this.Text = "Secure Core - " + usuari;
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void logoutToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            contextMenuStrip1.Show(
        pictureBox1,
        0,
        pictureBox1.Height
    );
        }

        private void swClose1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void swClose1_Load(object sender, EventArgs e)
        {

        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            try
            {
                string ruta = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Users.dll");

                Assembly ensamblat = Assembly.LoadFrom(ruta);

                Type tipus = ensamblat.GetType("Users.frmUsers");

                Form formulari = (Form)Activator.CreateInstance(tipus);

                panel6.Controls.Clear();

                formulari.TopLevel = false;
                formulari.Dock = DockStyle.Fill;

                panel6.Controls.Add(formulari);

                formulari.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en obrir el formulari: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            UserRanks.frmURanks frm = new UserRanks.frmURanks();

            frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string ruta = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Planets.dll");

                Assembly ensamblat = Assembly.LoadFrom(ruta);

                Type tipus = ensamblat.GetType("Planets.frmPlanets");

                Form formulari = (Form)Activator.CreateInstance(tipus);

                panel6.Controls.Clear();

                formulari.TopLevel = false;
                formulari.Dock = DockStyle.Fill;

                panel6.Controls.Add(formulari);

                formulari.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en obrir el formulari: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
