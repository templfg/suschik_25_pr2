using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using suschik_25_pr2.ModelDB;
using System.IO;

namespace suschik_25_pr2
{
    public partial class FormShowMot : Form
    {
        public FormShowMot()
        {
            InitializeComponent();
        }

        public static Model1 DB = new Model1();

        private void FormShowMot_Load(object sender, EventArgs e)
        {
            tableMotorbikeBindingSource.DataSource = DB.Table_Motorbike.ToList();

            if (DB.Table_Motorbike.ToList().Count == 0) return;

            int ID = 1;

            if (dataGridView1.CurrentRow != null)
                ID = (int)dataGridView1.CurrentRow.Cells[0].Value;

            pictureBox1.Image = Image.FromFile($@"Pictures\{DB.Table_Motorbike.Find(ID).Picture}");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormAddMot form = new FormAddMot();
            this.Visible = false;
            form.Show();
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            if (DB.Table_Motorbike.ToList().Count() == 0)
            {
                MessageBox.Show("Данные отсутствуют!");
                return;
            }

            Table_Motorbike curMot = DB.Table_Motorbike.Find((int)dataGridView1.CurrentRow.Cells[0].Value);

            DialogResult dres = MessageBox.Show(
                $@"Вы действительно хотите удалить объект с ID - {curMot.ID}",
                "Сообщение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (dres == DialogResult.Yes)
            {
                try
                {
                    DB.Table_Motorbike.Remove(curMot);
                    DB.SaveChanges();
                    File.Delete($@"Pictures\{curMot.Picture}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    tableMotorbikeBindingSource.DataSource = DB.Table_Motorbike.ToList();
                    pictureBox1.Image = null;
                }
            }
        }
    }
}
