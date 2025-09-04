

namespace CalculatorApp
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
            txtDisplay = new TextBox();
            txtDisplay2 = new TextBox();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnTambah = new Button();
            btnKurang = new Button();
            btnBagi = new Button();
            btnClear = new Button();
            btn0 = new Button();
            btnHasil = new Button();
            btnKali = new Button();
            btnKoma = new Button();
            SuspendLayout();
            // 
            // txtDisplay
            // 
            txtDisplay.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDisplay.Location = new Point(12, 23);
            txtDisplay.Multiline = true;
            txtDisplay.Name = "txtDisplay";
            txtDisplay.Size = new Size(285, 40);
            txtDisplay.TabIndex = 0;
            txtDisplay.Text = "0";
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            txtDisplay.TextChanged += txtDisplay_TextChanged;
            // 
            // txtDisplay2
            // 
            txtDisplay2.BorderStyle = BorderStyle.None;
            txtDisplay2.ForeColor = Color.Black;
            txtDisplay2.Location = new Point(22, 32);
            txtDisplay2.Multiline = true;
            txtDisplay2.Name = "txtDisplay2";
            txtDisplay2.Size = new Size(19, 21);
            txtDisplay2.TabIndex = 1;
            txtDisplay2.TextChanged += txtDisplay_TextChanged;
            // 
            // btn1
            // 
            btn1.Location = new Point(12, 69);
            btn1.Name = "btn1";
            btn1.Size = new Size(49, 36);
            btn1.TabIndex = 2;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(67, 69);
            btn2.Name = "btn2";
            btn2.Size = new Size(53, 36);
            btn2.TabIndex = 3;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += btn2_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(126, 69);
            btn3.Name = "btn3";
            btn3.Size = new Size(52, 36);
            btn3.TabIndex = 4;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += btn3_Click;
            // 
            // btn4
            // 
            btn4.Location = new Point(12, 111);
            btn4.Name = "btn4";
            btn4.Size = new Size(49, 36);
            btn4.TabIndex = 5;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += btn4_Click;
            // 
            // btn5
            // 
            btn5.Location = new Point(67, 111);
            btn5.Name = "btn5";
            btn5.Size = new Size(53, 36);
            btn5.TabIndex = 6;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += btn5_Click;
            // 
            // btn6
            // 
            btn6.Location = new Point(126, 111);
            btn6.Name = "btn6";
            btn6.Size = new Size(52, 36);
            btn6.TabIndex = 7;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += btn6_Click;
            // 
            // btn7
            // 
            btn7.Location = new Point(12, 153);
            btn7.Name = "btn7";
            btn7.Size = new Size(49, 36);
            btn7.TabIndex = 8;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += btn7_Click;
            // 
            // btn8
            // 
            btn8.Location = new Point(67, 153);
            btn8.Name = "btn8";
            btn8.Size = new Size(53, 36);
            btn8.TabIndex = 9;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += btn8_Click;
            // 
            // btn9
            // 
            btn9.Location = new Point(126, 153);
            btn9.Name = "btn9";
            btn9.Size = new Size(52, 36);
            btn9.TabIndex = 10;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += btn9_Click;
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(12, 195);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(49, 36);
            btnTambah.TabIndex = 11;
            btnTambah.Text = "+";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnKurang
            // 
            btnKurang.Location = new Point(67, 195);
            btnKurang.Name = "btnKurang";
            btnKurang.Size = new Size(53, 36);
            btnKurang.TabIndex = 12;
            btnKurang.Text = "-";
            btnKurang.UseVisualStyleBackColor = true;
            btnKurang.Click += btnKurang_Click;
            // 
            // btnBagi
            // 
            btnBagi.Location = new Point(126, 195);
            btnBagi.Name = "btnBagi";
            btnBagi.Size = new Size(52, 36);
            btnBagi.TabIndex = 13;
            btnBagi.Text = "/";
            btnBagi.UseVisualStyleBackColor = true;
            btnBagi.Click += btnBagi_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(184, 69);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(113, 36);
            btnClear.TabIndex = 14;
            btnClear.Text = "C";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btn0
            // 
            btn0.Location = new Point(184, 111);
            btn0.Name = "btn0";
            btn0.Size = new Size(113, 36);
            btn0.TabIndex = 15;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += btn0_Click;
            // 
            // btnHasil
            // 
            btnHasil.Location = new Point(240, 153);
            btnHasil.Name = "btnHasil";
            btnHasil.Size = new Size(57, 78);
            btnHasil.TabIndex = 16;
            btnHasil.Text = "=";
            btnHasil.UseVisualStyleBackColor = true;
            btnHasil.Click += btnHasil_Click;
            // 
            // btnKali
            // 
            btnKali.Location = new Point(184, 195);
            btnKali.Name = "btnKali";
            btnKali.Size = new Size(50, 36);
            btnKali.TabIndex = 17;
            btnKali.Text = "x";
            btnKali.UseVisualStyleBackColor = true;
            btnKali.Click += btnKali_Click;
            // 
            // btnKoma
            // 
            btnKoma.Location = new Point(184, 153);
            btnKoma.Name = "btnKoma";
            btnKoma.Size = new Size(50, 36);
            btnKoma.TabIndex = 18;
            btnKoma.Text = ",";
            btnKoma.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(311, 257);
            Controls.Add(btnKoma);
            Controls.Add(btnKali);
            Controls.Add(btnHasil);
            Controls.Add(btn0);
            Controls.Add(btnClear);
            Controls.Add(btnBagi);
            Controls.Add(btnKurang);
            Controls.Add(btnTambah);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(txtDisplay2);
            Controls.Add(txtDisplay);
            Name = "Form1";
            Text = "Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        public void txtDisplay_TextChanged(object sender, EventArgs e)
        {
           
        }


        #endregion

        private TextBox txtDisplay;
        private TextBox txtDisplay2;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnTambah;
        private Button btnKurang;
        private Button btnBagi;
        private Button btnClear;
        private Button btn0;
        private Button btnHasil;
        private Button btnKali;
        private Button btnKoma;
    }
}
