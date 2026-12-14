
namespace Users
{
    partial class frmUsers
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbUserRanks = new System.Windows.Forms.ComboBox();
            this.cmbSpecies = new System.Windows.Forms.ComboBox();
            this.cmbPlanets = new System.Windows.Forms.ComboBox();
            this.cmbUserCategories = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.swTextbox1 = new SWControls.SWTextbox();
            this.swTextbox2 = new SWControls.SWTextbox();
            this.swTextbox3 = new SWControls.SWTextbox();
            this.swTextbox4 = new SWControls.SWTextbox();
            this.swTextbox5 = new SWControls.SWTextbox();
            this.swTextbox6 = new SWControls.SWTextbox();
            this.SuspendLayout();
            // 
            // cmbUserRanks
            // 
            this.cmbUserRanks.DisplayMember = "DescUserRank";
            this.cmbUserRanks.FormattingEnabled = true;
            this.cmbUserRanks.Location = new System.Drawing.Point(390, 35);
            this.cmbUserRanks.Name = "cmbUserRanks";
            this.cmbUserRanks.Size = new System.Drawing.Size(121, 24);
            this.cmbUserRanks.TabIndex = 3;
            this.cmbUserRanks.Tag = "UserRanks";
            this.cmbUserRanks.ValueMember = "idUserRank";
            // 
            // cmbSpecies
            // 
            this.cmbSpecies.DisplayMember = "DescSpecie";
            this.cmbSpecies.FormattingEnabled = true;
            this.cmbSpecies.Location = new System.Drawing.Point(645, 79);
            this.cmbSpecies.Name = "cmbSpecies";
            this.cmbSpecies.Size = new System.Drawing.Size(121, 24);
            this.cmbSpecies.TabIndex = 4;
            this.cmbSpecies.Tag = "Species";
            this.cmbSpecies.ValueMember = "idSpecie";
            // 
            // cmbPlanets
            // 
            this.cmbPlanets.DisplayMember = "DescPlanet";
            this.cmbPlanets.FormattingEnabled = true;
            this.cmbPlanets.Location = new System.Drawing.Point(390, 79);
            this.cmbPlanets.Name = "cmbPlanets";
            this.cmbPlanets.Size = new System.Drawing.Size(121, 24);
            this.cmbPlanets.TabIndex = 5;
            this.cmbPlanets.Tag = "Planets";
            this.cmbPlanets.ValueMember = "idPlanet";
            // 
            // cmbUserCategories
            // 
            this.cmbUserCategories.DisplayMember = "DescUserCategory";
            this.cmbUserCategories.FormattingEnabled = true;
            this.cmbUserCategories.Location = new System.Drawing.Point(645, 35);
            this.cmbUserCategories.Name = "cmbUserCategories";
            this.cmbUserCategories.Size = new System.Drawing.Size(121, 24);
            this.cmbUserCategories.TabIndex = 6;
            this.cmbUserCategories.Tag = "UserCategories";
            this.cmbUserCategories.ValueMember = "idUserCategory";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(310, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 17);
            this.label1.TabIndex = 7;
            this.label1.Text = "User rank:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(325, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 17);
            this.label2.TabIndex = 8;
            this.label2.Text = "Planets:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(536, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 17);
            this.label3.TabIndex = 9;
            this.label3.Text = "User Category:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(577, 82);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 17);
            this.label4.TabIndex = 10;
            this.label4.Text = "Especie:";
            // 
            // swTextbox1
            // 
            this.swTextbox1.CampDB = "CodeUser";
            this.swTextbox1.ClauForana = false;
            this.swTextbox1.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swTextbox1.Location = new System.Drawing.Point(23, 37);
            this.swTextbox1.Name = "swTextbox1";
            this.swTextbox1.Requerit = false;
            this.swTextbox1.Size = new System.Drawing.Size(100, 22);
            this.swTextbox1.TabIndex = 11;
            // 
            // swTextbox2
            // 
            this.swTextbox2.CampDB = "Login";
            this.swTextbox2.ClauForana = false;
            this.swTextbox2.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swTextbox2.Location = new System.Drawing.Point(23, 65);
            this.swTextbox2.Name = "swTextbox2";
            this.swTextbox2.Requerit = false;
            this.swTextbox2.Size = new System.Drawing.Size(100, 22);
            this.swTextbox2.TabIndex = 12;
            // 
            // swTextbox3
            // 
            this.swTextbox3.CampDB = "Salt";
            this.swTextbox3.ClauForana = false;
            this.swTextbox3.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swTextbox3.Location = new System.Drawing.Point(23, 93);
            this.swTextbox3.Name = "swTextbox3";
            this.swTextbox3.Requerit = false;
            this.swTextbox3.Size = new System.Drawing.Size(100, 22);
            this.swTextbox3.TabIndex = 13;
            // 
            // swTextbox4
            // 
            this.swTextbox4.CampDB = "Password";
            this.swTextbox4.ClauForana = false;
            this.swTextbox4.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swTextbox4.Location = new System.Drawing.Point(165, 65);
            this.swTextbox4.Name = "swTextbox4";
            this.swTextbox4.Requerit = false;
            this.swTextbox4.Size = new System.Drawing.Size(100, 22);
            this.swTextbox4.TabIndex = 14;
            // 
            // swTextbox5
            // 
            this.swTextbox5.CampDB = "UserName";
            this.swTextbox5.ClauForana = false;
            this.swTextbox5.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swTextbox5.Location = new System.Drawing.Point(165, 38);
            this.swTextbox5.Name = "swTextbox5";
            this.swTextbox5.Requerit = false;
            this.swTextbox5.Size = new System.Drawing.Size(100, 22);
            this.swTextbox5.TabIndex = 15;
            // 
            // swTextbox6
            // 
            this.swTextbox6.CampDB = "ImatgePerfil";
            this.swTextbox6.ClauForana = false;
            this.swTextbox6.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swTextbox6.Location = new System.Drawing.Point(165, 93);
            this.swTextbox6.Name = "swTextbox6";
            this.swTextbox6.Requerit = false;
            this.swTextbox6.Size = new System.Drawing.Size(100, 22);
            this.swTextbox6.TabIndex = 16;
            // 
            // frmUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.swTextbox6);
            this.Controls.Add(this.swTextbox5);
            this.Controls.Add(this.swTextbox4);
            this.Controls.Add(this.swTextbox3);
            this.Controls.Add(this.swTextbox2);
            this.Controls.Add(this.swTextbox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbUserCategories);
            this.Controls.Add(this.cmbPlanets);
            this.Controls.Add(this.cmbSpecies);
            this.Controls.Add(this.cmbUserRanks);
            this.Name = "frmUsers";
            this.Controls.SetChildIndex(this.cmbUserRanks, 0);
            this.Controls.SetChildIndex(this.cmbSpecies, 0);
            this.Controls.SetChildIndex(this.cmbPlanets, 0);
            this.Controls.SetChildIndex(this.cmbUserCategories, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.label4, 0);
            this.Controls.SetChildIndex(this.swTextbox1, 0);
            this.Controls.SetChildIndex(this.swTextbox2, 0);
            this.Controls.SetChildIndex(this.swTextbox3, 0);
            this.Controls.SetChildIndex(this.swTextbox4, 0);
            this.Controls.SetChildIndex(this.swTextbox5, 0);
            this.Controls.SetChildIndex(this.swTextbox6, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbUserRanks;
        private System.Windows.Forms.ComboBox cmbSpecies;
        private System.Windows.Forms.ComboBox cmbPlanets;
        private System.Windows.Forms.ComboBox cmbUserCategories;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private SWControls.SWTextbox swTextbox1;
        private SWControls.SWTextbox swTextbox2;
        private SWControls.SWTextbox swTextbox3;
        private SWControls.SWTextbox swTextbox4;
        private SWControls.SWTextbox swTextbox5;
        private SWControls.SWTextbox swTextbox6;
    }
}
