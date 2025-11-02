namespace RaicesdePolinomios
{
    partial class Polinomios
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnSecante = new System.Windows.Forms.Button();
            this.btnNewton = new System.Windows.Forms.Button();
            this.btnFalsi = new System.Windows.Forms.Button();
            this.btnBiseccion = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnBack);
            this.panel2.Controls.Add(this.btnSecante);
            this.panel2.Controls.Add(this.btnNewton);
            this.panel2.Controls.Add(this.btnFalsi);
            this.panel2.Controls.Add(this.btnBiseccion);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(800, 450);
            this.panel2.TabIndex = 3;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // btnSecante
            // 
            this.btnSecante.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSecante.BackColor = System.Drawing.Color.CadetBlue;
            this.btnSecante.Font = new System.Drawing.Font("Franklin Gothic Demi", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSecante.Location = new System.Drawing.Point(462, 253);
            this.btnSecante.Name = "btnSecante";
            this.btnSecante.Size = new System.Drawing.Size(258, 107);
            this.btnSecante.TabIndex = 5;
            this.btnSecante.Text = "Método de la secante";
            this.btnSecante.UseVisualStyleBackColor = false;
            // 
            // btnNewton
            // 
            this.btnNewton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnNewton.BackColor = System.Drawing.Color.CadetBlue;
            this.btnNewton.Font = new System.Drawing.Font("Franklin Gothic Demi", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewton.Location = new System.Drawing.Point(85, 253);
            this.btnNewton.Name = "btnNewton";
            this.btnNewton.Size = new System.Drawing.Size(258, 107);
            this.btnNewton.TabIndex = 4;
            this.btnNewton.Text = "Método de Newton-Rapshon";
            this.btnNewton.UseVisualStyleBackColor = false;
            // 
            // btnFalsi
            // 
            this.btnFalsi.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnFalsi.BackColor = System.Drawing.Color.CadetBlue;
            this.btnFalsi.Font = new System.Drawing.Font("Franklin Gothic Demi", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFalsi.Location = new System.Drawing.Point(462, 103);
            this.btnFalsi.Name = "btnFalsi";
            this.btnFalsi.Size = new System.Drawing.Size(258, 106);
            this.btnFalsi.TabIndex = 3;
            this.btnFalsi.Text = "Método de Regula-Falsi";
            this.btnFalsi.UseVisualStyleBackColor = false;
            this.btnFalsi.Click += new System.EventHandler(this.btnFalsi_Click);
            // 
            // btnBiseccion
            // 
            this.btnBiseccion.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnBiseccion.BackColor = System.Drawing.Color.CadetBlue;
            this.btnBiseccion.Font = new System.Drawing.Font("Franklin Gothic Demi", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBiseccion.Location = new System.Drawing.Point(85, 103);
            this.btnBiseccion.Name = "btnBiseccion";
            this.btnBiseccion.Size = new System.Drawing.Size(258, 106);
            this.btnBiseccion.TabIndex = 2;
            this.btnBiseccion.Text = "Método de Biseccion";
            this.btnBiseccion.UseVisualStyleBackColor = false;
            this.btnBiseccion.Click += new System.EventHandler(this.btnBiseccion_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.label4);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(800, 86);
            this.panel3.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Franklin Gothic Demi", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.Control;
            this.label4.Location = new System.Drawing.Point(250, 27);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(331, 38);
            this.label4.TabIndex = 6;
            this.label4.Text = "Raices de Polinomios";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("MS UI Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnBack.Location = new System.Drawing.Point(24, 392);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(47, 46);
            this.btnBack.TabIndex = 12;
            this.btnBack.Text = "<";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // Polinomios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(36)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel2);
            this.Name = "Polinomios";
            this.Text = "Form1";
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnSecante;
        private System.Windows.Forms.Button btnNewton;
        private System.Windows.Forms.Button btnFalsi;
        private System.Windows.Forms.Button btnBiseccion;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnBack;
    }
}

