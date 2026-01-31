using win1.Models;

namespace win1
{
    public partial class Form1 : Form
    {
        AmionicTrainingContext db;
        int invalidlogin = 0;
        System.Timers.Timer lockoutTimer;
        System.Timers.Timer unlockoutTimer;

        public Form1()
        {

            InitializeComponent();
            db = new AmionicTrainingContext();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label_name_Click(object sender, EventArgs e)
        {

        }

        private void userTxtbox_TextChanged(object sender, EventArgs e)
        {
            userTxtbox.Text = "jon@email.com";
        }

        private void save_btn_Click(object sender, EventArgs e)
        {
            String username = userTxtbox.Text;
            String password = passwordTxtbox.Text;

            User user = db.Users.Where(u => u.Email == username && u.Password == password)
                .FirstOrDefault();

            if (user != null)
            {
                if (user.Id == 1) // Admin user
                {
                    Adminform adminForm = new Adminform();
                    adminForm.Show();
                    this.Hide();
                }
                else // Regular user
                {
                    Customerform userForm = new Customerform();
                    userForm.Show();
                }
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
                invalidlogin++;
                if (invalidlogin >= 3)
                {
                    MessageBox.Show("too many invalid attempt");
                    loginBtn.Enabled = false;

                }
            }
        }

      
    }
}