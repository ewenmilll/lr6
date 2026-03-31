using Pr_2Add_DeleteData;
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
    public partial class FormAddUPDMB : Form
    {
        private string Pic_Name; // полный путь к выбранному файлу изображения
        private List <Table_Motorbike> vsMotorbike; // список мотоциклов из БД (будет заполнен позже)

        public FormAddUPDMB()
        {
            InitializeComponent();
        }
       
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Показываем главную форму и закрываем текущую
            FormShowMot form = new FormShowMot();
            form.Visible = true;
            this.Close();
        }

        private void FormAddUPDMB_Load(object sender, EventArgs e)
        {
            // Получаем список всех мотоциклов из базы
            vsMotorbike = FormShowMot.DB.Table_Motorbike.ToList();

            // Извлекаем уникальные значения Brand
            List<string> brands = vsMotorbike.Select(m => m.Brand).Distinct().ToList();

            // Привязываем к ComboBox
            comboBoxBrand.DataSource = brands;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Файлы изображений (*.bmp;*.jpg;*.jpeg;*.png)|*.bmp;*.jpg;*.jpeg;*.png";
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                Pic_Name = openFileDialog.FileName; // сохраняем путь
                pictureBox1.Image = Image.FromFile(Pic_Name); // отображаем
            }
        }
        private int GetNewId()
        {
            int max = 0;
            foreach (Table_Motorbike m in vsMotorbike)
            {
                if (m.ID > max) max = m.ID;
            }
            return max + 1;
        }

        private void textBoxHorsepower_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxHorsepower_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8) // 8 = Backspace
                e.Handled = true;
        }

        private void textBoxMileage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8) // 8 = Backspace
                e.Handled = true;
        }

        private void textBoxPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != ',')
                e.Handled = true;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            // 1. Проверка, что поля "Марка" и "Модель" заполнены
            if (string.IsNullOrEmpty(comboBoxBrand.Text) || string.IsNullOrEmpty(textBoxModel.Text))
            {
                MessageBox.Show("Заполните поля Марка и Модель!");
                return;
            }

            // 2. Проверка числовых полей на корректный формат
            float price;
            if (!float.TryParse(textBoxPrice.Text, out price))
            {
                MessageBox.Show("В поле Цена введите число (можно с запятой)");
                return;
            }

            int horsepower;
            if (!int.TryParse(textBoxHorsepower.Text, out horsepower))
            {
                MessageBox.Show("В поле Л/С введите целое число");
                return;
            }

            float mileage;
            if (!float.TryParse(textBoxMileage.Text, out mileage))
            {
                MessageBox.Show("В поле Пробег введите число (можно с запятой)");
                return;
            }

            // 3. Проверка, выбран ли файл изображения
            if (string.IsNullOrEmpty(Pic_Name))
            {
                MessageBox.Show("Выберите изображение!");
                return;
            }

            if (!File.Exists(Pic_Name))
            {
                MessageBox.Show("Выбранный файл не существует!");
                return;
            }

            // 4. Генерируем новый ID
            int newId = GetNewId();

            // 5. Определяем расширение файла и формируем новое имя для копии
            string extension = Path.GetExtension(Pic_Name);
            string newPictureName = $"{newId}{extension}"; // например, "5.jpg"
            string destPath = $"Pictures\\{newPictureName}";

            // 6. Копируем файл в папку Pictures
            try
            {
                File.Copy(Pic_Name, destPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при копировании файла: " + ex.Message);
                return;
            }

            // 7. Создаём новый объект Motorbikes и заполняем
            Table_Motorbike newMoto = new Table_Motorbike();
            newMoto.ID = newId;
            newMoto.Brand = comboBoxBrand.Text;
            newMoto.Model = textBoxModel.Text;
            newMoto.Price = price;
            newMoto.Horsepower = horsepower;
            newMoto.Mileage = mileage;
            newMoto.Picture = newPictureName; // сохраняем только имя файла, не путь

            // 8. Добавляем в контекст и сохраняем
            try
            {
                FormShowMot.DB.Table_Motorbike.Add(newMoto);
                FormShowMot.DB.SaveChanges();
                MessageBox.Show("Данные успешно добавлены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении в БД: " + ex.Message);
                // Если произошла ошибка, удаляем скопированный файл (чтобы не было мусора)
                if (File.Exists(destPath))
                    File.Delete(destPath);
                return;
            }

            // 9. Очищаем поля для возможности ввода следующей записи
            foreach (TextBox tb in this.Controls.OfType<TextBox>())
                tb.Text = "";
            comboBoxBrand.SelectedIndex = 0;
            pictureBox1.Image = null;
            Pic_Name = null;

            // (Можно также обновить список vsMotorbike, чтобы следующий ID вычислялся правильно)
            vsMotorbike = FormShowMot.DB.Table_Motorbike.ToList();
        }
    }
}
