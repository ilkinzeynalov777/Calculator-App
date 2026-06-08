using System;
using System.Data;


namespace Calculator_App
{
    public partial class Application : Form
    {
        public Application()
        {
            InitializeComponent();
        }

        private void btnNumber_Click(object sender, EventArgs e)
        {

            Button clickedBtn = sender as Button;
            if (clickedBtn != null)
            {
                ResultBox.Text += clickedBtn.Text;
            }

        }

        private void ClearEntry(object sender, EventArgs e)
        {
            ResultBox.Text = string.Empty;
        }

        private void btnEquals_Click(object sender, EventArgs e)
        {
            string expression = ResultBox.Text;
            try
            {
                var result = new DataTable().Compute(expression, null);
                ResultBox.Text = result.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid expression: " + ex.Message);

            }



        }
    }
}
