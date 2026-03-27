using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using suschik_pr_23.DB;

namespace suschik_pr_23
{
    public partial class Form1 : Form
    {
        Model1 model = new Model1();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.ShowDialog();
            dataGridView1.DataSource = model.Users.ToList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = model.Users.ToList();
        }
    }
}
