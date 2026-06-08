namespace Calculator_App
{
    partial class Application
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
            ResultBox = new TextBox();
            numBtn7 = new Button();
            numBtn8 = new Button();
            numBtn9 = new Button();
            btnAdd = new Button();
            btnSubtract = new Button();
            numBtn6 = new Button();
            numBtn5 = new Button();
            numBtn4 = new Button();
            btnMultiply = new Button();
            numBtn3 = new Button();
            numBtn2 = new Button();
            numBtn1 = new Button();
            btnDivide = new Button();
            numBtn0 = new Button();
            btnCloseParenthesis = new Button();
            btnOpenParenthesis = new Button();
            btnEquals = new Button();
            btnDecimal = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // ResultBox
            // 
            ResultBox.BackColor = Color.FromArgb(45, 45, 45);
            ResultBox.BorderStyle = BorderStyle.None;
            ResultBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ResultBox.ForeColor = Color.WhiteSmoke;
            ResultBox.Location = new Point(7, 12);
            ResultBox.Multiline = true;
            ResultBox.Name = "ResultBox";
            ResultBox.ReadOnly = true;
            ResultBox.Size = new Size(294, 57);
            ResultBox.TabIndex = 0;
            // 
            // numBtn7
            // 
            numBtn7.BackColor = Color.FromArgb(58, 58, 58);
            numBtn7.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            numBtn7.FlatAppearance.BorderSize = 0;
            numBtn7.FlatStyle = FlatStyle.Flat;
            numBtn7.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn7.ForeColor = Color.WhiteSmoke;
            numBtn7.Location = new Point(7, 96);
            numBtn7.Name = "numBtn7";
            numBtn7.Size = new Size(58, 54);
            numBtn7.TabIndex = 1;
            numBtn7.Text = "7";
            numBtn7.UseVisualStyleBackColor = false;
            numBtn7.Click += btnNumber_Click;
            // 
            // numBtn8
            // 
            numBtn8.BackColor = Color.FromArgb(58, 58, 58);
            numBtn8.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            numBtn8.FlatAppearance.BorderSize = 0;
            numBtn8.FlatStyle = FlatStyle.Flat;
            numBtn8.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn8.ForeColor = Color.WhiteSmoke;
            numBtn8.Location = new Point(86, 96);
            numBtn8.Name = "numBtn8";
            numBtn8.Size = new Size(58, 54);
            numBtn8.TabIndex = 2;
            numBtn8.Text = "8";
            numBtn8.UseVisualStyleBackColor = false;
            numBtn8.Click += btnNumber_Click;
            // 
            // numBtn9
            // 
            numBtn9.BackColor = Color.FromArgb(58, 58, 58);
            numBtn9.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            numBtn9.FlatAppearance.BorderSize = 0;
            numBtn9.FlatStyle = FlatStyle.Flat;
            numBtn9.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn9.ForeColor = Color.WhiteSmoke;
            numBtn9.Location = new Point(163, 96);
            numBtn9.Name = "numBtn9";
            numBtn9.Size = new Size(58, 54);
            numBtn9.TabIndex = 3;
            numBtn9.Text = "9";
            numBtn9.UseVisualStyleBackColor = false;
            numBtn9.Click += btnNumber_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(255, 149, 0);
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(243, 96);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(58, 54);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnNumber_Click;
            // 
            // btnSubtract
            // 
            btnSubtract.BackColor = Color.FromArgb(255, 149, 0);
            btnSubtract.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            btnSubtract.FlatAppearance.BorderSize = 0;
            btnSubtract.FlatStyle = FlatStyle.Flat;
            btnSubtract.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubtract.Location = new Point(243, 166);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(58, 54);
            btnSubtract.TabIndex = 8;
            btnSubtract.Text = "-";
            btnSubtract.UseVisualStyleBackColor = false;
            btnSubtract.Click += btnNumber_Click;
            // 
            // numBtn6
            // 
            numBtn6.BackColor = Color.FromArgb(58, 58, 58);
            numBtn6.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            numBtn6.FlatAppearance.BorderSize = 0;
            numBtn6.FlatStyle = FlatStyle.Flat;
            numBtn6.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn6.ForeColor = Color.WhiteSmoke;
            numBtn6.Location = new Point(163, 166);
            numBtn6.Name = "numBtn6";
            numBtn6.Size = new Size(58, 54);
            numBtn6.TabIndex = 7;
            numBtn6.Text = "6";
            numBtn6.UseVisualStyleBackColor = false;
            numBtn6.Click += btnNumber_Click;
            // 
            // numBtn5
            // 
            numBtn5.BackColor = Color.FromArgb(58, 58, 58);
            numBtn5.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            numBtn5.FlatAppearance.BorderSize = 0;
            numBtn5.FlatStyle = FlatStyle.Flat;
            numBtn5.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn5.ForeColor = Color.WhiteSmoke;
            numBtn5.Location = new Point(86, 166);
            numBtn5.Name = "numBtn5";
            numBtn5.Size = new Size(58, 54);
            numBtn5.TabIndex = 6;
            numBtn5.Text = "5";
            numBtn5.UseVisualStyleBackColor = false;
            numBtn5.Click += btnNumber_Click;
            // 
            // numBtn4
            // 
            numBtn4.BackColor = Color.FromArgb(58, 58, 58);
            numBtn4.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            numBtn4.FlatAppearance.BorderSize = 0;
            numBtn4.FlatStyle = FlatStyle.Flat;
            numBtn4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn4.ForeColor = Color.WhiteSmoke;
            numBtn4.Location = new Point(7, 166);
            numBtn4.Name = "numBtn4";
            numBtn4.Size = new Size(58, 54);
            numBtn4.TabIndex = 5;
            numBtn4.Text = "4";
            numBtn4.UseVisualStyleBackColor = false;
            numBtn4.Click += btnNumber_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.BackColor = Color.FromArgb(255, 149, 0);
            btnMultiply.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            btnMultiply.FlatAppearance.BorderSize = 0;
            btnMultiply.FlatStyle = FlatStyle.Flat;
            btnMultiply.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMultiply.Location = new Point(243, 238);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(58, 54);
            btnMultiply.TabIndex = 12;
            btnMultiply.Text = "*";
            btnMultiply.UseVisualStyleBackColor = false;
            btnMultiply.Click += btnNumber_Click;
            // 
            // numBtn3
            // 
            numBtn3.BackColor = Color.FromArgb(58, 58, 58);
            numBtn3.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            numBtn3.FlatAppearance.BorderSize = 0;
            numBtn3.FlatStyle = FlatStyle.Flat;
            numBtn3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn3.ForeColor = Color.WhiteSmoke;
            numBtn3.Location = new Point(163, 238);
            numBtn3.Name = "numBtn3";
            numBtn3.Size = new Size(58, 54);
            numBtn3.TabIndex = 11;
            numBtn3.Text = "3";
            numBtn3.UseVisualStyleBackColor = false;
            numBtn3.Click += btnNumber_Click;
            // 
            // numBtn2
            // 
            numBtn2.BackColor = Color.FromArgb(58, 58, 58);
            numBtn2.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            numBtn2.FlatAppearance.BorderSize = 0;
            numBtn2.FlatStyle = FlatStyle.Flat;
            numBtn2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn2.ForeColor = Color.WhiteSmoke;
            numBtn2.Location = new Point(86, 238);
            numBtn2.Name = "numBtn2";
            numBtn2.Size = new Size(58, 54);
            numBtn2.TabIndex = 10;
            numBtn2.Text = "2";
            numBtn2.UseVisualStyleBackColor = false;
            numBtn2.Click += btnNumber_Click;
            // 
            // numBtn1
            // 
            numBtn1.BackColor = Color.FromArgb(58, 58, 58);
            numBtn1.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            numBtn1.FlatAppearance.BorderSize = 0;
            numBtn1.FlatStyle = FlatStyle.Flat;
            numBtn1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn1.ForeColor = Color.WhiteSmoke;
            numBtn1.Location = new Point(7, 238);
            numBtn1.Name = "numBtn1";
            numBtn1.Size = new Size(58, 54);
            numBtn1.TabIndex = 9;
            numBtn1.Text = "1";
            numBtn1.UseVisualStyleBackColor = false;
            numBtn1.Click += btnNumber_Click;
            // 
            // btnDivide
            // 
            btnDivide.BackColor = Color.FromArgb(255, 149, 0);
            btnDivide.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            btnDivide.FlatAppearance.BorderSize = 0;
            btnDivide.FlatStyle = FlatStyle.Flat;
            btnDivide.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDivide.Location = new Point(243, 308);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(58, 54);
            btnDivide.TabIndex = 16;
            btnDivide.Text = "/";
            btnDivide.UseVisualStyleBackColor = false;
            btnDivide.Click += btnNumber_Click;
            // 
            // numBtn0
            // 
            numBtn0.BackColor = Color.FromArgb(58, 58, 58);
            numBtn0.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            numBtn0.FlatAppearance.BorderSize = 0;
            numBtn0.FlatStyle = FlatStyle.Flat;
            numBtn0.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn0.ForeColor = Color.WhiteSmoke;
            numBtn0.Location = new Point(163, 308);
            numBtn0.Name = "numBtn0";
            numBtn0.Size = new Size(58, 54);
            numBtn0.TabIndex = 15;
            numBtn0.Text = "0";
            numBtn0.UseVisualStyleBackColor = false;
            numBtn0.Click += btnNumber_Click;
            // 
            // btnCloseParenthesis
            // 
            btnCloseParenthesis.BackColor = Color.FromArgb(58, 58, 58);
            btnCloseParenthesis.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            btnCloseParenthesis.FlatAppearance.BorderSize = 0;
            btnCloseParenthesis.FlatStyle = FlatStyle.Flat;
            btnCloseParenthesis.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCloseParenthesis.Location = new Point(86, 308);
            btnCloseParenthesis.Name = "btnCloseParenthesis";
            btnCloseParenthesis.Size = new Size(58, 54);
            btnCloseParenthesis.TabIndex = 14;
            btnCloseParenthesis.Text = ")";
            btnCloseParenthesis.UseVisualStyleBackColor = false;
            btnCloseParenthesis.Click += btnNumber_Click;
            // 
            // btnOpenParenthesis
            // 
            btnOpenParenthesis.BackColor = Color.FromArgb(58, 58, 58);
            btnOpenParenthesis.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            btnOpenParenthesis.FlatAppearance.BorderSize = 0;
            btnOpenParenthesis.FlatStyle = FlatStyle.Flat;
            btnOpenParenthesis.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOpenParenthesis.Location = new Point(7, 308);
            btnOpenParenthesis.Name = "btnOpenParenthesis";
            btnOpenParenthesis.Size = new Size(58, 54);
            btnOpenParenthesis.TabIndex = 13;
            btnOpenParenthesis.Text = "(";
            btnOpenParenthesis.UseVisualStyleBackColor = false;
            btnOpenParenthesis.Click += btnNumber_Click;
            // 
            // btnEquals
            // 
            btnEquals.BackColor = Color.FromArgb(255, 149, 0);
            btnEquals.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            btnEquals.FlatAppearance.BorderSize = 0;
            btnEquals.FlatStyle = FlatStyle.Flat;
            btnEquals.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEquals.Location = new Point(163, 381);
            btnEquals.Name = "btnEquals";
            btnEquals.Size = new Size(135, 54);
            btnEquals.TabIndex = 19;
            btnEquals.Text = "=";
            btnEquals.UseVisualStyleBackColor = false;
            btnEquals.Click += btnEquals_Click;
            // 
            // btnDecimal
            // 
            btnDecimal.BackColor = Color.FromArgb(58, 58, 58);
            btnDecimal.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            btnDecimal.FlatAppearance.BorderSize = 0;
            btnDecimal.FlatStyle = FlatStyle.Flat;
            btnDecimal.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDecimal.Location = new Point(86, 381);
            btnDecimal.Name = "btnDecimal";
            btnDecimal.Size = new Size(58, 54);
            btnDecimal.TabIndex = 18;
            btnDecimal.Text = ".";
            btnDecimal.UseVisualStyleBackColor = false;
            btnDecimal.Click += btnNumber_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(217, 83, 79);
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(7, 381);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(58, 54);
            btnClear.TabIndex = 17;
            btnClear.Text = "CE";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += ClearEntry;
            // 
            // Application
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 30);
            ClientSize = new Size(310, 456);
            Controls.Add(btnEquals);
            Controls.Add(btnDecimal);
            Controls.Add(btnClear);
            Controls.Add(btnDivide);
            Controls.Add(numBtn0);
            Controls.Add(btnCloseParenthesis);
            Controls.Add(btnOpenParenthesis);
            Controls.Add(btnMultiply);
            Controls.Add(numBtn3);
            Controls.Add(numBtn2);
            Controls.Add(numBtn1);
            Controls.Add(btnSubtract);
            Controls.Add(numBtn6);
            Controls.Add(numBtn5);
            Controls.Add(numBtn4);
            Controls.Add(btnAdd);
            Controls.Add(numBtn9);
            Controls.Add(numBtn8);
            Controls.Add(numBtn7);
            Controls.Add(ResultBox);
            Name = "Application";
            Text = "Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox ResultBox;
        private Button numBtn7;
        private Button numBtn8;
        private Button numBtn9;
        private Button btnAdd;
        private Button btnSubtract;
        private Button numBtn6;
        private Button numBtn5;
        private Button numBtn4;
        private Button btnMultiply;
        private Button numBtn3;
        private Button numBtn2;
        private Button numBtn1;
        private Button btnDivide;
        private Button numBtn0;
        private Button btnCloseParenthesis;
        private Button btnOpenParenthesis;
        private Button btnEquals;
        private Button btnDecimal;
        private Button btnClear;
    }
}
