using Lab16.UserClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab16
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            textBox1.Text = "task_code_development@list.ru";
            textBox2.Text = "Антон Игоревич";
            myComboBox.SelectedIndex = 0;
        }

        private bool IsNullOrWhiteSpaceTextBox()
        {
            bool hasEmpty =
                string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text);

            if (hasEmpty)
            {
                MessageBox.Show("Заполните все поля!");
                return true;
            }

            return false;
        }

        private void TextBoxIsCleaning()
        {
            DialogResult result = MessageBox.Show(
                "Очистить поля ввода?",
                "Сообщение",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                foreach (TextBox textBox in Controls.OfType<TextBox>())
                {
                    textBox.Text = string.Empty;
                }
            }
        }

        private InfoEmail SetInfoEmail(EmailsTypes type)
        {
            StringPair toInfo = new StringPair(textBox2.Text, textBox4.Text);
            string subject = textBox3.Text;
            var hostName = Dns.GetHostName();
            var hostAddress = Dns.GetHostAddresses(hostName).FirstOrDefault();

            string body = $"{DateTime.Now} \n" +
                          $"{hostName} \n" +
                          $"{hostAddress} \n" +
                          $"{textBox4.Text}";

            if (type == EmailsTypes.GMail)
                return new InfoGMail(toInfo, subject, body);
            else
                return new InfoMailRu(toInfo, subject, body);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (IsNullOrWhiteSpaceTextBox())
                return;

            try
            {
                var emailType = myComboBox.SelectedIndex == 0
                    ? EmailsTypes.GMail
                    : EmailsTypes.MailRu;

                SendingEmail sendingEmail = new SendingEmail(
                    SetInfoEmail(emailType)
                );

                sendingEmail.Send();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            MessageBox.Show("Письмо отправлено!");

            TextBoxIsCleaning();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
