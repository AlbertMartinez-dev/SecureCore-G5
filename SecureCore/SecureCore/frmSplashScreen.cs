using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecureCore
{
    public partial class frmSplashScreen : Form
    {

        private string[] missatges =
       {
            "Iniciant SecureCore...",
            "Carregant components...",
            "Conectant a la base de dades...",
            "Estat conexió...",
            "Preparant entorn..."
        };


        private int indexMissatge = 0;
        public frmSplashScreen()
        {

            InitializeComponent();

            Timer();
        }


        public void Timer()
        {

            pgbSplash.Minimum = 0;
            pgbSplash.Maximum = 100;
            pgbSplash.Value = 0;

            lblPercentatge.Text = "0%";
            lblEstat.Text = missatges[0];

            timer1.Interval = 70;

            timer1.Start();



            pgbSplash.Value++;
        }



        private void timer1_Tick_1(object sender, EventArgs e)
        {
            if (pgbSplash.Value < pgbSplash.Maximum)
            {
                pgbSplash.Value++;

                int porcentaje = (int)(
                    (double)pgbSplash.Value / pgbSplash.Maximum * 100
                );

                lblPercentatge.Text = porcentaje + "%";

                
                int I = Math.Min(
                    porcentaje / 17,
                    missatges.Length - 1
                );

                if (I != indexMissatge)
                {
                    indexMissatge = I;
                    lblEstat.Text = missatges[indexMissatge];
                }
            }
            else
            {
                timer1.Stop();

                this.Close();
            }

        }
    }
}
