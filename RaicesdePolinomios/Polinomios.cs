using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Regula_falsi;
//using NewRapshon;
using BISECCION;

namespace RaicesdePolinomios
{
    public partial class Polinomios : Form
    {
        private Form _formAnterior;

        public Polinomios(Form formAnterior)
        {
            InitializeComponent();
            _formAnterior = formAnterior;
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();            // Cierra este formulario
            _formAnterior.Show();
        }
        public Polinomios()
        {
            InitializeComponent();
        }

        private void btnFalsi_Click(object sender, EventArgs e)
        {
            this.Hide();
            RegulaFalsi RegulaFalsiForm = new RegulaFalsi(this);
            RegulaFalsiForm.Show();
        }

        private void btnBiseccion_Click(object sender, EventArgs e)
        {
            this.Hide();
            Biseccion BiseccionForm = new Biseccion(this);
            BiseccionForm.Show();

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
