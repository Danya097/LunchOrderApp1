namespace LunchOrderApp
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbMainCourse = new System.Windows.Forms.GroupBox();
            this.rbHamburger = new System.Windows.Forms.RadioButton();
            this.rbPizza = new System.Windows.Forms.RadioButton();
            this.rbSalad = new System.Windows.Forms.RadioButton();
            this.gbAddOns = new System.Windows.Forms.GroupBox();
            this.cbAddOn1 = new System.Windows.Forms.CheckBox();
            this.cbAddOn2 = new System.Windows.Forms.CheckBox();
            this.cbAddOn3 = new System.Windows.Forms.CheckBox();
            this.gbOrderTotal = new System.Windows.Forms.GroupBox();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblTax = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtSubtotal = new System.Windows.Forms.TextBox();
            this.txtTax = new System.Windows.Forms.TextBox();
            this.txtOrdertotal = new System.Windows.Forms.TextBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnPlaseOrder = new System.Windows.Forms.Button();
            this.gbMainCourse.SuspendLayout();
            this.gbAddOns.SuspendLayout();
            this.gbOrderTotal.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbMainCourse
            // 
            this.gbMainCourse.Controls.Add(this.rbSalad);
            this.gbMainCourse.Controls.Add(this.rbPizza);
            this.gbMainCourse.Controls.Add(this.rbHamburger);
            this.gbMainCourse.Location = new System.Drawing.Point(28, 26);
            this.gbMainCourse.Name = "gbMainCourse";
            this.gbMainCourse.Size = new System.Drawing.Size(274, 212);
            this.gbMainCourse.TabIndex = 0;
            this.gbMainCourse.TabStop = false;
            this.gbMainCourse.Text = "Main course";
            this.gbMainCourse.UseWaitCursor = true;
            // 
            // rbHamburger
            // 
            this.rbHamburger.AutoSize = true;
            this.rbHamburger.Location = new System.Drawing.Point(27, 41);
            this.rbHamburger.Name = "rbHamburger";
            this.rbHamburger.Size = new System.Drawing.Size(222, 29);
            this.rbHamburger.TabIndex = 1;
            this.rbHamburger.TabStop = true;
            this.rbHamburger.Text = "Hamburger - $6.95";
            this.rbHamburger.UseVisualStyleBackColor = true;
            this.rbHamburger.UseWaitCursor = true;
            this.rbHamburger.CheckedChanged += new System.EventHandler(this.rbHamburger_CheckedChanged);
            // 
            // rbPizza
            // 
            this.rbPizza.AutoSize = true;
            this.rbPizza.Location = new System.Drawing.Point(27, 92);
            this.rbPizza.Name = "rbPizza";
            this.rbPizza.Size = new System.Drawing.Size(169, 29);
            this.rbPizza.TabIndex = 2;
            this.rbPizza.TabStop = true;
            this.rbPizza.Text = "Pizza - $5.95";
            this.rbPizza.UseVisualStyleBackColor = true;
            this.rbPizza.UseWaitCursor = true;
            this.rbPizza.CheckedChanged += new System.EventHandler(this.rbPizza_CheckedChanged);
            // 
            // rbSalad
            // 
            this.rbSalad.AutoSize = true;
            this.rbSalad.Location = new System.Drawing.Point(27, 147);
            this.rbSalad.Name = "rbSalad";
            this.rbSalad.Size = new System.Drawing.Size(171, 29);
            this.rbSalad.TabIndex = 3;
            this.rbSalad.TabStop = true;
            this.rbSalad.Text = "Salad - $4.95";
            this.rbSalad.UseVisualStyleBackColor = true;
            this.rbSalad.UseWaitCursor = true;
            this.rbSalad.CheckedChanged += new System.EventHandler(this.rbSalad_CheckedChanged);
            // 
            // gbAddOns
            // 
            this.gbAddOns.Controls.Add(this.cbAddOn3);
            this.gbAddOns.Controls.Add(this.cbAddOn2);
            this.gbAddOns.Controls.Add(this.cbAddOn1);
            this.gbAddOns.Location = new System.Drawing.Point(371, 12);
            this.gbAddOns.Name = "gbAddOns";
            this.gbAddOns.Size = new System.Drawing.Size(353, 241);
            this.gbAddOns.TabIndex = 1;
            this.gbAddOns.TabStop = false;
            this.gbAddOns.Text = "Add-on items ($.75/each)";
            this.gbAddOns.UseWaitCursor = true;
            // 
            // cbAddOn1
            // 
            this.cbAddOn1.AutoSize = true;
            this.cbAddOn1.Location = new System.Drawing.Point(18, 70);
            this.cbAddOn1.Name = "cbAddOn1";
            this.cbAddOn1.Size = new System.Drawing.Size(310, 29);
            this.cbAddOn1.TabIndex = 0;
            this.cbAddOn1.Text = "Lettuce, tomato, and onions";
            this.cbAddOn1.UseVisualStyleBackColor = true;
            this.cbAddOn1.UseWaitCursor = true;
            this.cbAddOn1.CheckedChanged += new System.EventHandler(this.cbAddOn1_CheckedChanged);
            // 
            // cbAddOn2
            // 
            this.cbAddOn2.AutoSize = true;
            this.cbAddOn2.Location = new System.Drawing.Point(18, 128);
            this.cbAddOn2.Name = "cbAddOn2";
            this.cbAddOn2.Size = new System.Drawing.Size(318, 29);
            this.cbAddOn2.TabIndex = 1;
            this.cbAddOn2.Text = "Ketchup, mustard, and mayo";
            this.cbAddOn2.UseVisualStyleBackColor = true;
            this.cbAddOn2.UseWaitCursor = true;
            this.cbAddOn2.CheckedChanged += new System.EventHandler(this.cbAddOn2_CheckedChanged);
            // 
            // cbAddOn3
            // 
            this.cbAddOn3.AutoSize = true;
            this.cbAddOn3.Location = new System.Drawing.Point(18, 183);
            this.cbAddOn3.Name = "cbAddOn3";
            this.cbAddOn3.Size = new System.Drawing.Size(158, 29);
            this.cbAddOn3.TabIndex = 2;
            this.cbAddOn3.Text = "French fries";
            this.cbAddOn3.UseVisualStyleBackColor = true;
            this.cbAddOn3.UseWaitCursor = true;
            this.cbAddOn3.CheckedChanged += new System.EventHandler(this.cbAddOn3_CheckedChanged);
            // 
            // gbOrderTotal
            // 
            this.gbOrderTotal.Controls.Add(this.txtOrdertotal);
            this.gbOrderTotal.Controls.Add(this.txtTax);
            this.gbOrderTotal.Controls.Add(this.txtSubtotal);
            this.gbOrderTotal.Controls.Add(this.lblTotal);
            this.gbOrderTotal.Controls.Add(this.lblTax);
            this.gbOrderTotal.Controls.Add(this.lblSubtotal);
            this.gbOrderTotal.Location = new System.Drawing.Point(28, 357);
            this.gbOrderTotal.Name = "gbOrderTotal";
            this.gbOrderTotal.Size = new System.Drawing.Size(550, 354);
            this.gbOrderTotal.TabIndex = 2;
            this.gbOrderTotal.TabStop = false;
            this.gbOrderTotal.Text = "Order total";
            this.gbOrderTotal.UseWaitCursor = true;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Location = new System.Drawing.Point(35, 54);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(97, 25);
            this.lblSubtotal.TabIndex = 0;
            this.lblSubtotal.Text = "Subtotal:";
            this.lblSubtotal.UseWaitCursor = true;
            this.lblSubtotal.Click += new System.EventHandler(this.lblSubtotal_Click);
            // 
            // lblTax
            // 
            this.lblTax.AutoSize = true;
            this.lblTax.Location = new System.Drawing.Point(35, 120);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(135, 25);
            this.lblTax.TabIndex = 1;
            this.lblTax.Text = "Tax (7.75%):";
            this.lblTax.UseWaitCursor = true;
            this.lblTax.Click += new System.EventHandler(this.lblTax_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(35, 176);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(119, 25);
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "Order total:";
            this.lblTotal.UseWaitCursor = true;
            this.lblTotal.Click += new System.EventHandler(this.lblTotal_Click);
            // 
            // txtSubtotal
            // 
            this.txtSubtotal.Location = new System.Drawing.Point(192, 54);
            this.txtSubtotal.Name = "txtSubtotal";
            this.txtSubtotal.ReadOnly = true;
            this.txtSubtotal.Size = new System.Drawing.Size(100, 31);
            this.txtSubtotal.TabIndex = 3;
            this.txtSubtotal.UseWaitCursor = true;
            this.txtSubtotal.TextChanged += new System.EventHandler(this.txtSubtotal_TextChanged);
            // 
            // txtTax
            // 
            this.txtTax.Location = new System.Drawing.Point(192, 114);
            this.txtTax.Name = "txtTax";
            this.txtTax.ReadOnly = true;
            this.txtTax.Size = new System.Drawing.Size(100, 31);
            this.txtTax.TabIndex = 4;
            this.txtTax.UseWaitCursor = true;
            this.txtTax.TextChanged += new System.EventHandler(this.txtTax_TextChanged);
            // 
            // txtOrdertotal
            // 
            this.txtOrdertotal.Location = new System.Drawing.Point(192, 173);
            this.txtOrdertotal.Name = "txtOrdertotal";
            this.txtOrdertotal.ReadOnly = true;
            this.txtOrdertotal.Size = new System.Drawing.Size(100, 31);
            this.txtOrdertotal.TabIndex = 5;
            this.txtOrdertotal.UseWaitCursor = true;
            this.txtOrdertotal.TextChanged += new System.EventHandler(this.txtOrder_TextChanged);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(676, 497);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(132, 51);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.UseWaitCursor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnPlaseOrder
            // 
            this.btnPlaseOrder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPlaseOrder.Location = new System.Drawing.Point(676, 366);
            this.btnPlaseOrder.Name = "btnPlaseOrder";
            this.btnPlaseOrder.Size = new System.Drawing.Size(187, 59);
            this.btnPlaseOrder.TabIndex = 4;
            this.btnPlaseOrder.Text = "Plase Order";
            this.btnPlaseOrder.UseVisualStyleBackColor = true;
            this.btnPlaseOrder.Click += new System.EventHandler(this.btnPlaseOrder_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(993, 794);
            this.Controls.Add(this.btnPlaseOrder);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.gbOrderTotal);
            this.Controls.Add(this.gbAddOns);
            this.Controls.Add(this.gbMainCourse);
            this.Name = "Form1";
            this.Text = "Form1";
            this.UseWaitCursor = true;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbMainCourse.ResumeLayout(false);
            this.gbMainCourse.PerformLayout();
            this.gbAddOns.ResumeLayout(false);
            this.gbAddOns.PerformLayout();
            this.gbOrderTotal.ResumeLayout(false);
            this.gbOrderTotal.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbMainCourse;
        private System.Windows.Forms.RadioButton rbSalad;
        private System.Windows.Forms.RadioButton rbPizza;
        private System.Windows.Forms.RadioButton rbHamburger;
        private System.Windows.Forms.GroupBox gbAddOns;
        private System.Windows.Forms.CheckBox cbAddOn3;
        private System.Windows.Forms.CheckBox cbAddOn2;
        private System.Windows.Forms.CheckBox cbAddOn1;
        private System.Windows.Forms.GroupBox gbOrderTotal;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.TextBox txtOrdertotal;
        private System.Windows.Forms.TextBox txtTax;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnPlaseOrder;
    }
}

