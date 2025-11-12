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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace fazerprogs
{
    public partial class Form2 : MetroFramework.Forms.MetroForm
    {
        BASE database = new BASE();
        public Form2()
        {
            InitializeComponent();
        }


        private void Form2_Load(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView1);
            dataGridView1.ClearSelection();

        }

        private void CreateColumns()
        {
            dataGridView1.Columns.Add("ID", "ID");
            this.dataGridView1.Columns["ID"].Visible = false;
            dataGridView1.Columns.Add("Запчасть", "Запчасть");
           


        }
        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1));
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select ID,Запчасть from Учет_списанных_запчастей";

            SqlCommand command = new SqlCommand(queryString, database.GetConnection());

            database.openConnection();

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            database.openConnection();


            
            var zp = textBox_zapcahst.Text;
            if (string.IsNullOrEmpty(zp))
            {
                MessageBox.Show("Введите запчасть", "Ошибка!");
                return;
            }
           
            else
            {
                var addQuery = $"insert into Учет_списанных_запчастей (Запчасть) values ('{zp}')";
                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("Запчасть добавлена", "Успех!");

                database.closeConnection();
                RefreshDataGrid(dataGridView1);
                dataGridView1.ClearSelection();
            }
        }
        private int CellId()
        {
            int id = 0;

            if (dataGridView1.SelectedCells.Count > 0)
            {
                int selectedrowindex = dataGridView1.SelectedCells[0].RowIndex;
                DataGridViewRow selectedRow = dataGridView1.Rows[selectedrowindex];
                id = Convert.ToInt32(selectedRow.Cells["ID"].Value);
            }
            return id;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (CellId() < 1)
            {

                MessageBox.Show("Выберите запчасть, которую нужно удалить!", "Ошибка!");
                return;
            }


            string querystring = $"delete from Учет_списанных_запчастей where ID = '{CellId()}'";
            SqlCommand command = new SqlCommand(querystring, database.GetConnection());
            database.openConnection();
            command.ExecuteNonQuery();
            RefreshDataGrid(dataGridView1);

            MessageBox.Show("Запчасть списанна", "Успешно!");
            
            dataGridView1.ClearSelection();
            return;
        }
        private void Search(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string searchString = $"select * from Учет_списанных_запчастей where concat(ID,Запчасть) like '%" + textBox1.Text + "%' ";

            SqlCommand com = new SqlCommand(searchString, database.GetConnection());

            database.openConnection();

            SqlDataReader read = com.ExecuteReader();

            while (read.Read())
            {
                ReadSingleRow(dgw, read);

            }

            read.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Search(dataGridView1);
            dataGridView1.ClearSelection();
        }
    }
}
