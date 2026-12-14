using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UserCategories
{
    public partial class frmUserCategories : BaseForms.frmBaseSimple
    {
        public frmUserCategories()
        {
            InitializeComponent();

            nomTaula = "UserCategories";
        }

        protected override void ConfigurarGraella()
        {
            dtgDades.Columns["idUserCategory"].Visible = false;

            dtgDades.Columns["CodeUserCategory"].HeaderText = "Codi";
            dtgDades.Columns["DescUserCategory"].HeaderText = "Descripció";
            dtgDades.Columns["AccessLevel"].HeaderText = "Nivell d'accés";
        }
    }
}
