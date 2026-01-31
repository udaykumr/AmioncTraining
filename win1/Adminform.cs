using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using win1.Models;

namespace win1
{
    public partial class Adminform : Form
    {
        AmionicTrainingContext db;
        public Adminform()
        {
            InitializeComponent();
            db = new AmionicTrainingContext();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

       

        private void Adminform_Load(object sender, EventArgs e)
        {
           LoadOffices();
            LoadUsers();
        }
        public void LoadOffices()
        {

            List<Office> offices = db.Offices.ToList();
            Office allOffice = new Office() { Id = 0, Title = "All Offices" };
            offices.Insert(0, allOffice);
            comboBox1.DisplayMember = "Title";
            comboBox1.ValueMember = "id";
            comboBox1.DataSource = offices;
        }

        public void LoadUsers()
        {
            List<User> users = db.Users.ToList();
            dataGridView1.DataSource = users;
        }
    }
}
