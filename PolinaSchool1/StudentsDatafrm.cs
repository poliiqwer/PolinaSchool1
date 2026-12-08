using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PolinaSchool1
{
    public partial class StudentsDatafrm : Form
    {
        public StudentsDatafrm()
        {
            InitializeComponent();
        }
        DataOperations _clsdate = new DataOperations();


        private void StudentsDatafrm_Load_1(object sender, EventArgs e)
        {
           GetData("");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _clsdate.SaveAll();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            GetData(" where  Name like '%" + textBox1.Text + "%'");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            GetData("");
        }
        void GetData(string Condition)
        {
            dataGridView1.DataSource = _clsdate.GetData("select * from Students " + Condition);
        }

    }
}
