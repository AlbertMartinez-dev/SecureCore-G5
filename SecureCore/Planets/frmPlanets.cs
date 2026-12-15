using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Planets
{
    public partial class frmPlanets : BaseForms.frmBaseFK
    {
        public frmPlanets()
        {
            InitializeComponent();
            nomTaula = "Planets";
            campsFK.Add("cmbNatives", "idNatives");
        }

        protected override void ConfigurarGraella()
        {
            dtgDades.Columns["idPlanet"].Visible = false;

            dtgDades.Columns["CodePlanet"].HeaderText = "Codi";
            dtgDades.Columns["DescPlanet"].HeaderText = "Nom del planeta";
            dtgDades.Columns["idSector"].HeaderText = "Sector";
            dtgDades.Columns["long"].HeaderText = "Longitud";
            dtgDades.Columns["lat"].HeaderText = "Latitud";
            dtgDades.Columns["parsecs"].HeaderText = "Parsecs";
            dtgDades.Columns["idNatives"].HeaderText = "Natius";
            dtgDades.Columns["idFiliation"].HeaderText = "Filiació";
            dtgDades.Columns["PlanetPicture"].HeaderText = "Imatge";
            dtgDades.Columns["IPPlanet"].HeaderText = "Adreça IP";
            dtgDades.Columns["PortPlanet"].HeaderText = "Port principal";
            dtgDades.Columns["PortPlanet1"].HeaderText = "Port secundari";
        }
    }
}
