namespace QuanLySinhVien
{
    partial class FormThemKhoa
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
            label1 = new Label();
            btnLuu = new Button();
            btnHuy = new Button();
            txtThemKhoa = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(48, 44);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 0;
            label1.Text = "Tên Khoa:";
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(90, 144);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(75, 23);
            btnLuu.TabIndex = 1;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(234, 144);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(75, 23);
            btnHuy.TabIndex = 2;
            btnHuy.Text = "X Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click_1;
            // 
            // txtThemKhoa
            // 
            txtThemKhoa.Location = new Point(48, 74);
            txtThemKhoa.Name = "txtThemKhoa";
            txtThemKhoa.Size = new Size(330, 23);
            txtThemKhoa.TabIndex = 3;
            // 
            // FormThemKhoa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(419, 228);
            Controls.Add(txtThemKhoa);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(label1);
            Name = "FormThemKhoa";
            Text = "FormThemKhoa";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnLuu;
        private Button btnHuy;
        private TextBox txtThemKhoa;
    }
}