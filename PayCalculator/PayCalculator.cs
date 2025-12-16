using System;
using System.Drawing.Imaging;
using System.Globalization;
using System.Net.Security;
using System.Windows.Forms;

namespace PayCalculator
{
    public partial class PayCalculator : Form
    {
        public PayCalculator()
        {
            InitializeComponent();
            // clear
            ClearBtn.Click += ClearBtn_Click;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void exitbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Hours_TextChanged(object sender, EventArgs e)
        {

        }

        private void CalculateBtn_Click(object sender, EventArgs e)
        {
            // hours
            var hoursText = Hours.Text.Trim();
            if (!decimal.TryParse(hoursText, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal hours) || hours < 0)
            {
                MessageBox.Show("Please enter a valid non-negative number for Hours.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Hours.Focus();
                return;
            }

            // hourly rate
            if (HourlyRate.SelectedItem == null)
            {
                MessageBox.Show("Please select an hourly rate.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                HourlyRate.DroppedDown = true;
                return;
            }

            var rateText = HourlyRate.SelectedItem.ToString();
            if (!decimal.TryParse(rateText, NumberStyles.Currency, CultureInfo.GetCultureInfo("en-US"), out decimal hourlyRate))
            {
                //dont touch
                var cleaned = System.Text.RegularExpressions.Regex.Replace(rateText, @"[^\d\.\-]", "");
                if (!decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.CurrentCulture, out hourlyRate))
                //ok touch now
                {
                    MessageBox.Show("Unable to parse the selected hourly rate.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            

            // first 40 regular then 1.5x hour rate whatever
            decimal regularHours = Math.Min(40m, hours);
            decimal overtimeHours = Math.Max(0m, hours - 40m);
            decimal gross = regularHours * hourlyRate + overtimeHours * hourlyRate * 1.5m;

            // Deductions
            decimal insurance = decimal.Round(gross * 0.05m, 2);
            decimal taxes = decimal.Round(gross * 0.10m, 2);
            decimal net = decimal.Round(gross - insurance - taxes, 2);

            // currency display  -- remember en-US because it wont work for some reason if not lol
            Gross.Text = gross.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            Insurance.Text = insurance.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            Tax.Text = taxes.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            Net.Text = net.ToString("C", CultureInfo.GetCultureInfo("en-US"));
        }

        private void ClearBtn_Click(object? sender, EventArgs e)
        {
            FullName.Text = string.Empty;
            SSN.Text = string.Empty;
            Hours.Text = string.Empty;
            HourlyRate.SelectedIndex = -1;

            Gross.Text = string.Empty;
            Insurance.Text = string.Empty;
            Tax.Text = string.Empty;
            Net.Text = string.Empty;
        }

        private void SSN_TextChanged(object sender, EventArgs e)
        {
            var text = SSN.Text?.Trim() ?? string.Empty;

            var digitsOnly = System.Text.RegularExpressions.Regex.Replace(text, @"[^\d]", "");

            bool isValidSsn = digitsOnly.Length == 9 && IsAllDigits(digitsOnly);
            //Enable button when filled out ssn, natually disabled if not.,,,
            CalculateBtn.Enabled = isValidSsn;
        }
        public bool IsAllDigits(string input)
        {
            if (string.IsNullOrEmpty(input)) return false;
            foreach (char c in input)
            {
                if (!char.IsDigit(c)) return false;
            }
            return true;
        }

        private void FullName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
