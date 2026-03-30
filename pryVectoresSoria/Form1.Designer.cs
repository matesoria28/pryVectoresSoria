namespace pryVectoresSoria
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
            this.gbCargarDatos = new System.Windows.Forms.GroupBox();
            this.gbListadoDatos = new System.Windows.Forms.GroupBox();
            this.lblMeses = new System.Windows.Forms.Label();
            this.lblImporte = new System.Windows.Forms.Label();
            this.txtImporte = new System.Windows.Forms.TextBox();
            this.cmbMeses = new System.Windows.Forms.ComboBox();
            this.btnListarConFor = new System.Windows.Forms.Button();
            this.btnListarConWhile = new System.Windows.Forms.Button();
            this.bntCargar = new System.Windows.Forms.Button();
            this.dgbListadoDatos = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbCargarDatos.SuspendLayout();
            this.gbListadoDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgbListadoDatos)).BeginInit();
            this.SuspendLayout();
            // 
            // gbCargarDatos
            // 
            this.gbCargarDatos.Controls.Add(this.bntCargar);
            this.gbCargarDatos.Controls.Add(this.cmbMeses);
            this.gbCargarDatos.Controls.Add(this.txtImporte);
            this.gbCargarDatos.Controls.Add(this.lblImporte);
            this.gbCargarDatos.Controls.Add(this.lblMeses);
            this.gbCargarDatos.Location = new System.Drawing.Point(12, 12);
            this.gbCargarDatos.Name = "gbCargarDatos";
            this.gbCargarDatos.Size = new System.Drawing.Size(492, 200);
            this.gbCargarDatos.TabIndex = 0;
            this.gbCargarDatos.TabStop = false;
            this.gbCargarDatos.Text = "carga de datos";
            // 
            // gbListadoDatos
            // 
            this.gbListadoDatos.Controls.Add(this.dgbListadoDatos);
            this.gbListadoDatos.Controls.Add(this.btnListarConWhile);
            this.gbListadoDatos.Controls.Add(this.btnListarConFor);
            this.gbListadoDatos.Location = new System.Drawing.Point(12, 243);
            this.gbListadoDatos.Name = "gbListadoDatos";
            this.gbListadoDatos.Size = new System.Drawing.Size(492, 195);
            this.gbListadoDatos.TabIndex = 1;
            this.gbListadoDatos.TabStop = false;
            this.gbListadoDatos.Text = "listado de datos";
            // 
            // lblMeses
            // 
            this.lblMeses.AutoSize = true;
            this.lblMeses.Location = new System.Drawing.Point(22, 50);
            this.lblMeses.Name = "lblMeses";
            this.lblMeses.Size = new System.Drawing.Size(41, 13);
            this.lblMeses.TabIndex = 0;
            this.lblMeses.Text = "Meses:";
            // 
            // lblImporte
            // 
            this.lblImporte.AutoSize = true;
            this.lblImporte.Location = new System.Drawing.Point(22, 93);
            this.lblImporte.Name = "lblImporte";
            this.lblImporte.Size = new System.Drawing.Size(45, 13);
            this.lblImporte.TabIndex = 1;
            this.lblImporte.Text = "Importe:";
            // 
            // txtImporte
            // 
            this.txtImporte.Location = new System.Drawing.Point(188, 86);
            this.txtImporte.Name = "txtImporte";
            this.txtImporte.Size = new System.Drawing.Size(239, 20);
            this.txtImporte.TabIndex = 2;
            // 
            // cmbMeses
            // 
            this.cmbMeses.FormattingEnabled = true;
            this.cmbMeses.Location = new System.Drawing.Point(188, 42);
            this.cmbMeses.Name = "cmbMeses";
            this.cmbMeses.Size = new System.Drawing.Size(239, 21);
            this.cmbMeses.TabIndex = 3;
            // 
            // btnListarConFor
            // 
            this.btnListarConFor.Location = new System.Drawing.Point(25, 166);
            this.btnListarConFor.Name = "btnListarConFor";
            this.btnListarConFor.Size = new System.Drawing.Size(192, 23);
            this.btnListarConFor.TabIndex = 0;
            this.btnListarConFor.Text = "Listar con for";
            this.btnListarConFor.UseVisualStyleBackColor = true;
            this.btnListarConFor.Click += new System.EventHandler(this.btnListarConFor_Click);
            // 
            // btnListarConWhile
            // 
            this.btnListarConWhile.Location = new System.Drawing.Point(236, 166);
            this.btnListarConWhile.Name = "btnListarConWhile";
            this.btnListarConWhile.Size = new System.Drawing.Size(191, 23);
            this.btnListarConWhile.TabIndex = 1;
            this.btnListarConWhile.Text = "listar con while";
            this.btnListarConWhile.UseVisualStyleBackColor = true;
            this.btnListarConWhile.Click += new System.EventHandler(this.btnListarConWhile_Click);
            // 
            // bntCargar
            // 
            this.bntCargar.Location = new System.Drawing.Point(236, 147);
            this.bntCargar.Name = "bntCargar";
            this.bntCargar.Size = new System.Drawing.Size(191, 23);
            this.bntCargar.TabIndex = 4;
            this.bntCargar.Text = "Cargar";
            this.bntCargar.UseVisualStyleBackColor = true;
            this.bntCargar.Click += new System.EventHandler(this.bntCargar_Click);
            // 
            // dgbListadoDatos
            // 
            this.dgbListadoDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgbListadoDatos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dgbListadoDatos.Location = new System.Drawing.Point(25, 19);
            this.dgbListadoDatos.Name = "dgbListadoDatos";
            this.dgbListadoDatos.Size = new System.Drawing.Size(402, 141);
            this.dgbListadoDatos.TabIndex = 2;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Meses";
            this.Column1.Name = "Column1";
            this.Column1.Width = 170;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Importe";
            this.Column2.Name = "Column2";
            this.Column2.Width = 170;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(516, 450);
            this.Controls.Add(this.gbListadoDatos);
            this.Controls.Add(this.gbCargarDatos);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "vector tipo caracter";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbCargarDatos.ResumeLayout(false);
            this.gbCargarDatos.PerformLayout();
            this.gbListadoDatos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgbListadoDatos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbCargarDatos;
        private System.Windows.Forms.Button bntCargar;
        private System.Windows.Forms.ComboBox cmbMeses;
        private System.Windows.Forms.TextBox txtImporte;
        private System.Windows.Forms.Label lblImporte;
        private System.Windows.Forms.Label lblMeses;
        private System.Windows.Forms.GroupBox gbListadoDatos;
        private System.Windows.Forms.DataGridView dgbListadoDatos;
        private System.Windows.Forms.Button btnListarConWhile;
        private System.Windows.Forms.Button btnListarConFor;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
    }
}

