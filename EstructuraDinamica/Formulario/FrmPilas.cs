using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EstructuraDinamica.Formulario
{
    public partial class FrmPila : Form
    {
        Stack<int> pila = new Stack<int>(); //Creacion de la pila
        public FrmPila()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int elemento = int.Parse(tbNumero.Text);
            pila.Push(elemento); //Agregar elemento a la pila

            lblPila.Text = MostrarElementos();
            tbNumero.Clear();
            tbNumero.Focus();
        }

        private string MostrarElementos()
        {
            string msn = "";

            foreach (int i in pila)
            {
                msn += " " + i.ToString() + "|";
            }

            return msn;
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (pila.Count > 0)
            {
                int elemento = pila.Pop(); //Quitar elemento de la pila
                MessageBox.Show("Elemento " + elemento + " eliminado");
                lblPila.Text = MostrarElementos();
            }
            else
            {
                MessageBox.Show("No hay mas numeros que mostrar insecto", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMostrarUltimo_Click(object sender, EventArgs e)
        {
            if (pila.Count > 0)
            {
                int elemento = pila.Peek(); // Ultimo elemento superior sin quitarlo
                MessageBox.Show("El último elemento agregado es: " + elemento, "Elemento superior", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("La pila está vacía.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
