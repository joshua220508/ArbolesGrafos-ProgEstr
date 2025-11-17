using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Innovatec.Formulario;

namespace Innovatec
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
            tvParque.Nodes.Add("Innovatec");
            tvParque.SelectedNode = tvParque.Nodes[0];
        }

        //Agregar Nodo con Enter 
        private void tbSitio_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AgregarNodo();
                e.SuppressKeyPress = true;   // Evita que suene
            }
        }

        private void AgregarNodo()
        {
            string texto = tbSitio.Text.Trim();

            if (string.IsNullOrEmpty(texto))
            {
                MessageBox.Show("Ingrese un nombre para el nodo.");
                return;
            }

            if (tvParque.SelectedNode != null)
            {
                tvParque.SelectedNode.Nodes.Add(texto);
            }
            else
            {
                tvParque.Nodes.Add(texto);
            }

            tbSitio.Clear();
            tbSitio.Focus();
        }




        //Eliminar con ContextMenuStrip

        private void cmsEliminar_Click(object sender, EventArgs e)
        {
            if (tvParque.SelectedNode.Level == 0)
            {
                MessageBox.Show("No se puede eliminar el nodo raíz.");
                return;
            }

            if (tvParque.SelectedNode != null)
            {
                tvParque.Nodes.Remove(tvParque.SelectedNode);
            }

            tbSitio.Clear();
            tbSitio.Focus();
        }

        //Boton para contar Nodos
        private void btnContar_Click_1(object sender, EventArgs e)
        {
            if (tvParque.Nodes.Count == 0) return;

            int total = ContarNodos(tvParque.Nodes[0]);

            MessageBox.Show("Total de nodos: " + total);
        }

        private int ContarNodos(TreeNode nodo)
        {
            if (nodo == null) return 0;

            int total = 1;

            foreach (TreeNode hijo in nodo.Nodes)
            {
                total += ContarNodos(hijo);
            }

            return total;
        }


        //Boton de Nivel
        private void btnNivel_Click_1(object sender, EventArgs e)
        {
            lbRecorrido.Items.Clear();

            if (tvParque.Nodes.Count == 0) return;

            foreach (TreeNode raiz in tvParque.Nodes)
            {
                MostrarNivel(raiz, 0); // Empezamos desde el nivel 0
            }
        }

        private void MostrarNivel(TreeNode nodo, int nivel)
        {
            if (nodo == null) return;

            // Sangría para mostrar jerarquía
            string sangria = new string(' ', nivel * 4); // 4 espacios por nivel
            string simbolo = nivel == 0 ? "- " : "+- ";

            lbRecorrido.Items.Add($"{sangria}{simbolo}{nodo.Text} - Nivel {nivel}");

            // Recursión: recorrer hijos
            foreach (TreeNode hijo in nodo.Nodes)
            {
                MostrarNivel(hijo, nivel + 1);
            }
        }


        //Buscador / Resaltar Nodos

        private void ResaltarNodos(TreeNodeCollection nodos, string texto)
        {
            foreach (TreeNode nodo in nodos)
            {
                // Restaurar color original
                nodo.BackColor = Color.White;
                nodo.ForeColor = Color.Black;

                if (nodo.Text.ToLower().Contains(texto) && texto != "")
                {
                    nodo.BackColor = Color.Yellow; // Resalta coincidencia
                }

                // Recursión
                ResaltarNodos(nodo.Nodes, texto);

            }
        }

        private void tbBuscar_TextChanged(object sender, EventArgs e)
        {
            string texto = tbBuscar.Text.Trim().ToLower();
            ResaltarNodos(tvParque.Nodes, texto);

        }


        //Ordenar PreOrden
        private void btnPreOrden_Click(object sender, EventArgs e)
        {
            lbRecorrido.Items.Clear();
            if (tvParque.Nodes.Count == 0) return;

            RecorrerPreOrden(tvParque.Nodes[0]);

        }

        private void RecorrerPreOrden(TreeNode nodo)
        {
            if (nodo == null) return;

            lbRecorrido.Items.Add(nodo.Text); // Primero el nodo padre

            foreach (TreeNode hijo in nodo.Nodes)
            {
                RecorrerPreOrden(hijo);         // Luego los hijos
            }
        }

        //Ordenar PostOrden
        private void btnPostOrden_Click(object sender, EventArgs e)
        {
            lbRecorrido.Items.Clear();
            if (tvParque.Nodes.Count == 0) return;

            RecorrerPostOrden(tvParque.Nodes[0], 0);
        }

        private void RecorrerPostOrden(TreeNode nodo, int nivel)
        {
            if (nodo == null) return;

            // Primero recorremos todos los hijos
            foreach (TreeNode hijo in nodo.Nodes)
            {
                RecorrerPostOrden(hijo, nivel + 1);
            }

            // Después agregamos el nodo padre
            lbRecorrido.Items.Add(nodo.Text);
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void grafosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btnAbrirGrafos_Click(object sender, EventArgs e)
        {
            
            FrmGrafos grafoForm = new FrmGrafos();
            grafoForm.Show();
            this.Hide();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }





}

