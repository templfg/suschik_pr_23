using suschik_pr_23.DB;
using suschik_pr_23.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace suschik_pr_23
{
    public partial class Form2 : Form
    {
        Model1 model = new Model1();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            bindingSourceRole.DataSource = model.Roles.ToList();
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            Regex reg = new Regex(@"^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,6}$",
                                    RegexOptions.IgnoreCase);
            if (!reg.IsMatch(Emailtb.Text))
            {
                MessageBox.Show("Почта не соотвествует требованиям!");
                return;
            }
            if (!Passwordtb.Text.Equals(PasswordRepeattb.Text))
            {
                MessageBox.Show("Пароли не равны!");
                return;
            }
            if (String.IsNullOrWhiteSpace(Logintb.Text) ||
            String.IsNullOrWhiteSpace(Passwordtb.Text) ||
            String.IsNullOrWhiteSpace(Nametb.Text) ||
            String.IsNullOrWhiteSpace(Surnametb.Text) ||
            !PhoneNumtb.MaskCompleted)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            Users users = new Users();
            users.ID = 0;
            users.Login = Logintb.Text;
            users.Password = Passwordtb.Text;
            users.Email = Emailtb.Text;
            users.Phone = PhoneNumtb.Text;
            users.First_Name = Nametb.Text;
            users.Second_Name = Surnametb.Text;
            users.RoleID = (int)RoleComboBox.SelectedValue;
            users.Gender = ManRadioBtn.Checked ? "Мужской" : "Женский";
            try
            {
                model.Users.Add(users);
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            MessageBox.Show("Данные добавленны!");

            Close();
        }

        private void ButtonExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
