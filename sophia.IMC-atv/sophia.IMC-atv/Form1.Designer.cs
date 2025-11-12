namespace sophia.IMC_atv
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
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            Situacao1 = new Label();
            txtIMC = new TextBox();
            txtPeso = new TextBox();
            txtAltura = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            btnE = new Button();
            btnD = new Button();
            btn0 = new Button();
            btnV = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(Situacao1);
            panel1.Controls.Add(txtIMC);
            panel1.Controls.Add(txtPeso);
            panel1.Controls.Add(txtAltura);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(320, 212);
            panel1.TabIndex = 0;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.icons8_height_64;
            pictureBox2.Location = new Point(30, 110);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(36, 42);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 12;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_scale_50;
            pictureBox1.Location = new Point(30, 63);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(36, 42);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Situacao1
            // 
            Situacao1.AutoSize = true;
            Situacao1.BackColor = Color.Transparent;
            Situacao1.Font = new Font("Verdana", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Situacao1.ForeColor = Color.DimGray;
            Situacao1.Location = new Point(14, 180);
            Situacao1.Name = "Situacao1";
            Situacao1.Size = new Size(104, 23);
            Situacao1.TabIndex = 10;
            Situacao1.Text = "Situação";
            Situacao1.Click += label8_Click;
            // 
            // txtIMC
            // 
            txtIMC.Location = new Point(128, 151);
            txtIMC.Name = "txtIMC";
            txtIMC.Size = new Size(76, 23);
            txtIMC.TabIndex = 9;
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(128, 77);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(76, 23);
            txtPeso.TabIndex = 8;
            txtPeso.TextChanged += textBox2_TextChanged;
            txtPeso.Enter += txtPeso_Enter;
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(128, 115);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(76, 23);
            txtAltura.TabIndex = 7;
            txtAltura.TextChanged += textBox1_TextChanged;
            txtAltura.Enter += txtAltura_Enter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Verdana", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DimGray;
            label7.Location = new Point(210, 84);
            label7.Name = "label7";
            label7.Size = new Size(24, 16);
            label7.TabIndex = 6;
            label7.Text = "kg";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Verdana", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DimGray;
            label6.Location = new Point(210, 117);
            label6.Name = "label6";
            label6.Size = new Size(21, 16);
            label6.TabIndex = 5;
            label6.Text = "m";
            label6.Click += label6_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Verdana", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(87, 153);
            label5.Name = "label5";
            label5.Size = new Size(35, 16);
            label5.TabIndex = 4;
            label5.Text = "IMC";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Verdana", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(72, 117);
            label4.Name = "label4";
            label4.Size = new Size(50, 16);
            label4.TabIndex = 3;
            label4.Text = "Altura";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Verdana", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(80, 79);
            label3.Name = "label3";
            label3.Size = new Size(42, 16);
            label3.TabIndex = 2;
            label3.Text = "Peso";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Verdana", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(64, 34);
            label2.Name = "label2";
            label2.Size = new Size(194, 16);
            label2.TabIndex = 1;
            label2.Text = "Informe seu Peso e Altura";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(41, 9);
            label1.Name = "label1";
            label1.Size = new Size(238, 25);
            label1.TabIndex = 0;
            label1.Text = "Cálculadora de IMC";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(btnE);
            panel2.Controls.Add(btnD);
            panel2.Controls.Add(btn0);
            panel2.Controls.Add(btnV);
            panel2.Controls.Add(btn3);
            panel2.Controls.Add(btn2);
            panel2.Controls.Add(btn1);
            panel2.Controls.Add(btn6);
            panel2.Controls.Add(btn5);
            panel2.Controls.Add(btn4);
            panel2.Controls.Add(btn9);
            panel2.Controls.Add(btn8);
            panel2.Controls.Add(btn7);
            panel2.Location = new Point(12, 230);
            panel2.Name = "panel2";
            panel2.Size = new Size(320, 279);
            panel2.TabIndex = 1;
            // 
            // btnE
            // 
            btnE.BackColor = Color.Gold;
            btnE.FlatStyle = FlatStyle.Flat;
            btnE.Font = new Font("Verdana", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnE.Location = new Point(14, 241);
            btnE.Name = "btnE";
            btnE.Size = new Size(291, 25);
            btnE.TabIndex = 12;
            btnE.Text = "Calcular índice de Massa Corporal";
            btnE.UseVisualStyleBackColor = false;
            btnE.Click += btnE_Click;
            // 
            // btnD
            // 
            btnD.BackColor = Color.Gold;
            btnD.FlatStyle = FlatStyle.Flat;
            btnD.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnD.Location = new Point(212, 185);
            btnD.Name = "btnD";
            btnD.Size = new Size(93, 50);
            btnD.TabIndex = 11;
            btnD.Text = "Del";
            btnD.UseVisualStyleBackColor = false;
            btnD.Click += btnD_Click;
            // 
            // btn0
            // 
            btn0.BackColor = Color.Gold;
            btn0.FlatStyle = FlatStyle.Flat;
            btn0.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn0.Location = new Point(113, 185);
            btn0.Name = "btn0";
            btn0.Size = new Size(93, 50);
            btn0.TabIndex = 10;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += addNumber;
            // 
            // btnV
            // 
            btnV.BackColor = Color.Gold;
            btnV.FlatStyle = FlatStyle.Flat;
            btnV.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnV.Location = new Point(14, 185);
            btnV.Name = "btnV";
            btnV.Size = new Size(93, 50);
            btnV.TabIndex = 9;
            btnV.Text = ",";
            btnV.UseVisualStyleBackColor = false;
            // 
            // btn3
            // 
            btn3.BackColor = Color.Gold;
            btn3.FlatStyle = FlatStyle.Flat;
            btn3.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn3.Location = new Point(212, 129);
            btn3.Name = "btn3";
            btn3.Size = new Size(93, 50);
            btn3.TabIndex = 8;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += addNumber;
            // 
            // btn2
            // 
            btn2.BackColor = Color.Gold;
            btn2.FlatStyle = FlatStyle.Flat;
            btn2.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn2.Location = new Point(113, 129);
            btn2.Name = "btn2";
            btn2.Size = new Size(93, 50);
            btn2.TabIndex = 7;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += addNumber;
            // 
            // btn1
            // 
            btn1.BackColor = Color.Gold;
            btn1.FlatStyle = FlatStyle.Flat;
            btn1.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn1.Location = new Point(14, 129);
            btn1.Name = "btn1";
            btn1.Size = new Size(93, 50);
            btn1.TabIndex = 6;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += addNumber;
            // 
            // btn6
            // 
            btn6.BackColor = Color.Gold;
            btn6.FlatStyle = FlatStyle.Flat;
            btn6.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn6.Location = new Point(212, 73);
            btn6.Name = "btn6";
            btn6.Size = new Size(93, 50);
            btn6.TabIndex = 5;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += addNumber;
            // 
            // btn5
            // 
            btn5.BackColor = Color.Gold;
            btn5.FlatStyle = FlatStyle.Flat;
            btn5.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn5.Location = new Point(113, 73);
            btn5.Name = "btn5";
            btn5.Size = new Size(93, 50);
            btn5.TabIndex = 4;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += addNumber;
            // 
            // btn4
            // 
            btn4.BackColor = Color.Gold;
            btn4.FlatStyle = FlatStyle.Flat;
            btn4.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn4.Location = new Point(14, 73);
            btn4.Name = "btn4";
            btn4.Size = new Size(93, 50);
            btn4.TabIndex = 3;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += addNumber;
            // 
            // btn9
            // 
            btn9.BackColor = Color.Gold;
            btn9.FlatStyle = FlatStyle.Flat;
            btn9.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn9.Location = new Point(213, 17);
            btn9.Name = "btn9";
            btn9.Size = new Size(92, 50);
            btn9.TabIndex = 2;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += addNumber;
            // 
            // btn8
            // 
            btn8.BackColor = Color.Gold;
            btn8.FlatStyle = FlatStyle.Flat;
            btn8.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn8.Location = new Point(117, 17);
            btn8.Name = "btn8";
            btn8.Size = new Size(89, 50);
            btn8.TabIndex = 1;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += addNumber;
            // 
            // btn7
            // 
            btn7.BackColor = Color.Gold;
            btn7.FlatStyle = FlatStyle.Flat;
            btn7.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn7.Location = new Point(14, 17);
            btn7.Name = "btn7";
            btn7.Size = new Size(93, 50);
            btn7.TabIndex = 0;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            btn7.Click += addNumber;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gold;
            ClientSize = new Size(344, 521);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label2;
        private Label label1;
        private Label label4;
        private Label label3;
        private Label label5;
        private Label label6;
        private TextBox txtPeso;
        private TextBox txtAltura;
        private Label label7;
        private Label Situacao1;
        private TextBox txtIMC;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Button btn2;
        private Button btn1;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btn9;
        private Button btn8;
        private Button btn7;
        private Button btn0;
        private Button btnV;
        private Button btn3;
        private Button btnE;
        private Button btnD;
    }
}
