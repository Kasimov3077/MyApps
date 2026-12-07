namespace MyApps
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
            tabControl1 = new TabControl();
            tabPage3 = new TabPage();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnC = new Button();
            btnPlus = new Button();
            btnEq = new Button();
            btnDot = new Button();
            btn0 = new Button();
            btnMinus = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btnMul = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btnDiv = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            txtDisplay = new TextBox();
            tabControl1.SuspendLayout();
            tabPage3.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(984, 611);
            tabControl1.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(tableLayoutPanel1);
            tabPage3.Controls.Add(txtDisplay);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(976, 583);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Калькулятор";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btnC, 0, 4);
            tableLayoutPanel1.Controls.Add(btnPlus, 3, 3);
            tableLayoutPanel1.Controls.Add(btnEq, 2, 3);
            tableLayoutPanel1.Controls.Add(btnDot, 1, 3);
            tableLayoutPanel1.Controls.Add(btn0, 0, 3);
            tableLayoutPanel1.Controls.Add(btnMinus, 3, 2);
            tableLayoutPanel1.Controls.Add(btn3, 2, 2);
            tableLayoutPanel1.Controls.Add(btn2, 1, 2);
            tableLayoutPanel1.Controls.Add(btn1, 0, 2);
            tableLayoutPanel1.Controls.Add(btnMul, 3, 1);
            tableLayoutPanel1.Controls.Add(btn6, 2, 1);
            tableLayoutPanel1.Controls.Add(btn5, 1, 1);
            tableLayoutPanel1.Controls.Add(btn4, 0, 1);
            tableLayoutPanel1.Controls.Add(btnDiv, 3, 0);
            tableLayoutPanel1.Controls.Add(btn9, 2, 0);
            tableLayoutPanel1.Controls.Add(btn8, 1, 0);
            tableLayoutPanel1.Controls.Add(btn7, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 53);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Size = new Size(970, 527);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // btnC
            // 
            tableLayoutPanel1.SetColumnSpan(btnC, 4);
            btnC.Dock = DockStyle.Fill;
            btnC.Font = new Font("Segoe UI", 14F);
            btnC.Location = new Point(3, 423);
            btnC.Name = "btnC";
            btnC.Size = new Size(964, 101);
            btnC.TabIndex = 16;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = true;
            btnC.Click += btnC_Click;
            // 
            // btnPlus
            // 
            btnPlus.Dock = DockStyle.Fill;
            btnPlus.Font = new Font("Segoe UI", 14F);
            btnPlus.Location = new Point(729, 318);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(238, 99);
            btnPlus.TabIndex = 15;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = true;
            btnPlus.Click += btnPlus_Click;
            // 
            // btnEq
            // 
            btnEq.Dock = DockStyle.Fill;
            btnEq.Font = new Font("Segoe UI", 14F);
            btnEq.Location = new Point(487, 318);
            btnEq.Name = "btnEq";
            btnEq.Size = new Size(236, 99);
            btnEq.TabIndex = 14;
            btnEq.Text = "=";
            btnEq.UseVisualStyleBackColor = true;
            btnEq.Click += btnEq_Click;
            // 
            // btnDot
            // 
            btnDot.Dock = DockStyle.Fill;
            btnDot.Font = new Font("Segoe UI", 14F);
            btnDot.Location = new Point(245, 318);
            btnDot.Name = "btnDot";
            btnDot.Size = new Size(236, 99);
            btnDot.TabIndex = 13;
            btnDot.Text = ",";
            btnDot.UseVisualStyleBackColor = true;
            btnDot.Click += btnDot_Click;
            // 
            // btn0
            // 
            btn0.Dock = DockStyle.Fill;
            btn0.Font = new Font("Segoe UI", 14F);
            btn0.Location = new Point(3, 318);
            btn0.Name = "btn0";
            btn0.Size = new Size(236, 99);
            btn0.TabIndex = 12;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += Digit_Click;
            // 
            // btnMinus
            // 
            btnMinus.Dock = DockStyle.Fill;
            btnMinus.Font = new Font("Segoe UI", 14F);
            btnMinus.Location = new Point(729, 213);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(238, 99);
            btnMinus.TabIndex = 11;
            btnMinus.Text = "\t-";
            btnMinus.UseVisualStyleBackColor = true;
            btnMinus.Click += btnMinus_Click;
            // 
            // btn3
            // 
            btn3.Dock = DockStyle.Fill;
            btn3.Font = new Font("Segoe UI", 14F);
            btn3.Location = new Point(487, 213);
            btn3.Name = "btn3";
            btn3.Size = new Size(236, 99);
            btn3.TabIndex = 10;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += Digit_Click;
            // 
            // btn2
            // 
            btn2.Dock = DockStyle.Fill;
            btn2.Font = new Font("Segoe UI", 14F);
            btn2.Location = new Point(245, 213);
            btn2.Name = "btn2";
            btn2.Size = new Size(236, 99);
            btn2.TabIndex = 9;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += Digit_Click;
            // 
            // btn1
            // 
            btn1.Dock = DockStyle.Fill;
            btn1.Font = new Font("Segoe UI", 14F);
            btn1.Location = new Point(3, 213);
            btn1.Name = "btn1";
            btn1.Size = new Size(236, 99);
            btn1.TabIndex = 8;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += Digit_Click;
            // 
            // btnMul
            // 
            btnMul.Dock = DockStyle.Fill;
            btnMul.Font = new Font("Segoe UI", 14F);
            btnMul.Location = new Point(729, 108);
            btnMul.Name = "btnMul";
            btnMul.Size = new Size(238, 99);
            btnMul.TabIndex = 7;
            btnMul.Text = "×";
            btnMul.UseVisualStyleBackColor = true;
            btnMul.Click += btnMul_Click;
            // 
            // btn6
            // 
            btn6.Dock = DockStyle.Fill;
            btn6.Font = new Font("Segoe UI", 14F);
            btn6.Location = new Point(487, 108);
            btn6.Name = "btn6";
            btn6.Size = new Size(236, 99);
            btn6.TabIndex = 6;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += Digit_Click;
            // 
            // btn5
            // 
            btn5.Dock = DockStyle.Fill;
            btn5.Font = new Font("Segoe UI", 14F);
            btn5.Location = new Point(245, 108);
            btn5.Name = "btn5";
            btn5.Size = new Size(236, 99);
            btn5.TabIndex = 5;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += Digit_Click;
            // 
            // btn4
            // 
            btn4.Dock = DockStyle.Fill;
            btn4.Font = new Font("Segoe UI", 14F);
            btn4.Location = new Point(3, 108);
            btn4.Name = "btn4";
            btn4.Size = new Size(236, 99);
            btn4.TabIndex = 4;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += Digit_Click;
            // 
            // btnDiv
            // 
            btnDiv.Dock = DockStyle.Fill;
            btnDiv.Font = new Font("Segoe UI", 14F);
            btnDiv.Location = new Point(729, 3);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(238, 99);
            btnDiv.TabIndex = 3;
            btnDiv.Text = "÷";
            btnDiv.UseVisualStyleBackColor = true;
            btnDiv.Click += btnDiv_Click;
            // 
            // btn9
            // 
            btn9.Dock = DockStyle.Fill;
            btn9.Font = new Font("Segoe UI", 14F);
            btn9.Location = new Point(487, 3);
            btn9.Name = "btn9";
            btn9.Size = new Size(236, 99);
            btn9.TabIndex = 2;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += Digit_Click;
            // 
            // btn8
            // 
            btn8.Dock = DockStyle.Fill;
            btn8.Font = new Font("Segoe UI", 14F);
            btn8.Location = new Point(245, 3);
            btn8.Name = "btn8";
            btn8.Size = new Size(236, 99);
            btn8.TabIndex = 1;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += Digit_Click;
            // 
            // btn7
            // 
            btn7.Dock = DockStyle.Fill;
            btn7.Font = new Font("Segoe UI", 14F);
            btn7.Location = new Point(3, 3);
            btn7.Name = "btn7";
            btn7.Size = new Size(236, 99);
            btn7.TabIndex = 0;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += Digit_Click;
            // 
            // txtDisplay
            // 
            txtDisplay.Dock = DockStyle.Top;
            txtDisplay.Font = new Font("Segoe UI", 24F);
            txtDisplay.Location = new Point(3, 3);
            txtDisplay.Name = "txtDisplay";
            txtDisplay.ReadOnly = true;
            txtDisplay.Size = new Size(970, 50);
            txtDisplay.TabIndex = 0;
            txtDisplay.Text = "0";
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 611);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage3;
        private TextBox txtDisplay;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnPlus;
        private Button btnEq;
        private Button btnDot;
        private Button btn0;
        private Button btnMinus;
        private Button btn3;
        private Button btn2;
        private Button btn1;
        private Button btnMul;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btnDiv;
        private Button btn9;
        private Button btn8;
        private Button btn7;
        private Button btnC;
    }
}
