using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccess;
using SWControls;

namespace BaseForms
{
    public partial class frmBaseFK : Form
    {
        public frmBaseFK()
        {
            InitializeComponent();
        }

        protected string query;
        protected DataSet dts;
        protected Boolean EsNou = false;
        protected ComponentDades dades = new ComponentDades();
        protected Dictionary<string, string> campsFK = new Dictionary<string, string>();

        public string nomTaula { get; set; }

        private void btnNou_Click(object sender, EventArgs e)
        {
            CrearNouRegistre();
        }

        private void btnActualitzar_Click(object sender, EventArgs e)
        {
            ActualitzarDades();
        }

        private void frmBaseFK_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (dts != null)
            {
                dts.Dispose();
                dts = null;
            }
        }
       
        private void frmBaseFK_Load(object sender, EventArgs e)
        {
            dades.Connectar();
            CarregarForanies();
            CarregarDades();
        }

        protected void CarregarDades()
        {
            try
            {
                query = "select * from " + nomTaula;
                dts = dades.PortarTaula(nomTaula);
                dtgDades.DataSource = dts.Tables[nomTaula];

                ConfigurarGraella();
                FerBinding();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en carregar les dades: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected void FerBinding()
        {
            try
            {
                foreach (Control item in this.Controls)
                {
                    if (item is SWTextbox)
                    {
                        SWTextbox ctr = (SWTextbox)item;
                        ctr.DataBindings.Clear();
                        ctr.DataBindings.Add("Text", dts.Tables[nomTaula],
                            ctr.CampDB, true, DataSourceUpdateMode.OnValidation);
                        ctr.Validated += new System.EventHandler(this.ValidarTextBox);
                    }
                    if (item is ComboBox)
                    {
                        ComboBox cmb = (ComboBox)item;

                        string campFK = cmb.ValueMember;

                        if (campsFK.ContainsKey(cmb.Name))
                        {
                            campFK = campsFK[cmb.Name];
                        }

                        cmb.DataBindings.Clear();

                        cmb.DataBindings.Add("SelectedValue", dts.Tables[nomTaula],
                            campFK, true, DataSourceUpdateMode.OnPropertyChanged);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en vincular els controls: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected void ValidarTextBox(object sender, EventArgs e)
        {
            SWTextbox ctr = (SWTextbox)sender;
            if (ctr.DataBindings.Count > 0)
            {
                ctr.DataBindings[0].BindingManagerBase.EndCurrentEdit();
            }
        }

        protected void ActualitzarDades()
        {
            try
            {
                if (EsNou)
                {
                    DataRow dr = dts.Tables[nomTaula].NewRow();

                    foreach (Control item in this.Controls)
                    {
                        if (item is SWTextbox)
                        {
                            SWTextbox ctr = (SWTextbox)item;
                            dr[ctr.CampDB] = ctr.Text;
                        }
                        if (item is ComboBox)
                        {
                            ComboBox cmb = (ComboBox)item;
                            string campFK = cmb.ValueMember;
                            if (campsFK.ContainsKey(cmb.Name))
                            {
                                campFK = campsFK[cmb.Name];
                            }

                            if (cmb.SelectedValue != null)
                            {
                                dr[campFK] = cmb.SelectedValue;
                            } 
                            else
                            {
                                dr[campFK] = DBNull.Value;
                            }
                        }
                    }

                    dts.Tables[nomTaula].Rows.Add(dr);
                    EsNou = false;
                }

                this.BindingContext[dts.Tables[nomTaula]].EndCurrentEdit();

                if (dts.HasChanges())
                {
                    int result = dades.Actualitzar(query, dts);
                    MessageBox.Show("Registres modificats: " + result.ToString());
                }

                dts.Tables[nomTaula].Clear();
                dts = dades.PortarTaula(nomTaula);
                dtgDades.DataSource = dts.Tables[nomTaula];

                ConfigurarGraella();
                FerBinding();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en actualitzar les dades: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected void CrearNouRegistre()
        {
            try
            {
                EsNou = true;

                foreach (Control item in this.Controls)
                {
                    if (item is SWTextbox)
                    {
                        SWTextbox ctr = (SWTextbox)item;
                        ctr.DataBindings.Clear();
                        ctr.Text = "";
                        ctr.Validated -= new System.EventHandler(this.ValidarTextBox);
                    }

                    if (item is ComboBox)
                    {
                        ComboBox cmb = (ComboBox)item;

                        cmb.DataBindings.Clear();
                        cmb.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en crear un nou registre: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        protected virtual void ConfigurarGraella()
        {
        }

        protected void CarregarForanies()
        {
            try
            {
                foreach (Control item in this.Controls)
                {
                    if (item is ComboBox && item.Tag != null)
                    {
                        ComboBox cmb = (ComboBox)item;

                        string nomForania = cmb.Tag.ToString();

                        DataSet dtsForania = dades.PortarTaula(nomForania);

                        cmb.DataSource = dtsForania.Tables[nomForania];
                        cmb.DropDownStyle = ComboBoxStyle.DropDownList;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en carregar les taules foranes: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
