namespace PayCalculator
{
    partial class PayCalculator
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
            CalculateBtn = new Button();
            ClearBtn = new Button();
            exitbtn = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            FullName = new TextBox();
            label4 = new Label();
            SSN = new TextBox();
            Hours = new TextBox();
            HourlyRate = new ComboBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            Net = new TextBox();
            Tax = new TextBox();
            Insurance = new TextBox();
            Gross = new TextBox();
            SuspendLayout();
            // 
            // CalculateBtn
            // 
            CalculateBtn.Enabled = false;
            CalculateBtn.Location = new Point(21, 210);
            CalculateBtn.Name = "CalculateBtn";
            CalculateBtn.Size = new Size(75, 23);
            CalculateBtn.TabIndex = 0;
            CalculateBtn.Text = "Calculate";
            CalculateBtn.UseVisualStyleBackColor = true;
            CalculateBtn.Click += CalculateBtn_Click;
            // 
            // ClearBtn
            // 
            ClearBtn.Location = new Point(102, 211);
            ClearBtn.Name = "ClearBtn";
            ClearBtn.Size = new Size(75, 23);
            ClearBtn.TabIndex = 1;
            ClearBtn.Text = "Clear";
            ClearBtn.UseVisualStyleBackColor = true;
            // 
            // exitbtn
            // 
            exitbtn.Location = new Point(391, 210);
            exitbtn.Name = "exitbtn";
            exitbtn.Size = new Size(75, 23);
            exitbtn.TabIndex = 2;
            exitbtn.Text = "Exit";
            exitbtn.UseVisualStyleBackColor = true;
            exitbtn.Click += exitbtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 33);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 3;
            label1.Text = "Full name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 79);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 4;
            label2.Text = "SSN:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 128);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 5;
            label3.Text = "Hourly rate:";
            // 
            // FullName
            // 
            FullName.Location = new Point(102, 25);
            FullName.Name = "FullName";
            FullName.Size = new Size(170, 23);
            FullName.TabIndex = 6;
            FullName.TextChanged += FullName_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 171);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 7;
            label4.Text = "Hours:";
            // 
            // SSN
            // 
            SSN.Location = new Point(102, 71);
            SSN.Name = "SSN";
            SSN.Size = new Size(170, 23);
            SSN.TabIndex = 8;
            SSN.TextChanged += SSN_TextChanged;
            // 
            // Hours
            // 
            Hours.Location = new Point(102, 163);
            Hours.Name = "Hours";
            Hours.Size = new Size(170, 23);
            Hours.TabIndex = 10;
            Hours.TextChanged += Hours_TextChanged;
            // 
            // HourlyRate
            // 
            HourlyRate.DropDownStyle = ComboBoxStyle.DropDownList;
            HourlyRate.FormattingEnabled = true;
            HourlyRate.Items.AddRange(new object[] { "$10.00", "$12.50", "$15.00", "$17.50", "$20.00" });
            HourlyRate.Location = new Point(102, 120);
            HourlyRate.Name = "HourlyRate";
            HourlyRate.Size = new Size(170, 23);
            HourlyRate.TabIndex = 11;
            HourlyRate.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(293, 33);
            label5.Name = "label5";
            label5.Size = new Size(39, 15);
            label5.TabIndex = 12;
            label5.Text = "Gross:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(293, 79);
            label6.Name = "label6";
            label6.Size = new Size(61, 15);
            label6.TabIndex = 13;
            label6.Text = "Insurance:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(293, 128);
            label7.Name = "label7";
            label7.Size = new Size(27, 15);
            label7.TabIndex = 14;
            label7.Text = "Tax:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(293, 171);
            label8.Name = "label8";
            label8.Size = new Size(51, 15);
            label8.TabIndex = 15;
            label8.Text = "Net pay:";
            // 
            // Net
            // 
            Net.Enabled = false;
            Net.Location = new Point(366, 163);
            Net.Name = "Net";
            Net.Size = new Size(100, 23);
            Net.TabIndex = 16;
            // 
            // Tax
            // 
            Tax.Enabled = false;
            Tax.Location = new Point(366, 120);
            Tax.Name = "Tax";
            Tax.Size = new Size(100, 23);
            Tax.TabIndex = 17;
            // 
            // Insurance
            // 
            Insurance.Enabled = false;
            Insurance.Location = new Point(366, 71);
            Insurance.Name = "Insurance";
            Insurance.Size = new Size(100, 23);
            Insurance.TabIndex = 18;
            // 
            // Gross
            // 
            Gross.Enabled = false;
            Gross.Location = new Point(366, 25);
            Gross.Name = "Gross";
            Gross.Size = new Size(100, 23);
            Gross.TabIndex = 19;
            // 
            // PayCalculator
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(489, 246);
            Controls.Add(Gross);
            Controls.Add(Insurance);
            Controls.Add(Tax);
            Controls.Add(Net);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(HourlyRate);
            Controls.Add(Hours);
            Controls.Add(SSN);
            Controls.Add(label4);
            Controls.Add(FullName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(exitbtn);
            Controls.Add(ClearBtn);
            Controls.Add(CalculateBtn);
            Name = "PayCalculator";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button CalculateBtn;
        private Button ClearBtn;
        private Button exitbtn;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox FullName;
        private Label label4;
        private TextBox SSN;
        private TextBox Hours;
        private ComboBox HourlyRate;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox Net;
        private TextBox Tax;
        private TextBox Insurance;
        private TextBox Gross;
    }
}
