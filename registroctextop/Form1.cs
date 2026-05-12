using registroctextop.clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace registroctextop
{
    /// <summary>
    /// GUTIERREZ RUIZ EVELYN PAMELA 12/05/2026
    /// Esta clase representa el formulario principal de la aplicación de registro de productos.
    /// Permite cargar, mostrar, agregar, eliminar y modificar productos, así como guardar los cambios en un archivo de texto al salir.
    /// </summary>//
    public partial class Form1 : Form
    {
        List<Productocs> listproduct = new List<Productocs>();
        string rutaArchivo = "productos.txt";
        public Form1()
        {
            InitializeComponent();
            cargarArchivo();
            InicializarDataGridView();
        }

       

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cargarArchivo()
        {
            if (File.Exists(rutaArchivo))
            {
                string[] lineas = File.ReadAllLines(rutaArchivo);

                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split(',');

                    Productocs p = new Productocs(
                        int.Parse(datos[0]),
                        datos[1],
                        double.Parse(datos[2])
                    );

                    listproduct.Add(p);
                }
            }
        }

        private void InicializarDataGridView()
        {
            bindingSource1.DataSource = listproduct;
            dgvRegistros.DataSource = bindingSource1;

            dgvRegistros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRegistros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRegistros.MultiSelect = false;
            dgvRegistros.ReadOnly = true;

            dgvRegistros.Columns["Id"].HeaderText = "ID";
            dgvRegistros.Columns["Nombre"].HeaderText = "Nombre";
            dgvRegistros.Columns["Precio"].HeaderText = "Precio";
        }



        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int nuevoId = 1;
            if (listproduct.Count > 0)
            {
                nuevoId = listproduct.Max(x => x.Id) + 1;
            }

            Productocs nuevo = new Productocs(
                nuevoId,
                "Laptop",
                33000
                );
            listproduct.Add(nuevo);
            bindingSource1.ResetBindings(false);
            MessageBox.Show("Producto agregado correctamente");

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvRegistros.CurrentRow != null)
            {
                Productocs datosElim = (Productocs)dgvRegistros.CurrentRow.DataBoundItem;

                DialogResult respuesta = MessageBox.Show(
                    "¿Desea eliminar el Producto?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (respuesta == DialogResult.Yes)
                {
                    listproduct.Remove(datosElim);

                    bindingSource1.ResetBindings(false);

                    MessageBox.Show("Producto eliminado");
                }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (listproduct.Count > 0)
            {
                Random r = new Random();

                int posicion = r.Next(listproduct.Count);
                Productocs datosModif = listproduct[posicion];

                datosModif.Nombre = "Mouse";
                datosModif.Precio = 333;

                bindingSource1.ResetBindings(false);

                MessageBox.Show("Producto modificado");
            }
        }

        private void GuardarArchivo()
        {
            StreamWriter sw = new StreamWriter(rutaArchivo, false);

            foreach (Productocs p in listproduct)
            {
                sw.WriteLine(
                    p.Id + "," +
                    p.Nombre + "," +
                    p.Precio
                );
            }

            sw.Close();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            GuardarArchivo();
            DialogResult respuesta = MessageBox.Show(
                "Archivo guardado correctamente. ¿Deseas salir?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}