using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fazerprogs
{
    enum RowState
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }
    public partial class Form1 : MetroFramework.Forms.MetroForm
    {
        BASE database = new BASE();
        private WordExporter wordExporter;
        
        int SelectedRow;
        public Form1()
        {
            wordExporter = new WordExporter();
            
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
           
    
            CreateColumns();
            RefreshDataGrid(dataGridView1);
            dataGridView1.ClearSelection();
            Z();

        }

        private void CreateColumns()
        {
            dataGridView1.Columns.Add("ID", "ID");
            this.dataGridView1.Columns["ID"].Visible = false;
            dataGridView1.Columns.Add("Дата", "Дата").ToString("dd-MM-yyyy");
            dataGridView1.Columns.Add("ФИО", "ФИО");
            dataGridView1.Columns.Add("Пробег", "Пробег");
            dataGridView1.Columns.Add("Марка_Машины", "Марка авто");
            dataGridView1.Columns.Add("Описание_Ремонта", "Описание Ремонта");
            dataGridView1.Columns.Add("Фирма_Запчастей", "Фирма Запчастей");
            



        }
        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0),record.GetDateTime(1), record.GetString(2), record.GetDecimal(3), record.GetString(4), record.GetString(5), record.GetString(6));
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select ID,Дата,ФИО,Пробег,Марка_Машины,Описание_Ремонта,Фирма_Запчастей from Учет1";

            SqlCommand command = new SqlCommand(queryString, database.GetConnection());

            database.openConnection();

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();
        }
        private void Z()
        {
            dataGridView1.Sort(dataGridView1.Columns[1],ListSortDirection.Descending);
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

        private void button1_Click(object sender, EventArgs e)
        {
            database.openConnection();


            var date = dateTimePicker1.Value.ToString("dd-MM-yyyy");
            var fio = fiobox.Text;
            if (string.IsNullOrEmpty(fio))
            {
                MessageBox.Show("Введите фамилию клиента", "Ошибка!");
                return;
            }
            var probeg = probegbox.Text;
            if (probegbox.Text.Length <= 0)
            {
                MessageBox.Show("Введите пробег", "Ошибка!");
                return;
            }
            var marka = textBox2.Text;
            if (string.IsNullOrEmpty(marka))
            {
                MessageBox.Show("Введите Марку", "Ошибка!");
                return;
            }
            var opisanie = opisaniebox.Text;
            if (string.IsNullOrEmpty(opisanie))
            {
                MessageBox.Show("Введите описание", "Ошибка!");
                return;
            }
            var firma = firmabox.Text;
            if (string.IsNullOrEmpty(firma))
            {
                MessageBox.Show("Введите фирму запчасти", "Ошибка!");
                return;
            }
            else
            {
                var addQuery = $"insert into Учет1 (Дата,ФИО, Пробег,Марка_Машины, Описание_Ремонта, Фирма_Запчастей) values ('{date}','{fio}', '{probeg}','{marka}','{opisanie}' ,'{firma}')";
                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("Запись создана", "Успех!");

                database.closeConnection();
                RefreshDataGrid(dataGridView1);
                dataGridView1.ClearSelection();
                Z();
            }
        }
        
        private new void Update()
        {
            database.openConnection();


            for (int index = 0; index < dataGridView1.Rows.Count; index++)
            {

                if (dataGridView1.Rows[index].Visible)
                {
                    continue;

                }


                var id = Convert.ToInt32(dataGridView1.Rows[index].Cells[0].Value);
                var deleteQuery = $"delete from Учет1 where ID = '{id}'";

                var command = new SqlCommand(deleteQuery, database.GetConnection());
                command.ExecuteNonQuery();

            }

            database.closeConnection();
            Z();

        }

        private void Search(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string searchString = $"select * from Учет1 where concat(id,Дата,ФИО, Пробег,Марка_Машины,Описание_Ремонта,Фирма_Запчастей) like '%" + textBox1.Text + "%' ";

            SqlCommand com = new SqlCommand (searchString, database.GetConnection());

            database.openConnection();

            SqlDataReader read = com.ExecuteReader();

            while(read.Read())
            {
                ReadSingleRow(dgw, read);

            }
            Z();
            read.Close();
        }
       
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SelectedRow = e.RowIndex;

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[SelectedRow];

              
               
                dateTimePicker1.Text = row.Cells[1].Value.ToString();
                fiobox.Text = row.Cells[2].Value.ToString();
                probegbox.Text = row.Cells[3].Value.ToString();
                textBox2.Text = row.Cells[4].Value.ToString();
                opisaniebox.Text = row.Cells[5].Value.ToString();
                firmabox.Text = row.Cells[6].Value.ToString();
                Z();
            }


        }
      
        private void button4_Click(object sender, EventArgs e)
        {
            
            Update();
            dataGridView1.ClearSelection();
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            if (CellId() < 1)
            {

                MessageBox.Show("Выберите запись, которую хотите удалить", "Ошибка!");
                return;
            }


            string querystring = $"delete from Учет1 where ID = '{CellId()}'";
            SqlCommand command = new SqlCommand(querystring, database.GetConnection());
            database.openConnection();
            command.ExecuteNonQuery();


            MessageBox.Show("Запись удалена!", "Успешно!");
            RefreshDataGrid(dataGridView1);
            dataGridView1.ClearSelection();
            Z();
            return;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Update();
            Z();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Search(dataGridView1);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(dataGridView1);
            dataGridView1.ClearSelection();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            
            fiobox.Clear();
            probegbox.Clear();
            opisaniebox.Clear();
            firmabox.Clear();
            textBox2.Clear();
            dataGridView1.ClearSelection();
            Z();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (printDialog1.ShowDialog(this) == DialogResult.OK)
                printDocument1.Print();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Bitmap bmp = new Bitmap(dataGridView1.Size.Width + 5, dataGridView1.Size.Height + 1);
            dataGridView1.DrawToBitmap(bmp, dataGridView1.Bounds);
            e.Graphics.DrawImage(bmp, 0, 0);
        }

        private void idbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Click(object sender, EventArgs e)
        {
            dataGridView1.ClearSelection();
            
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            fiobox.Clear();
            probegbox.Clear();
            opisaniebox.Clear();
            firmabox.Clear();
            textBox2.Clear();
            dataGridView1.ClearSelection();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Form2 Form2 = new Form2();
            this.Hide();
            Form2.ShowDialog();
            this.Show();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void addUserControl(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            panel1.Controls.Clear();
            panel1.Controls.Add(userControl);
            userControl.BringToFront();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            wordExporter.WordExport(dataGridView1);
        }

       
    }
}
