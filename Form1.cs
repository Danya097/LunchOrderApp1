using System;
using System.Windows.Forms;

namespace LunchOrderApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal total = 0;

            // Sandwich
            if (rbHam.Checked) total += 5;
            if (rbTurkey.Checked) total += 6;
            if (rbVeggie.Checked) total += 4;

            // Add-ons
            if (cbCheese.Checked) total += 1;
            if (cbLettuce.Checked) total += 0.5m;
            if (cbTomato.Checked) total += 0.75m;

            // Drink
            if (rbSoda.Checked) total += 2;
            if (rbWater.Checked) total += 1;
            if (rbTea.Checked) total += 1.5m;

            txtOrderTotal.Text = total.ToString("C");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            rbHam.Checked = rbTurkey.Checked = rbVeggie.Checked = false;
            rbSoda.Checked = rbWater.Checked = rbTea.Checked = false;

            cbCheese.Checked = cbLettuce.Checked = cbTomato.Checked = false;

            txtOrderTotal.Text = "";
        }
    }
}
