namespace Januszex.UI
{
    public partial class entryForm : Form
    {
        public entryForm()
        {
            InitializeComponent();
        }

        private void workersDataButton_Click(object sender, EventArgs e)
        {
            new editWorkerForm().ShowDialog();
        }

        private void editPayrollWindow_Click(object sender, EventArgs e)
        {
            new SalaryForm().ShowDialog();
        }
    }
}
