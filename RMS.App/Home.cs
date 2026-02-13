namespace RMS.App
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
        }

        private void buttonUpdate_Click_1(object sender, EventArgs e)
        {
            UpdateForm updateForm = new UpdateForm();
        }
    }
}
