using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemasDeEcaucionesLineales;
using RaicesdePolinomios;
using Matrices_Cofactores;



namespace MetodosNumericos_Equipo4
{
    public partial class MenuPrincipal : Form
    {
        
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Raices_Click(object sender, EventArgs e)
        {
            this.Hide();
            Polinomios frm = new Polinomios(this);  // 👈 le pasas el menú como referencia
            frm.Show();
        }

        private void btnEcuaciones_Click(object sender, EventArgs e)
        {
            
             
        }
    }
}
