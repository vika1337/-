using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Центр_детского_творчества2
{
    public partial class Form3 : Form
    {
        private Form2 previousForm;

        public Form3()
        {
            InitializeComponent();
        }

        // Конструктор с передачей ссылки на вторую форму
        public Form3(Form2 form2) : this()
        {
            previousForm = form2;
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        // Метод для кнопки возврата на Form3 (если нужен)
        private void buttonBackToForm2_Click(object sender, EventArgs e)
        {
            if (previousForm != null)
            {
                previousForm.Show();
            }
            this.Close();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            // Завершение работы приложения
            Application.Exit();
        }

        // Обработчик события закрытия формы
        private void Form3_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Если форма закрывается (не только через buttonOK), завершаем приложение
            Application.Exit();
        }
    }
}