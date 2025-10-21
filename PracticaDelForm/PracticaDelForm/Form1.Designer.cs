namespace PracticaDelForm
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnJugar;
        private System.Windows.Forms.Label lblPuntaje;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnJugar = new System.Windows.Forms.Button();
            this.lblPuntaje = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnJugar
            // 
            this.btnJugar.BackColor = System.Drawing.Color.OrangeRed;
            this.btnJugar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJugar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnJugar.ForeColor = System.Drawing.Color.White;
            this.btnJugar.Location = new System.Drawing.Point(300, 200);
            this.btnJugar.Name = "btnJugar";
            this.btnJugar.Size = new System.Drawing.Size(120, 50);
            this.btnJugar.TabIndex = 0;
            this.btnJugar.Text = "¡Atrápame!";
            this.btnJugar.UseVisualStyleBackColor = false;
            // 
            // lblPuntaje
            // 
            this.lblPuntaje.AutoSize = true;
            this.lblPuntaje.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPuntaje.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblPuntaje.Location = new System.Drawing.Point(10, 10);
            this.lblPuntaje.Name = "lblPuntaje";
            this.lblPuntaje.Size = new System.Drawing.Size(118, 30);
            this.lblPuntaje.TabIndex = 1;
            this.lblPuntaje.Text = "Puntaje: 0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.lblPuntaje);
            this.Controls.Add(this.btnJugar);
            this.DoubleBuffered = true;
            this.Name = "Form1";
            this.Text = "🎯 Atrapa el botón!";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}