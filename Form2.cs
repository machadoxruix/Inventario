using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventario
{
        
        public partial class Form2 : Form
        {
        string rutaArchivo = "D:\\cole\\Lab de programacion\\visual\\Inventario\\listaDeFrutas.txt";
        public List<Fruta> frutas = new List<Fruta>();

        private Form1 formPrincipal;

        public Form2(Form1 principal)
        {
            InitializeComponent();
            formPrincipal = principal;
        }

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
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

        private void GuardarFrutas()
        {
            TextWriter archivo = new StreamWriter(rutaArchivo, false);

            foreach (Fruta f in frutas)
            {
                archivo.WriteLine(f.Nombre + ";" + f.Cantidad + ";" + f.Precio);
            }

            archivo.Close();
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

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = textBox2.Text;
            int cantidad = int.Parse(textBox3.Text);
            double precio = double.Parse(textBox4.Text);

            frutas.Add(new Fruta(nombre, cantidad, precio));

            GuardarFrutas();
            CargarLista();

            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
        }


        private void ocultar(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            e.Cancel = true;

        }
    }
}
