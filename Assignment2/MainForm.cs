using System.CodeDom.Compiler;

namespace Assignment2
{
    public partial class MainForm : Form
    {
        private string makeModel;
        private int year = 0;
        enum Colors { red, blue, black, white };
        Colors carColor;
        private string features = "";
        

        public MainForm()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            
            if (lstMakeModel.SelectedIndex == -1)
            {
                lblOutput.ForeColor = Color.Red;
                lblOutput.Text = ("Please select a make and model.");
                return;
            }
            else if (int.TryParse(txtYear.Text, out int temp))
            {
                year = temp;
                lblOutput.Text = ("");
                lblOutput.ForeColor = Color.Black;
            }
            else
            {
                lblOutput.ForeColor = Color.Red;
                lblOutput.Text = "Please enter a valid year.";
                return;
            }


                lblOutput.Text = "";
                lblOutput.ForeColor = Color.Black;
                lblOutput.Text = $"You have purchased a {carColor} {year} {makeModel} with the following features: {features}.";
            features = "";
        }

        private void txtBx1_TextChanged(object sender, EventArgs e)
        {
                       
        }

        private void rdBttn1_CheckedChanged(object sender, EventArgs e)
        {
            carColor = Colors.red;
        }

        private void rdBttn2_CheckedChanged(object sender, EventArgs e)
        {
            carColor = Colors.blue;
        }

        private void rdBttn3_CheckedChanged(object sender, EventArgs e)
        {
            carColor = Colors.black;
        }

        private void rdBttn4_CheckedChanged(object sender, EventArgs e)
        {
            carColor = Colors.white;
        }

        private void chckBx1_CheckedChanged(object sender, EventArgs e)
        {
            features += "AC";
        }

        private void chckBx2_CheckedChanged(object sender, EventArgs e)
        {

            if(features.Contains("AC"))
            {
                features += ", power windows ";
            }
            else
            {
            features += "power windows ";
            }
            
        }

        private void chckBx3_CheckedChanged(object sender, EventArgs e)
        {
            if (features.Contains("AC"))
            {
                features += ", syrius radio";
            }
            else if (features.Contains("power windows"))
            {
                features += ", syrius radio ";
            }
        }

        private void chckBx4_CheckedChanged(object sender, EventArgs e)
        {
            if (features.Contains("AC"))
            {
                features += "lane assist";
            }
            else if (features.Contains("power windows"))
            {
                features += "lane assist";
            }
            else if (features.Contains("syrius radio"))
            {
                features += "lane assist";
            }
            else
            {
                features += "lane assist";
            }
        }

        private void lstBx1_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblOutput.Text = "";
            lblOutput.ForeColor = Color.Black;
            makeModel = lstMakeModel.SelectedItem.ToString();
        }
    }
}
