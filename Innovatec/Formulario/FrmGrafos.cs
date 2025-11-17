using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Innovatec.Clases;

namespace Innovatec.Formulario
{
    public partial class FrmGrafos : Form
    {
        private List<Edificio> edificios = new List<Edificio>();
        public FrmGrafos()
        {
            InitializeComponent();
        }

        private void tbEdificio_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AgregarEdificio();      
                e.SuppressKeyPress = true; 
            }
        }

        private void AgregarEdificio()
        {
            string nombre = tbEdificio.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Ingrese un nombre de edificio.");
                return;
            }

            if (edificios.Any(ed => ed.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Este edificio ya existe.");
                return;
            }

            Edificio nuevo = new Edificio(nombre);
            edificios.Add(nuevo);
            MessageBox.Show("Edificio agregado correctamente.");


            cbEdificioOrigen.Items.Add(nombre);
            cbEdificioDestino.Items.Add(nombre);
            cbOrigen.Items.Add(nombre);
            cbDestino.Items.Add(nombre);

            tbEdificio.Clear();
            tbEdificio.Focus();
        }

        private void btnAbrirNodos_Click(object sender, EventArgs e)
        {
            Form1 nodosform = new Form1();
            nodosform.Show();
            this.Hide();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tbPeso_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AgregarConexion();
                e.SuppressKeyPress = true;
            }
        }
        private void AgregarConexion()
        {
            if (cbEdificioOrigen.SelectedIndex == -1 || cbEdificioDestino.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione ambos edificios.");
                return;
            }

            string origenNombre = cbEdificioOrigen.SelectedItem.ToString();
            string destinoNombre = cbEdificioDestino.SelectedItem.ToString();

            if (origenNombre == destinoNombre)
            {
                MessageBox.Show("No se puede conectar un edificio consigo mismo.");
                return;
            }

            if (!int.TryParse(tbPeso.Text.Trim(), out int peso) || peso <= 0)
            {
                MessageBox.Show("Ingrese un peso válido mayor a 0.");
                return;
            }

            Edificio origen = edificios.First(ed => ed.Nombre == origenNombre);
            Edificio destino = edificios.First(ed => ed.Nombre == destinoNombre);

            // Verificar si ya existe la conexión
            bool existe = origen.Conexiones.Any(c => c.Destino == destino);
            if (existe)
            {
                MessageBox.Show("Ya existe una conexión entre estos edificios.");
                return;
            }

            // Agregar conexión en ambos sentidos (grafo no dirigido)
            origen.Conexiones.Add(new Conexion(destino, peso));
            destino.Conexiones.Add(new Conexion(origen, peso));

            tbPeso.Clear();
            tbPeso.Focus();

            MessageBox.Show($"Conexión agregada: {origen.Nombre} ↔ {destino.Nombre} ({peso})");
        }


        private void btnMostrarConexiones_Click(object sender, EventArgs e)
        {
            lbConexiones.Items.Clear(); // Limpiamos el ListBox antes de mostrar

            foreach (Edificio ed in edificios)
            {
                foreach (Conexion con in ed.Conexiones)
                {
                    // Evitamos duplicar la conexión porque el grafo es no dirigido
                    if (string.Compare(ed.Nombre, con.Destino.Nombre) < 0)
                    {
                        lbConexiones.Items.Add($"{ed.Nombre} ↔ {con.Destino.Nombre} ({con.Peso})");
                    }
                }
            }

            if (lbConexiones.Items.Count == 0)
                lbConexiones.Items.Add("No hay conexiones registradas.");
        }

        private void btnValidarConexiones_Click(object sender, EventArgs e)
        {
            if (edificios.Count == 0)
            {
                MessageBox.Show("No hay edificios registrados.");
                return;
            }

            bool conexo = EsConexo();
            if (conexo)
                MessageBox.Show("El grafo es conexo. Todos los edificios están conectados.");
            else
                MessageBox.Show("El grafo NO es conexo. Hay edificios aislados.");
        }

        private bool EsConexo()
        {
            HashSet<Edificio> visitados = new HashSet<Edificio>();
            Queue<Edificio> cola = new Queue<Edificio>();

            // Empezamos desde el primer edificio
            Edificio inicio = edificios[0];
            cola.Enqueue(inicio);
            visitados.Add(inicio);

            while (cola.Count > 0)
            {
                Edificio actual = cola.Dequeue();

                foreach (Conexion c in actual.Conexiones)
                {
                    if (!visitados.Contains(c.Destino))
                    {
                        visitados.Add(c.Destino);
                        cola.Enqueue(c.Destino);
                    }
                }
            }

            // Si visitamos todos los edificios, es conexo
            return visitados.Count == edificios.Count;
        }

        private void lbRutaCorta_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnRutaCorta_Click(object sender, EventArgs e)
        {
            if (cbOrigen.SelectedItem == null || cbDestino.SelectedItem == null)
            {
                MessageBox.Show("Seleccioná origen y destino, maje.");
                return;
            }

            string origenNombre = cbOrigen.SelectedItem.ToString();
            string destinoNombre = cbDestino.SelectedItem.ToString();

            Edificio origen = edificios.FirstOrDefault(ed => ed.Nombre == origenNombre);
            Edificio destino = edificios.FirstOrDefault(ed => ed.Nombre == destinoNombre);


            if (origen == null || destino == null)
            {
                MessageBox.Show("No se encontró uno de los edificios.");
                return;
            }

            var resultado = Dijkstra(origen, destino);

            if (resultado == null)
            {
                MessageBox.Show("No hay ruta entre esos edificios.");
                return;
            }

            MessageBox.Show($"Ruta: {string.Join(" -> ", resultado.Item1)}\n" +
                            $"Distancia total: {resultado.Item2} m");
        }

        private Tuple<List<string>, int> Dijkstra(Edificio origen, Edificio destino)
        {
            // Diccionario de distancias
            var distancias = new Dictionary<Edificio, int>();

            // Diccionario para reconstruir el camino
            var previo = new Dictionary<Edificio, Edificio>();

            // Lista de nodos sin visitar
            var sinVisitar = new List<Edificio>(edificios);

            // Inicializar todas las distancias en infinito
            foreach (var edificio in edificios)
                distancias[edificio] = int.MaxValue;

            // Distancia inicial = 0
            distancias[origen] = 0;

            // Algoritmo
            while (sinVisitar.Count > 0)
            {
                // Elegimos el edificio con la menor distancia
                var actual = sinVisitar.OrderBy(ed => distancias[ed]).First();
                sinVisitar.Remove(actual);

                if (actual == destino)
                    break;

                // Recorrer conexiones
                foreach (var conexion in actual.Conexiones)
                {
                    int nuevaDist = distancias[actual] + conexion.Peso;

                    // Si la nueva distancia es menor, la actualizamos
                    if (nuevaDist < distancias[conexion.Destino])
                    {
                        distancias[conexion.Destino] = nuevaDist;
                        previo[conexion.Destino] = actual;
                    }
                }
            }

            // Si no hay camino
            if (!previo.ContainsKey(destino) && origen != destino)
                return null;

            // Reconstrucción de ruta
            List<string> ruta = new List<string>();
            Edificio temp = destino;

            while (temp != origen)
            {
                ruta.Add(temp.Nombre);
                temp = previo[temp];
            }

            ruta.Add(origen.Nombre);
            ruta.Reverse();

            return Tuple.Create(ruta, distancias[destino]);
        }



    }
}
