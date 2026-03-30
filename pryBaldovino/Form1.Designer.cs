namespace pryBaldovino
{
    partial class Form1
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
            this.gprCarga = new System.Windows.Forms.GroupBox();
            this.lblMes = new System.Windows.Forms.Label();
            this.lblImporte = new System.Windows.Forms.Label();
            this.cboMes = new System.Windows.Forms.ComboBox();
            this.txtImporte = new System.Windows.Forms.TextBox();
            this.btnCargar = new System.Windows.Forms.Button();
            this.gprListado = new System.Windows.Forms.GroupBox();
            this.btnFor = new System.Windows.Forms.Button();
            this.btnWhile = new System.Windows.Forms.Button();
            this.gprCarga.SuspendLayout();
            this.gprListado.SuspendLayout();
            this.SuspendLayout();
            // 
            // gprCarga
            // 
            this.gprCarga.Controls.Add(this.btnCargar);
            this.gprCarga.Controls.Add(this.txtImporte);
            this.gprCarga.Controls.Add(this.cboMes);
            this.gprCarga.Controls.Add(this.lblImporte);
            this.gprCarga.Controls.Add(this.lblMes);
            this.gprCarga.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gprCarga.Location = new System.Drawing.Point(36, 29);
            this.gprCarga.Name = "gprCarga";
            this.gprCarga.Size = new System.Drawing.Size(300, 178);
            this.gprCarga.TabIndex = 0;
            this.gprCarga.TabStop = false;
            this.gprCarga.Text = "Carga de datos ";
            // 
            // lblMes
            // 
            this.lblMes.AutoSize = true;
            this.lblMes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMes.Location = new System.Drawing.Point(38, 44);
            this.lblMes.Name = "lblMes";
            this.lblMes.Size = new System.Drawing.Size(33, 16);
            this.lblMes.TabIndex = 0;
            this.lblMes.Text = "Mes";
            // 
            // lblImporte
            // 
            this.lblImporte.AutoSize = true;
            this.lblImporte.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte.Location = new System.Drawing.Point(38, 84);
            this.lblImporte.Name = "lblImporte";
            this.lblImporte.Size = new System.Drawing.Size(52, 16);
            this.lblImporte.TabIndex = 1;
            this.lblImporte.Text = "Importe";
            // 
            // cboMes
            // 
            this.cboMes.FormattingEnabled = true;
            this.cboMes.Location = new System.Drawing.Point(113, 41);
            this.cboMes.Name = "cboMes";
            this.cboMes.Size = new System.Drawing.Size(141, 24);
            this.cboMes.TabIndex = 2;
            // 
            // txtImporte
            // 
            this.txtImporte.Location = new System.Drawing.Point(113, 78);
            this.txtImporte.Name = "txtImporte";
            this.txtImporte.Size = new System.Drawing.Size(141, 22);
            this.txtImporte.TabIndex = 3;
            // 
            // btnCargar
            // 
            this.btnCargar.Location = new System.Drawing.Point(113, 123);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(141, 27);
            this.btnCargar.TabIndex = 4;
            this.btnCargar.Text = "Cargar";
            this.btnCargar.UseVisualStyleBackColor = true;
            // 
            // gprListado
            // 
            this.gprListado.Controls.Add(this.btnWhile);
            this.gprListado.Controls.Add(this.btnFor);
            this.gprListado.Location = new System.Drawing.Point(36, 239);
            this.gprListado.Name = "gprListado";
            this.gprListado.Size = new System.Drawing.Size(300, 250);
            this.gprListado.TabIndex = 1;
            this.gprListado.TabStop = false;
            this.gprListado.Text = "Listado de datos";
            // 
            // btnFor
            // 
            this.btnFor.Location = new System.Drawing.Point(19, 203);
            this.btnFor.Name = "btnFor";
            this.btnFor.Size = new System.Drawing.Size(118, 32);
            this.btnFor.TabIndex = 0;
            this.btnFor.Text = "Listar con For ";
            this.btnFor.UseVisualStyleBackColor = true;
            // 
            // btnWhile
            // 
            this.btnWhile.Location = new System.Drawing.Point(162, 203);
            this.btnWhile.Name = "btnWhile";
            this.btnWhile.Size = new System.Drawing.Size(118, 32);
            this.btnWhile.TabIndex = 1;
            this.btnWhile.Text = "Listar con While";
            this.btnWhile.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(378, 501);
            this.Controls.Add(this.gprListado);
            this.Controls.Add(this.gprCarga);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gprCarga.ResumeLayout(false);
            this.gprCarga.PerformLayout();
            this.gprListado.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gprCarga;
        private System.Windows.Forms.Label lblMes;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.TextBox txtImporte;
        private System.Windows.Forms.ComboBox cboMes;
        private System.Windows.Forms.Label lblImporte;
        private System.Windows.Forms.GroupBox gprListado;
        private System.Windows.Forms.Button btnWhile;
        private System.Windows.Forms.Button btnFor;
    }
}

