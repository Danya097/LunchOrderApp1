namespace LunchOrderApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupSandwich = new System.Windows.Forms.GroupBox();
            this.rbVeggie = new System.Windows.Forms.RadioButton();
            this.rbTurkey = new System.Windows.Forms.RadioButton();
            this.rbHam = new System.Windows.Forms.RadioButton();
            this.groupAdd = new System.Windows.Forms.GroupBox();
            this.cbTomato = new System.Windows.Forms.CheckBox();
            this.cbLettuce = new System.Windows.Forms.CheckBox();
            this.cbCheese = new System.Windows.Forms.CheckBox();
            this.groupDrink = new System.Windows.Forms.GroupBox();
            this.rbTea = new System.Windows.Forms.RadioButton();
            this.rbWater = new System.Windows.Forms.RadioButton();
            this.rbSoda = new System.Windows.Forms.RadioButton();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtOrderTotal = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            // 
            // Layout skipped for brevity; minimal working UI
            // 
            this.btnCalculate.Text = "Calculate";
            this.btnClear.Text = "Clear";
            this.lblTotal.Text = "Order Total:";
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.Controls.Add(this.groupSandwich);
            this.Controls.Add(this.groupAdd);
            this.Controls.Add(this.groupDrink);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtOrderTotal);
            this.Controls.Add(this.lblTotal);
            this.Text = "Lunch Order App";
        }

        private System.Windows.Forms.GroupBox groupSandwich;
        private System.Windows.Forms.RadioButton rbVeggie;
        private System.Windows.Forms.RadioButton rbTurkey;
        private System.Windows.Forms.RadioButton rbHam;
        private System.Windows.Forms.GroupBox groupAdd;
        private System.Windows.Forms.CheckBox cbTomato;
        private System.Windows.Forms.CheckBox cbLettuce;
        private System.Windows.Forms.CheckBox cbCheese;
        private System.Windows.Forms.GroupBox groupDrink;
        private System.Windows.Forms.RadioButton rbTea;
        private System.Windows.Forms.RadioButton rbWater;
        private System.Windows.Forms.RadioButton rbSoda;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox txtOrderTotal;
        private System.Windows.Forms.Label lblTotal;
    }
}
