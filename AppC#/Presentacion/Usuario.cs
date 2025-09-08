using AppC_.Datos;
using AppC_.Logica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppC_.Presentacion
{
    public partial class Usuario : Form
    {
        public Usuario()
        {
            InitializeComponent();
        }
        int Idusuario;
        private void Usuarios_Click(object sender, EventArgs e)
        {

        }

        private void Usuario_Load(object sender, EventArgs e)
        {
            mostrarUsuarios();
            limpiar();
            btnGuardar.Visible = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            InsertarUsuario();
        }
        private void InsertarUsuario()
        {

            lusuarios parametros = new lusuarios();
            Dusuarios funcion = new Dusuarios();
            parametros.login = txtLogin.Text;
            parametros.password = txtpassword.Text;
            MemoryStream ms = new MemoryStream();
            Icono.Image.Save(ms, Icono.Image.RawFormat);
            parametros.Icono = ms.GetBuffer();

            if (funcion.insertar(parametros) == true)
            {
                mostrarUsuarios();
                limpiar();
            }
        }

        private void mostrarUsuarios()
        {
            DataTable dt = new DataTable();
            Dusuarios funcion = new Dusuarios();
            funcion.mostrarUsuario(ref dt);
            dataGridView1.DataSource = dt;

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Icono_Click(object sender, EventArgs e)
        {
            dlg.InitialDirectory = "";
            dlg.Filter = "Imagenes|*.jpg;*.png";
            dlg.FilterIndex = 2;
            dlg.Title = "Cargador de Imagenes";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                Icono.BackgroundImage = null;
                Icono.Image = new Bitmap(dlg.FileName);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["Eliminar"].Index)
            {
                DialogResult result;
                result = MessageBox.Show("Realmente deseas eliminar el registro?", "Eliminando Registros", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result == DialogResult.OK)
                {
                    EliminarUsuario();
                }
            }
            else
            {
                ObtenerDatos();
            }
        }
        private void EliminarUsuario()
        {
            Idusuario = Convert.ToInt32(dataGridView1.SelectedCells[1].Value);
            lusuarios parametros = new lusuarios();
            Dusuarios funcion = new Dusuarios();
            parametros.idUsuario = Idusuario;
            if (funcion.eliminar_Usuario(parametros) == true)
            {
                mostrarUsuarios();
            }
        }

        private void ObtenerDatos()
        {
            Idusuario = Convert.ToInt32(dataGridView1.SelectedCells[1].Value);
            txtLogin.Text = dataGridView1.SelectedCells[2].Value.ToString();
            txtpassword.Text = dataGridView1.SelectedCells[3].Value.ToString();
            Icono.BackgroundImage = null;
            byte[] b = (Byte[])dataGridView1.SelectedCells[4].Value;
            MemoryStream ms = new MemoryStream(b);
            Icono.BackgroundImage = Image.FromStream(ms);
            btnGuardar.Visible = false;
            btnActualizar.Visible = true;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void limpiar()
        {
            txtpassword.Clear();
            txtLogin.Clear();
            btnGuardar.Visible = true;
            btnActualizar.Visible = false;
            Icono.BackgroundImage = null;

        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            buscarUsuarios();
        }

        private void buscarUsuarios()
        {
            Dusuarios funcion = new Dusuarios();
            DataTable dt = new DataTable();
            funcion.buscar_Usuario(ref dt, txtBusca.Text);
            dataGridView1.DataSource = dt;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            EditarUsuario();
        }
        private void EditarUsuario()
        {
            lusuarios parametros = new lusuarios();
            Dusuarios funcion = new Dusuarios();
            parametros.idUsuario = Idusuario;
            parametros.login = txtLogin.Text;
            parametros.password = txtpassword.Text;
            MemoryStream ms = new MemoryStream();
            Icono.Image.Save(ms, Icono.Image.RawFormat);
            parametros.Icono = ms.GetBuffer();
            if (funcion.editar_Usuario(parametros) == true)
            {
                mostrarUsuarios();
                limpiar();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EliminartTodo();
        }
        private void EliminartTodo()
        {
            Dusuarios funcion = new Dusuarios();
            if (funcion.eliminar_todos()==true)
            {
                mostrarUsuarios();
                limpiar();  
            }

        }
    }
}
