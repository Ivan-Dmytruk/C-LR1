using Microsoft.VisualBasic.Devices;
using System.Diagnostics.Eventing.Reader;
using System.Threading.Tasks;

namespace lr1_3
{
    public partial class Menu_Club : Form
    {
        public Menu_Club()
        {
            InitializeComponent();
        }

        private void Menu_Club_Load(object sender, EventArgs e)
        {
           
        }

        private void Sport_viddil_Click(object sender, EventArgs e)
        {
            if (raddioFootbal.Checked)
            {
                Fotball f = new Fotball();
                this.Hide();
                f.ShowDialog();
                this.Close();
            }
            else if (raddioBascketbal.Checked)
            {
                Bascketbal f = new Bascketbal();
                this.Hide();
                f.ShowDialog();
                this.Close();
            }
            else if (raddioVoleybal.Checked)
            {
                Voleybal f = new Voleybal();
                this.Hide();
                f.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Не вибрано спортивний відділ");
            }
        }
    }
}
