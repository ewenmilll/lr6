using Pr_2Add_DeleteData; // пространство имён вашей модели
using Pr_2Add_DeleteData.ModelDB;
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

namespace Pr_2Add_DeleteData
{
    public partial class FormShowMot : Form
    {
        public FormShowMot()
        {
            InitializeComponent();
        }
        public static MotorbikeDBEntities1 DB = new MotorbikeDBEntities1(); 
        private void FormShowMot_Load(object sender, EventArgs e)
        {
            tableMotorbikeBindingSource.DataSource = DB.Table_Motorbike.ToList();

            if (DB.Table_Motorbike.ToList().Count == 0) return;

            int ID = (int)dataGridViewMot.CurrentRow.Cells[0].Value;
            string picturePath = $"Pictures\\{DB.Table_Motorbike.Find(ID).Picture}";
            if (File.Exists(picturePath))
                pictureBox1.Image = Image.FromFile(picturePath);
            else
                pictureBox1.Image = null;
        }

        private void dataGridViewMot_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DB.Table_Motorbike.ToList().Count == 0) return;
            int ID = (int)dataGridViewMot.CurrentRow.Cells[0].Value;
            string picturePath = $"Pictures\\{DB.Table_Motorbike.Find(ID).Picture}";
            if (File.Exists(picturePath))
                pictureBox1.Image = Image.FromFile(picturePath);
            else
                pictureBox1.Image = null;
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            // Проверка, есть ли данные
            if (DB.Table_Motorbike.ToList().Count == 0)
            {
                MessageBox.Show("Данные отсутствуют!");
                return;
            }

            // Получаем текущий выбранный мотоцикл по ID из первой ячейки текущей строки
            Table_Motorbike currentMoto = DB.Table_Motorbike.Find((int)dataGridViewMot.CurrentRow.Cells[0].Value);

            // Запрос подтверждения
            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить объект с ID - {currentMoto.ID}",
                "Сообщение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Удаляем из базы
                    DB.Table_Motorbike.Remove(currentMoto);
                    DB.SaveChanges();

                    // Удаляем файл изображения из папки Pictures
                    string filePath = $"Pictures\\{currentMoto.Picture}";
                    if (File.Exists(filePath))
                        File.Delete(filePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    // Обновляем источник данных и очищаем pictureBox
                    tableMotorbikeBindingSource.DataSource = DB.Table_Motorbike.ToList();
                    pictureBox1.Image = null;
                }
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormAddUPDMB form = new FormAddUPDMB();
            this.Visible = false; // скрываем главную форму
            form.Show();          // показываем форму добавления
        }
    }
}
