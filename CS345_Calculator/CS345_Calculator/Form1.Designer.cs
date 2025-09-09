namespace CS345_Calculator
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
            button1 = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            labelValue = new Label();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button16 = new Button();
            button17 = new Button();
            button18 = new Button();
            button19 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 0, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(12, 121);
            button1.Name = "button1";
            button1.Size = new Size(147, 66);
            button1.TabIndex = 0;
            button1.Text = "AC";
            button1.UseVisualStyleBackColor = false;
            button1.Click += ac_button;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ButtonHighlight;
            textBox1.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(12, 12);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(601, 58);
            textBox1.TabIndex = 1;
            textBox1.TextAlign = HorizontalAlignment.Right;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(560, 81);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 2;
            label1.TextAlign = ContentAlignment.TopRight;
            label1.Click += label1_Click;
            // 
            // labelValue
            // 
            labelValue.Location = new Point(12, 81);
            labelValue.Name = "labelValue";
            labelValue.Size = new Size(601, 25);
            labelValue.TabIndex = 3;
            labelValue.Text = "0";
            labelValue.TextAlign = ContentAlignment.TopRight;
            // 
            // button2
            // 
            button2.Location = new Point(163, 121);
            button2.Name = "button2";
            button2.Size = new Size(147, 66);
            button2.TabIndex = 4;
            button2.Text = "<";
            button2.UseVisualStyleBackColor = true;
            button2.Click += back_buttonClick;
            // 
            // button3
            // 
            button3.Location = new Point(316, 121);
            button3.Name = "button3";
            button3.Size = new Size(147, 66);
            button3.TabIndex = 5;
            button3.Text = "+ / -";
            button3.UseVisualStyleBackColor = true;
            button3.Click += sign_buttonClick;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.Location = new Point(466, 121);
            button4.Name = "button4";
            button4.Size = new Size(147, 66);
            button4.TabIndex = 6;
            button4.Text = "/";
            button4.UseVisualStyleBackColor = true;
            button4.Click += division_buttonClick;
            // 
            // button5
            // 
            button5.Location = new Point(12, 204);
            button5.Name = "button5";
            button5.Size = new Size(147, 66);
            button5.TabIndex = 7;
            button5.Text = "7";
            button5.UseVisualStyleBackColor = true;
            button5.Click += seven_buttonClick;
            // 
            // button6
            // 
            button6.Location = new Point(12, 286);
            button6.Name = "button6";
            button6.Size = new Size(147, 66);
            button6.TabIndex = 8;
            button6.Text = "4";
            button6.UseVisualStyleBackColor = true;
            button6.Click += four_buttonClick;
            // 
            // button7
            // 
            button7.Location = new Point(12, 369);
            button7.Name = "button7";
            button7.Size = new Size(147, 66);
            button7.TabIndex = 9;
            button7.Text = "1";
            button7.UseVisualStyleBackColor = true;
            button7.Click += one_buttonClick;
            // 
            // button8
            // 
            button8.Location = new Point(12, 452);
            button8.Name = "button8";
            button8.Size = new Size(147, 66);
            button8.TabIndex = 10;
            button8.Text = "0";
            button8.UseVisualStyleBackColor = true;
            button8.Click += zero_buttonClick;
            // 
            // button9
            // 
            button9.Location = new Point(163, 204);
            button9.Name = "button9";
            button9.Size = new Size(147, 66);
            button9.TabIndex = 11;
            button9.Text = "8";
            button9.UseVisualStyleBackColor = true;
            button9.Click += eight_buttonClick;
            // 
            // button10
            // 
            button10.Location = new Point(316, 204);
            button10.Name = "button10";
            button10.Size = new Size(147, 66);
            button10.TabIndex = 12;
            button10.Text = "9";
            button10.UseVisualStyleBackColor = true;
            button10.Click += nine_buttonClick;
            // 
            // button11
            // 
            button11.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button11.Location = new Point(466, 204);
            button11.Name = "button11";
            button11.Size = new Size(147, 66);
            button11.TabIndex = 13;
            button11.Text = "x";
            button11.UseVisualStyleBackColor = true;
            button11.Click += multiplication_buttonClick;
            // 
            // button12
            // 
            button12.Location = new Point(163, 286);
            button12.Name = "button12";
            button12.Size = new Size(147, 66);
            button12.TabIndex = 14;
            button12.Text = "5";
            button12.UseVisualStyleBackColor = true;
            button12.Click += five_buttonClick;
            // 
            // button13
            // 
            button13.Location = new Point(316, 286);
            button13.Name = "button13";
            button13.Size = new Size(147, 66);
            button13.TabIndex = 15;
            button13.Text = "6";
            button13.UseVisualStyleBackColor = true;
            button13.Click += six_buttonClick;
            // 
            // button14
            // 
            button14.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button14.Location = new Point(466, 286);
            button14.Name = "button14";
            button14.Size = new Size(147, 66);
            button14.TabIndex = 16;
            button14.Text = "-";
            button14.UseVisualStyleBackColor = true;
            button14.Click += minus_buttonClicked;
            // 
            // button15
            // 
            button15.Location = new Point(163, 369);
            button15.Name = "button15";
            button15.Size = new Size(147, 66);
            button15.TabIndex = 17;
            button15.Text = "2";
            button15.UseVisualStyleBackColor = true;
            button15.Click += two_buttonClick;
            // 
            // button16
            // 
            button16.Location = new Point(316, 369);
            button16.Name = "button16";
            button16.Size = new Size(147, 66);
            button16.TabIndex = 18;
            button16.Text = "3";
            button16.UseVisualStyleBackColor = true;
            button16.Click += three_buttonClick;
            // 
            // button17
            // 
            button17.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button17.Location = new Point(466, 369);
            button17.Name = "button17";
            button17.Size = new Size(147, 66);
            button17.TabIndex = 19;
            button17.Text = "+";
            button17.UseVisualStyleBackColor = true;
            button17.Click += add_buttonClick;
            // 
            // button18
            // 
            button18.Location = new Point(163, 452);
            button18.Name = "button18";
            button18.Size = new Size(147, 66);
            button18.TabIndex = 20;
            button18.Text = ".";
            button18.UseVisualStyleBackColor = true;
            button18.Click += decimalpoint_buttonClick;
            // 
            // button19
            // 
            button19.BackColor = Color.Green;
            button19.ForeColor = SystemColors.ButtonHighlight;
            button19.Location = new Point(316, 452);
            button19.Name = "button19";
            button19.Size = new Size(297, 66);
            button19.TabIndex = 21;
            button19.Text = "=";
            button19.UseVisualStyleBackColor = false;
            button19.Click += equals_buttonClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(625, 533);
            Controls.Add(button19);
            Controls.Add(button18);
            Controls.Add(button17);
            Controls.Add(button16);
            Controls.Add(button15);
            Controls.Add(button14);
            Controls.Add(button13);
            Controls.Add(button12);
            Controls.Add(button11);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(labelValue);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(button1);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            Text = "PincaCalculator";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textBox1;
        private Label label1;
        private Label labelValue;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button16;
        private Button button17;
        private Button button18;
        private Button button19;
    }
}
