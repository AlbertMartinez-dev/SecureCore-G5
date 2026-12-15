using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SpaceShipCategories
{
    public partial class frmSpaceShipCategories : BaseForms.frmBaseSimple
    {
        public frmSpaceShipCategories()
        {
            InitializeComponent();

            nomTaula = "SpaceShipCategories";
        }

        protected override void ConfigurarGraella()
        {
            dtgDades.Columns["idSpaceShipCategory"].Visible = false;

            dtgDades.Columns["CodeSpaceShipCategory"].HeaderText = "Codi";
            dtgDades.Columns["DescSpaceShipCategory"].HeaderText = "Descripció";
        }
    }
}
