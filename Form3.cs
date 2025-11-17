using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Inventario
{
    public partial class Form3 : Form
    {
        string rutaArchivo = "D:\\cole\\Lab de programacion\\visual\\Inventario\\listaDeFrutas.txt";

        public List<Fruta> frutas = new List<Fruta>();
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string textoBuscado = textBox1.Text.Trim();

            List<Fruta> resultados = BuscarFrutasEnArchivo(textoBuscado);

            listView1.Items.Clear();

            if (resultados.Count == 0)
            {
                MessageBox.Show("No se encontró ninguna fruta con ese nombre.");
                return;
            }

            foreach (Fruta f in resultados)
            {
                ListViewItem item = new ListViewItem(f.Nombre);
                item.SubItems.Add(f.Cantidad.ToString());
                item.SubItems.Add(f.Precio.ToString("0.00"));
                item.SubItems.Add(f.ValorTotal().ToString("0.00"));
                listView1.Items.Add(item);
            }
        }

        private List<Fruta> BuscarFrutasEnArchivo(string nombreBuscado)
        {
            List<Fruta> buscar = new List<Fruta>();


            if (!File.Exists(rutaArchivo))
                return buscar;

            using (StreamReader lector = new StreamReader(rutaArchivo))
            {
                string linea;

                while ((linea = lector.ReadLine()) != null)
                {
                    string[] partes = linea.Split(';');

                    if (partes.Length == 3)
                    {
                        string nombre = partes[0].Trim();
                        int cantidad = int.Parse(partes[1]);
                        double precio = double.Parse(partes[2]);

                        if (nombre.ToLower().Contains(nombreBuscado.ToLower()))
                        {
                            buscar.Add(new Fruta(nombre, cantidad, precio));
                        }
                    }
                }
            }

            return buscar;
        }
        private List<Fruta> LeerFrutas(string ruta)
        {
            List<Fruta> lista = new List<Fruta>();

            if (!File.Exists(ruta))
            {
                File.Create(ruta).Close();
                return lista;
            }

            string[] lineas = File.ReadAllLines(ruta);

            foreach (string linea in lineas)
            {
                if (linea.Trim() == "") continue;

                string[] datos = linea.Split(';');

                string nombre = datos[0];
                int cantidad = int.Parse(datos[1]);
                double precio = double.Parse(datos[2]);

                lista.Add(new Fruta(nombre, cantidad, precio));
            }

            return lista;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            try
            {
                frutas = LeerFrutas(rutaArchivo);
            }
            catch
            {
                TextWriter archivo = new StreamWriter(rutaArchivo);
                archivo.Close();
            }

            CargarLista();
        }
        private void CargarLista()
        {
            listView2.Items.Clear();

            foreach (Fruta f in frutas)
            {
                ListViewItem item = new ListViewItem(f.Nombre);
                item.SubItems.Add(f.Cantidad.ToString());
                item.SubItems.Add(f.Precio.ToString());
                item.SubItems.Add(f.ValorTotal().ToString());
                listView2.Items.Add(item);
            }
        }

        private void ocultar(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            e.Cancel = true;

        }
    }
}
