using System;
using System.Drawing;
using System.Windows.Forms;

namespace PracticaDelForm
{
    public partial class Form1 : Form
    {
        private int puntaje = 0;
        private Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            ConfigurarEventos();
        }

        private void ConfigurarEventos()
        {
            this.btnJugar.Click += new EventHandler(BtnJugar_Click);
        }

        private void BtnJugar_Click(object sender, EventArgs e)
        {
            // Aumentar puntaje
            puntaje++;
            lblPuntaje.Text = "Puntaje: " + puntaje;

            // Mover el botón a una posición aleatoria
            int maxX = this.ClientSize.Width - btnJugar.Width;
            int maxY = this.ClientSize.Height - btnJugar.Height;

            if (maxX > 0 && maxY > 40)
            {
                btnJugar.Location = new Point(
                    rnd.Next(0, maxX),
                    rnd.Next(40, maxY)
                );
            }

            // Cambiar color del fondo
            this.BackColor = Color.FromArgb(
                rnd.Next(150, 256),
                rnd.Next(150, 256),
                rnd.Next(150, 256)
            );

            // Si llega a 10 puntos, mostrar mensaje
            if (puntaje == 10)
            {
                MessageBox.Show("¡Excelentes reflejos! Llegaste a 10 puntos 👏", "Ganaste");
                puntaje = 0;
                lblPuntaje.Text = "Puntaje: 0";
            }
        }
    }
}