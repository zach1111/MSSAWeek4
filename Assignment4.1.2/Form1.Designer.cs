namespace Assignment4._1._2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtFirstNumber = new TextBox();
            this.txtSecondNumber = new TextBox();
            this.txtResult = new TextBox();
            this.btnAdd = new Button();
            this.btnMultiply = new Button();
            this.btnSubtract = new Button();
            btnDivide = new Button();
            SuspendLayout();
            // 
            // txtFirstNumber
            // 
            this.txtFirstNumber.Location = new Point(139, 277);
            this.txtFirstNumber.Name = "txtFirstNumber";
            this.txtFirstNumber.Size = new Size(225, 43);
            this.txtFirstNumber.TabIndex = 0;
            // 
            // txtSecondNumber
            // 
            this.txtSecondNumber.Location = new Point(709, 277);
            this.txtSecondNumber.Name = "txtSecondNumber";
            this.txtSecondNumber.Size = new Size(225, 43);
            this.txtSecondNumber.TabIndex = 1;
            // 
            // txtResult
            // 
            this.txtResult.Location = new Point(338, 751);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new Size(225, 43);
            this.txtResult.TabIndex = 2;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new Point(175, 444);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new Size(169, 52);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "+";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnMultiply
            // 
            this.btnMultiply.Location = new Point(175, 545);
            this.btnMultiply.Name = "btnMultiply";
            this.btnMultiply.Size = new Size(169, 52);
            this.btnMultiply.TabIndex = 4;
            this.btnMultiply.Text = "*";
            this.btnMultiply.UseVisualStyleBackColor = true;
            // 
            // btnSubtract
            // 
            this.btnSubtract.Location = new Point(609, 444);
            this.btnSubtract.Name = "btnSubtract";
            this.btnSubtract.Size = new Size(169, 52);
            this.btnSubtract.TabIndex = 5;
            this.btnSubtract.Text = "-";
            this.btnSubtract.UseVisualStyleBackColor = true;
            // 
            // btnDivide
            // 
            btnDivide.Location = new Point(609, 545);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(169, 52);
            btnDivide.TabIndex = 6;
            btnDivide.Text = "/";
            btnDivide.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1093, 1008);
            Controls.Add(btnDivide);
            Controls.Add(this.btnSubtract);
            Controls.Add(this.btnMultiply);
            Controls.Add(this.btnAdd);
            Controls.Add(this.txtResult);
            Controls.Add(this.txtSecondNumber);
            Controls.Add(this.txtFirstNumber);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirstNumber;
        private TextBox txtSecondNumber;
        private TextBox txtResult;
        private Button btnAdd;
        private Button btnSubtract;
        private Button btnMultiply;
        private Button btnDivide;
    }
}
