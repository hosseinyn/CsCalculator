namespace CsCaclaulator
{
    public partial class csCalculator : Form
    {
        public csCalculator()
        {
            InitializeComponent();
        }

        private void oneBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "1";
            }
        }

        private void twoBtn_Click_1(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "2";
            }
        }

        private void threeBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "3";
            }
        }

        private void fourBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "4";
            }
        }

        private void fiveBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "5";
            }
        }

        private void sixBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "6";
            }
        }

        private void sevenBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "7";
            }
        }

        private void eightBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "8";
            }
        }

        private void nineBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "9";
            }
        }

        private void zeroBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "0";
            }
        }

        private void plusBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "+";
            }
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            showBox.Text = "";
        }

        private void subBtn_Click(object sender, EventArgs e)
        {
            showBox.Text = showBox.Text + "-";
        }

        private void multiBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "*";
            }
        }

        private void divBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "/";
            }
        }

        // As eval function
        public static double Evaluate(string expression)
        {
            try
            {
                System.Data.DataTable table = new System.Data.DataTable();
                table.Columns.Add("expression", typeof(string), expression);
                System.Data.DataRow row = table.NewRow();
                table.Rows.Add(row);
                return Convert.ToDouble(row["expression"]);

            }
            catch
            {
                throw new Exception("Error!");
            }
        }

        private void equalBtn_Click(object sender, EventArgs e)

        {
            try
            {
                showBox.Text = Evaluate(showBox.Text).ToString();
            }
            catch
            {
                showBox.Text = "Error!";
            }

        }

        private void remainingBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "%";
            }
        }

        private void openPBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + "(";
            }
        }

        private void closePBtn_Click(object sender, EventArgs e)
        {
            if (showBox.Text != "Error!")
            {
                showBox.Text = showBox.Text + ")";
            }
        }
    }
}
