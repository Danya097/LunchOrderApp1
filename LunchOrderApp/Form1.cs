using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LunchOrderApp
{
    public partial class Form1 : Form
    {
        private  Object txtOrderTotal;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblSubtotal_Click(object sender, EventArgs e)
        {

        }

        private void rbHamburger_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbPizza_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbSalad_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbAddOn1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbAddOn2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbAddOn3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblTax_Click(object sender, EventArgs e)
        {

        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void txtSubtotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTax_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtOrder_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnPlaseOrder_Click(object sender, EventArgs e)
        {
            double hamburgerPrice = 6.95;
            double pizzaPrice = 5.95;
            double saladPrice = 4.95;

            double addOnPrice = 0.75;

            double mainCoursePrice = 0;

            if (rbHamburger.Checked)
                mainCoursePrice = hamburgerPrice;
            else if (rbPizza.Checked)
                mainCoursePrice = pizzaPrice;
            else if (rbSalad.Checked)
                mainCoursePrice = saladPrice;

            int addOnCount = 0;
            if (cbAddOn1.Checked) addOnCount++;
            if (cbAddOn2.Checked) addOnCount++;
            if (cbAddOn3.Checked) addOnCount++;

            double addOnTotal = addOnCount * addOnPrice;

            double subTotal = mainCoursePrice + addOnTotal;

            double tax = subTotal * 0.0775;
            double total = subTotal + tax;

            txtSubtotal.Text = subTotal.ToString("C");
            txtTax.Text = tax.ToString("C");
            txtOrderTotal.Text = total.ToString("C");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {

        }
    }
}
