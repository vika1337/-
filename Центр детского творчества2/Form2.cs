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
    public partial class Form2 : Form
    {
        private Form1 loginForm;

        public Form2()
        {
            InitializeComponent();
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
        }

        // Конструктор с передачей ссылки на первую форму
        public Form2(Form1 form1) : this()
        {
            loginForm = form1;
        }

        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            // Переход на третью форму
            Form3 thirdForm = new Form3(this); // Передаем ссылку на текущую форму
            thirdForm.Show();
            this.Hide();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        // Метод для кнопки возврата (buttonBack)
        private void buttonBack_Click(object sender, EventArgs e)
        {
            // Возврат на первую форму
            if (loginForm != null)
            {
                loginForm.Show();
            }
            this.Close(); // Закрываем текущую форму
        }
    }
}