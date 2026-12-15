using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Users
{
    public partial class frmUsers : BaseForms.frmBaseFK
    {
        public frmUsers()
        {
            InitializeComponent();
            nomTaula = "Users";
        }

        protected override void ConfigurarGraella()
        {
            dtgDades.Columns["idUser"].Visible = false;

            dtgDades.Columns["CodeUser"].HeaderText = "Codi";
            dtgDades.Columns["UserName"].HeaderText = "Nom d'usuari";
            dtgDades.Columns["Login"].HeaderText = "Login";
            dtgDades.Columns["Password"].HeaderText = "Contrasenya";
            dtgDades.Columns["Salt"].HeaderText = "Salt";
            dtgDades.Columns["idUserRank"].HeaderText = "Rang";
            dtgDades.Columns["idUserCategory"].HeaderText = "Categoria";
            dtgDades.Columns["idPlanet"].HeaderText = "Planeta";
            dtgDades.Columns["idSpecie"].HeaderText = "Espècie";
            dtgDades.Columns["ImatgePerfil"].HeaderText = "Imatge de perfil";
        }
    }
}
