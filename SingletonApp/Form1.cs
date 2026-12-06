using SingletonLib;

namespace SingletonApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInfo.Text))
            {
                txtOutput.Text = "Введіть дані авто.";
                return;
            }

            dbManager.GetInstance().AddVehicle(txtInfo.Text);
            txtInfo.Clear();
            txtOutput.Text = "Авто додано.";
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                txtOutput.Text = "Введіть номер авто числом.";
                return;
            }

            dbManager.GetInstance().RemoveVehicle(id);
            txtId.Clear();
            txtOutput.Text = "Готово. Перегляньте список.";
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            txtOutput.Text = dbManager.GetInstance().GetVehicles();
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            txtOutput.Text = DocumentSaver.GetInstance().Load("log.txt");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            dbManager.GetInstance().Close();
        }
    }
}
