namespace Buoi_3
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
            button2 = new Button();
            lblHoTen = new Label();
            label2 = new Label();
            label3 = new Label();
            txtHo = new TextBox();
            txtTen = new TextBox();
            btnKetThuc = new Button();
            btnHoTen = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(200, 250);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "Họ lót";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(380, 250);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 1;
            button2.Text = "Tên";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // lblHoTen
            // 
            lblHoTen.Location = new Point(182, 21);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(547, 25);
            lblHoTen.TabIndex = 3;
            lblHoTen.Text = "label1";
            lblHoTen.Click += lblHoTen_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(182, 89);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 4;
            label2.Text = "Họ lót";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(182, 152);
            label3.Name = "label3";
            label3.Size = new Size(32, 20);
            label3.TabIndex = 5;
            label3.Text = "Tên";
            // 
            // txtHo
            // 
            txtHo.Location = new Point(337, 91);
            txtHo.Name = "txtHo";
            txtHo.Size = new Size(125, 27);
            txtHo.TabIndex = 6;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(337, 152);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(125, 27);
            txtTen.TabIndex = 7;
            // 
            // btnKetThuc
            // 
            btnKetThuc.Location = new Point(337, 342);
            btnKetThuc.Name = "btnKetThuc";
            btnKetThuc.Size = new Size(194, 29);
            btnKetThuc.TabIndex = 8;
            btnKetThuc.Text = "Thoát Chương Trình";
            btnKetThuc.UseVisualStyleBackColor = true;
            btnKetThuc.Click += btnKetThuc_Click;
            // 
            // btnHoTen
            // 
            btnHoTen.Location = new Point(601, 254);
            btnHoTen.Name = "btnHoTen";
            btnHoTen.Size = new Size(94, 29);
            btnHoTen.TabIndex = 9;
            btnHoTen.Text = "Họ và Tên";
            btnHoTen.UseVisualStyleBackColor = true;
            btnHoTen.Click += btnHoTen_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHoTen);
            Controls.Add(btnKetThuc);
            Controls.Add(txtTen);
            Controls.Add(txtHo);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblHoTen);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Label lblHoTen;
        private Label label2;
        private Label label3;
        private TextBox txtHo;
        private TextBox txtTen;
        private Button btnKetThuc;
        private Button btnHoTen;
    }
}
