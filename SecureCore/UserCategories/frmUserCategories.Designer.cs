
namespace UserCategories
{
    partial class frmUserCategories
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
            this.swtCodi = new SWControls.SWTextbox();
            this.swtDescripcio = new SWControls.SWTextbox();
            this.swtNivell = new SWControls.SWTextbox();
            this.lblCodi = new System.Windows.Forms.Label();
            this.lblDescripcio = new System.Windows.Forms.Label();
            this.lblNivell = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // swtCodi
            // 
            this.swtCodi.CampDB = "CodeUserCategory";
            this.swtCodi.ClauForana = false;
            this.swtCodi.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swtCodi.Location = new System.Drawing.Point(24, 77);
            this.swtCodi.Name = "swtCodi";
            this.swtCodi.Requerit = true;
            this.swtCodi.Size = new System.Drawing.Size(100, 22);
            this.swtCodi.TabIndex = 5;
            // 
            // swtDescripcio
            // 
            this.swtDescripcio.CampDB = "DescUserCategory";
            this.swtDescripcio.ClauForana = false;
            this.swtDescripcio.DadaPermesa = SWControls.SWTextbox.TipusDada.Text;
            this.swtDescripcio.Location = new System.Drawing.Point(150, 77);
            this.swtDescripcio.Name = "swtDescripcio";
            this.swtDescripcio.Requerit = true;
            this.swtDescripcio.Size = new System.Drawing.Size(250, 22);
            this.swtDescripcio.TabIndex = 6;
            // 
            // swtNivell
            // 
            this.swtNivell.CampDB = "AccessLevel";
            this.swtNivell.ClauForana = false;
            this.swtNivell.DadaPermesa = SWControls.SWTextbox.TipusDada.Numero;
            this.swtNivell.Location = new System.Drawing.Point(426, 77);
            this.swtNivell.Name = "swtNivell";
            this.swtNivell.Requerit = true;
            this.swtNivell.Size = new System.Drawing.Size(100, 22);
            this.swtNivell.TabIndex = 7;
            // 
            // lblCodi
            // 
            this.lblCodi.AutoSize = true;
            this.lblCodi.Location = new System.Drawing.Point(21, 57);
            this.lblCodi.Name = "lblCodi";
            this.lblCodi.Size = new System.Drawing.Size(36, 17);
            this.lblCodi.TabIndex = 8;
            this.lblCodi.Text = "Codi";
            // 
            // lblDescripcio
            // 
            this.lblDescripcio.AutoSize = true;
            this.lblDescripcio.Location = new System.Drawing.Point(147, 57);
            this.lblDescripcio.Name = "lblDescripcio";
            this.lblDescripcio.Size = new System.Drawing.Size(74, 17);
            this.lblDescripcio.TabIndex = 9;
            this.lblDescripcio.Text = "Descripció";
            // 
            // lblNivell
            // 
            this.lblNivell.AutoSize = true;
            this.lblNivell.Location = new System.Drawing.Point(423, 57);
            this.lblNivell.Name = "lblNivell";
            this.lblNivell.Size = new System.Drawing.Size(96, 17);
            this.lblNivell.TabIndex = 10;
            this.lblNivell.Text = "Nivell d'accés";
            // 
            // frmUserCategories
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblNivell);
            this.Controls.Add(this.lblDescripcio);
            this.Controls.Add(this.lblCodi);
            this.Controls.Add(this.swtNivell);
            this.Controls.Add(this.swtDescripcio);
            this.Controls.Add(this.swtCodi);
            this.Name = "frmUserCategories";
            this.nomTaula = "UserCategories";
            this.Text = "Categories d'usuari";
            this.Controls.SetChildIndex(this.swtCodi, 0);
            this.Controls.SetChildIndex(this.swtDescripcio, 0);
            this.Controls.SetChildIndex(this.swtNivell, 0);
            this.Controls.SetChildIndex(this.lblCodi, 0);
            this.Controls.SetChildIndex(this.lblDescripcio, 0);
            this.Controls.SetChildIndex(this.lblNivell, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private SWControls.SWTextbox swtCodi;
        private SWControls.SWTextbox swtDescripcio;
        private SWControls.SWTextbox swtNivell;
        private System.Windows.Forms.Label lblCodi;
        private System.Windows.Forms.Label lblDescripcio;
        private System.Windows.Forms.Label lblNivell;
    }
}
