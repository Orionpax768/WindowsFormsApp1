using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Это был байт. Малой, теряйся отсюда.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Asterisk); //мадальное окно
            //lbl.Visible = true;
            //textBox1.Visible = true;
            //textBox1.Text = "Какое-то сообщение";
            string str = textBox1.Text;
            MessageBox.Show(str,"Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Asterisk); //мадальное окно
            //textBox1.Enabled = false;
        }

        private void lbl_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //lbl.Visible = false; //элементы невидимы
            //textBox1.Visible = false;
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty; //очистка текста
        }

        private void exitt_Click(object sender, EventArgs e)
        {
            Close(); //закроет только то окно, где будет вызвано/закрыть окно
            Application.Exit(); //второй способ закрытия, только уже целого приложения. Закрывает приложение из любого окна
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            exitt_Click(sender, e);
        }

        private void нажмиМеняToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void нажмиМеняToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            btnStart_Click(sender, e);
        }

        private void очиститьToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Clear_Click(sender, e);
        }

        private void выходToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            exitt_Click(sender, e);
        }
    }
}
