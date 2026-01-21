namespace gf4452s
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
            textBox1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            button2 = new Button();
            label5 = new Label();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Wheat;
            textBox1.Font = new Font("Calibri", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            textBox1.Location = new Point(368, 10);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(273, 43);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(19, 11);
            label1.Name = "label1";
            label1.Size = new Size(160, 36);
            label1.TabIndex = 1;
            label1.Text = "ilość waluty";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Impact", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(19, 60);
            label2.Name = "label2";
            label2.Size = new Size(225, 36);
            label2.TabIndex = 2;
            label2.Text = "pierwsza waluta";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Impact", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(19, 107);
            label3.Name = "label3";
            label3.Size = new Size(184, 36);
            label3.TabIndex = 3;
            label3.Text = "druga waluta";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Impact", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(19, 151);
            label4.Name = "label4";
            label4.Size = new Size(272, 36);
            label4.TabIndex = 4;
            label4.Text = "ilość skonwertowana";
            label4.Click += label4_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Impact", 18F, FontStyle.Regular, GraphicsUnit.Point, 238);
            button2.Location = new Point(216, 283);
            button2.Name = "button2";
            button2.Size = new Size(210, 66);
            button2.TabIndex = 6;
            button2.Text = "konwertuj";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label5
            // 
            label5.BackColor = Color.IndianRed;
            label5.BorderStyle = BorderStyle.FixedSingle;
            label5.Font = new Font("Calibri", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label5.Location = new Point(368, 152);
            label5.Name = "label5";
            label5.Size = new Size(273, 43);
            label5.TabIndex = 7;
            label5.Click += label5_Click;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Calibri", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            comboBox1.FormattingEnabled = true;
            comboBox1.ItemHeight = 15;
            comboBox1.Items.AddRange(new object[] { "EUR - Euro", "MXN -  Peso meksykańskie", "LUF - Franki luxenburskie", "PLN - Polski złoty" });
            comboBox1.Location = new Point(368, 71);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(273, 23);
            comboBox1.TabIndex = 8;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBox2
            // 
            comboBox2.BackColor = SystemColors.Window;
            comboBox2.Font = new Font("Calibri", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "EUR - Euro", "MXN  Peso meksykańskie", "LUF - Franki luxenburskie", "PLN - Polski złoty" });
            comboBox2.Location = new Point(368, 118);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(273, 23);
            comboBox2.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 361);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(label5);
            Controls.Add(button2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "X";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button button2;
        private Label label5;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
    }
}
