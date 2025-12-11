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
using suschik_25_pr2.ModelDB;

namespace suschik_25_pr2
{
    public partial class FormAddMot : Form
    {
        public FormAddMot()
        {
            InitializeComponent();
        }

        private string pictureName;
        private List<Table_Motorbike> motorbikes = FormShowMot.DB.Table_Motorbike.ToList();
        
        private int GetMaxID()
        {
            int res = 0;

            foreach (var elem in motorbikes) 
                if (res < elem.ID) res = elem.ID;

            return ++res;
        }

        private void FormAddMot_Load(object sender, EventArgs e)
        {
            List<string> marks = new List<string>();

            foreach (var elem in motorbikes)
                marks.Add(elem.Brand);

            marks = marks.Distinct().ToList();
            comboBoxMark.DataSource = marks;
        }

        private void buttonLeave_Click(object sender, EventArgs e)
        {
            FormShowMot form = new FormShowMot();
            form.Visible = true;
            this.Close();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(comboBoxMark.Text) || String.IsNullOrEmpty(textBoxModel.Text))
            {
                MessageBox.Show("Заполните все поля Модель и Марка!");
                return;
            }

            try
            {
                Convert.ToInt32(textBoxMileage.Text);
                Convert.ToInt32(textBoxHorsePower.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В полях Л.с. и Пробег могут быть только целочисленные данные");
                return;
            }

            try
            {
                Convert.ToSingle(textBoxPrice.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В поле Цена могут быть только числа с плавающей точкой");
                return;
            }

            if (!File.Exists(pictureName))
            {
                MessageBox.Show("Невозможно найти файл!");
                return;
            }

            int id = GetMaxID();

            Table_Motorbike motorbike = new Table_Motorbike();

            motorbike.ID = id;
            motorbike.Brand = comboBoxMark.Text;
            motorbike.Model = textBoxModel.Text;
            motorbike.Price = Convert.ToSingle(textBoxPrice.Text);
            motorbike.Horsepower = Convert.ToInt32(textBoxHorsePower.Text);
            motorbike.Mileage = Convert.ToInt32(textBoxMileage.Text);
            motorbike.Picture = $@"{id}{Path.GetExtension(pictureName)}";

            File.Copy(pictureName, $@"Pictures\{id}{Path.GetExtension(pictureName)}");

            try
            {
                FormShowMot.DB.Table_Motorbike.Add(motorbike);
                FormShowMot.DB.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            FormShowMot form = new FormShowMot();
            form.Visible = true;
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "Файлы изображений (*.bmp, *.jpg, *.png)|*.bmp;*.jpg;*.png";

            DialogResult dres = dialog.ShowDialog();

            if (dres == DialogResult.OK)
            {
                pictureName = dialog.FileName;
                pictureBox1.Image = Image.FromFile(pictureName);
            }
        }

        private void textBoxPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != ',')
                e.Handled = true;
        }

        private void textBoxHorsePower_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46)
                e.Handled = true;
        }

        private void textBoxMileage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46)
                e.Handled = true;
        }

        private void FormAddMot_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormShowMot form = new FormShowMot();
            form.Visible = true;
        }
    }
}
