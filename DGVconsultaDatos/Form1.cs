using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DGVconsultaDatos
{
    public partial class Form1 : Form
    {
        string conexionBD = "Server= localhost, Port = 3306; Database = formulario; Uid=root;Pwd=root;";
        public Form1()
        {
            InitializeComponent();

            if (btnbuscar != null)
            {
                btnbuscar.Click += btnbuscar_Click;
            }
            CargarRegistrosEnGrind();

            ChecarDatagrid();
        }
        private DataTable ObtenerRegistros(string filtro = null)
        {
            string sql;
            if (string.IsNullOrEmpty(filtro))
            {
                sql = @"SELECT id, nombre, apellidos, edad, estatura, telefono, genero FROM registro ORDER BY id DESC;";
            }
            else
            {
                sql = @"SELECT id, nombre, apellidos, edad, estatura, telefono, genero FROM registro WHERE nombre LIKE @filtro or apellidos LIKE @filtro or telefono LIKE @filtro ORDER BY id DESC";
            }
            using (MySqlConnection connetion = new MySqlConnection(conexionBD))
            using (MySqlCommand cmd = new MySqlCommand(sql, connetion))
            {
                if (!string.IsNullOrEmpty(filtro))
                {
                    cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                }
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }


        private void CargarRegistrosEnGrind()
        {
            try
            {
                DataTable dt = ObtenerRegistros();//sin filtro para cargar todos
                dgvConsulta.DataSource = null;
                dgvConsulta.DataSource = dt;

                if (dgvConsulta.Columns.Contains("id"))
                {
                    dgvConsulta.Columns["id"].Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ChecarDatagrid()
        {
            if (dgvConsulta == null)
            {
                dgvConsulta = new DataGridView();
                dgvConsulta.Name = "dgvConsulata";
                dgvConsulta.Dock = DockStyle.Fill;//llenar todo el espacio disponible
                dgvConsulta.ReadOnly = true;
                dgvConsulta.AllowUserToAddRows = false;
                dgvConsulta.AllowUserToDeleteRows = false;
                dgvConsulta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                this.Controls.Add(dgvConsulta);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnbuscar_Click(object sender, EventArgs e)
        {
            string filtro = tbxparemetro.Text.Trim();
            try
            {
                DataTable resultados = ObtenerRegistros(filtro); //usar el metodo con filtro opcional

                dgvConsulta.DataSource = null;
                dgvConsulta.DataSource = resultados;
                if (resultados.Rows.Count == 0)
                {
                    MessageBox.Show("No se encontraron registros con ese criterio.", "sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la busqueda: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
