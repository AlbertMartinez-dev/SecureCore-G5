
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
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cmbUserRanks
            // 
            this.cmbUserRanks.DisplayMember = "DescUserRank";
            this.cmbUserRanks.FormattingEnabled = true;
            this.cmbUserRanks.Location = new System.Drawing.Point(592, 46);
            this.cmbUserRanks.Name = "cmbUserRanks";
            this.cmbUserRanks.Size = new System.Drawing.Size(136, 24);
            this.cmbUserRanks.TabIndex = 3;
            this.cmbUserRanks.Tag = "UserRanks";
            this.cmbUserRanks.ValueMember = "idUserRank";
            // 
            // cmbSpecies
            // 
            this.cmbSpecies.DisplayMember = "DescSpecie";
            this.cmbSpecies.FormattingEnabled = true;
            this.cmbSpecies.Location = new System.Drawing.Point(857, 89);
            this.cmbSpecies.Name = "cmbSpecies";
            this.cmbSpecies.Size = new System.Drawing.Size(136, 24);
            this.cmbSpecies.TabIndex = 4;
            this.cmbSpecies.Tag = "Species";
            this.cmbSpecies.ValueMember = "idSpecie";
            // 
            // cmbPlanets
            // 
            this.cmbPlanets.DisplayMember = "DescPlanet";
            this.cmbPlanets.FormattingEnabled = true;
            this.cmbPlanets.Location = new System.Drawing.Point(592, 89);
            this.cmbPlanets.Name = "cmbPlanets";
            this.cmbPlanets.Size = new System.Drawing.Size(136, 24);
            this.cmbPlanets.TabIndex = 5;
            this.cmbPlanets.Tag = "Planets";
            this.cmbPlanets.ValueMember = "idPlanet";
            // 
            // cmbUserCategories
            // 
            this.cmbUserCategories.DisplayMember = "DescUserCategory";
            this.cmbUserCategories.FormattingEnabled = true;
            this.cmbUserCategories.Location = new System.Drawing.Point(857, 46);
            this.cmbUserCategories.Name = "cmbUserCategories";
            this.cmbUserCategories.Size = new System.Drawing.Size(136, 24);
            this.cmbUserCategories.TabIndex = 6;
            this.cmbUserCategories.Tag = "UserCategories";
            this.cmbUserCategories.ValueMember = "idUserCategory";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(512, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 17);
            this.label1.TabIndex = 7;
            this.label1.Text = "User rank:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(527, 92);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 17);
            this.label2.TabIndex = 8;
            this.label2.Text = "Planets:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(748, 49);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 17);
            this.label3.TabIndex = 9;
            this.label3.Text = "User Category:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(789, 92);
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
            this.swTextbox1.Location = new System.Drawing.Point(120, 46);
            this.swTextbox1.Name = "swTextbox1";
            this.swTextbox1.Requerit = false;
            this.swTextbox1.Size = new System.Drawing.Size(117, 22);
            this.swTextbox1.TabIndex = 11;
            // 
            // swTextbox2
            // 
            this.swTextbox2.CampDB = "Login";
            this.swTextbox2.ClauForana = false;
            this.swTextbox2.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swTextbox2.Location = new System.Drawing.Point(120, 89);
            this.swTextbox2.Name = "swTextbox2";
            this.swTextbox2.Requerit = false;
            this.swTextbox2.Size = new System.Drawing.Size(117, 22);
            this.swTextbox2.TabIndex = 12;
            // 
            // swTextbox3
            // 
            this.swTextbox3.CampDB = "Salt";
            this.swTextbox3.ClauForana = false;
            this.swTextbox3.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swTextbox3.Location = new System.Drawing.Point(120, 129);
            this.swTextbox3.Name = "swTextbox3";
            this.swTextbox3.Requerit = false;
            this.swTextbox3.Size = new System.Drawing.Size(117, 22);
            this.swTextbox3.TabIndex = 13;
            // 
            // swTextbox4
            // 
            this.swTextbox4.CampDB = "Password";
            this.swTextbox4.ClauForana = false;
            this.swTextbox4.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swTextbox4.Location = new System.Drawing.Point(373, 89);
            this.swTextbox4.Name = "swTextbox4";
            this.swTextbox4.Requerit = false;
            this.swTextbox4.Size = new System.Drawing.Size(117, 22);
            this.swTextbox4.TabIndex = 14;
            // 
            // swTextbox5
            // 
            this.swTextbox5.CampDB = "UserName";
            this.swTextbox5.ClauForana = false;
            this.swTextbox5.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swTextbox5.Location = new System.Drawing.Point(373, 46);
            this.swTextbox5.Name = "swTextbox5";
            this.swTextbox5.Requerit = false;
            this.swTextbox5.Size = new System.Drawing.Size(117, 22);
            this.swTextbox5.TabIndex = 15;
            // 
            // swTextbox6
            // 
            this.swTextbox6.CampDB = "ImatgePerfil";
            this.swTextbox6.ClauForana = false;
            this.swTextbox6.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swTextbox6.Location = new System.Drawing.Point(373, 129);
            this.swTextbox6.Name = "swTextbox6";
            this.swTextbox6.Requerit = false;
            this.swTextbox6.Size = new System.Drawing.Size(117, 22);
            this.swTextbox6.TabIndex = 16;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(31, 49);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 17);
            this.label5.TabIndex = 17;
            this.label5.Text = "Codi usuari:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(283, 49);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 17);
            this.label6.TabIndex = 18;
            this.label6.Text = "Nom usuari:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(67, 92);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 17);
            this.label7.TabIndex = 19;
            this.label7.Text = "Login:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(275, 92);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(92, 17);
            this.label8.TabIndex = 20;
            this.label8.Text = "Contrasenya:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(78, 132);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(36, 17);
            this.label9.TabIndex = 21;
            this.label9.Text = "Salt:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(278, 132);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(89, 17);
            this.label10.TabIndex = 22;
            this.label10.Text = "Imatge perfil:";
            // 
            // frmUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.ClientSize = new System.Drawing.Size(1028, 450);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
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
            this.Controls.SetChildIndex(this.label5, 0);
            this.Controls.SetChildIndex(this.label6, 0);
            this.Controls.SetChildIndex(this.label7, 0);
            this.Controls.SetChildIndex(this.label8, 0);
            this.Controls.SetChildIndex(this.label9, 0);
            this.Controls.SetChildIndex(this.label10, 0);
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
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
    }
}
