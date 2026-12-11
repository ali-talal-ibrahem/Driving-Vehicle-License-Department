namespace DVLD_WindowsForm_Presentation.People.Email_Call
{
    partial class frmSendEmail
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
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_Email = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btn_Bold = new System.Windows.Forms.Button();
            this.btn_Under = new System.Windows.Forms.Button();
            this.btn_Italic = new System.Windows.Forms.Button();
            this.btn_Send = new System.Windows.Forms.Button();
            this.btn_Cansel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft JhengHei UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "Send Email To : ";
            // 
            // lbl_Email
            // 
            this.lbl_Email.AutoSize = true;
            this.lbl_Email.Font = new System.Drawing.Font("Microsoft JhengHei UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Email.Location = new System.Drawing.Point(100, 13);
            this.lbl_Email.Name = "lbl_Email";
            this.lbl_Email.Size = new System.Drawing.Size(101, 14);
            this.lbl_Email.TabIndex = 1;
            this.lbl_Email.Text = "email@gmail.com";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft JhengHei UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(13, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 14);
            this.label2.TabIndex = 2;
            this.label2.Text = "Please Enter Your Email";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft JhengHei UI", 8F);
            this.textBox1.Location = new System.Drawing.Point(16, 79);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(420, 193);
            this.textBox1.TabIndex = 3;
            // 
            // btn_Bold
            // 
            this.btn_Bold.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Bold.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btn_Bold.Location = new System.Drawing.Point(344, 50);
            this.btn_Bold.Name = "btn_Bold";
            this.btn_Bold.Size = new System.Drawing.Size(22, 23);
            this.btn_Bold.TabIndex = 4;
            this.btn_Bold.Text = "B";
            this.btn_Bold.UseVisualStyleBackColor = true;
            this.btn_Bold.Click += new System.EventHandler(this.btn_Bold_Click);
            // 
            // btn_Under
            // 
            this.btn_Under.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Under.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btn_Under.Location = new System.Drawing.Point(372, 50);
            this.btn_Under.Name = "btn_Under";
            this.btn_Under.Size = new System.Drawing.Size(22, 23);
            this.btn_Under.TabIndex = 5;
            this.btn_Under.Text = "U";
            this.btn_Under.UseVisualStyleBackColor = true;
            this.btn_Under.Click += new System.EventHandler(this.btn_Under_Click);
            // 
            // btn_Italic
            // 
            this.btn_Italic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Italic.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btn_Italic.Location = new System.Drawing.Point(400, 50);
            this.btn_Italic.Name = "btn_Italic";
            this.btn_Italic.Size = new System.Drawing.Size(22, 23);
            this.btn_Italic.TabIndex = 6;
            this.btn_Italic.Text = "I";
            this.btn_Italic.UseVisualStyleBackColor = true;
            this.btn_Italic.Click += new System.EventHandler(this.btn_Italic_Click);
            // 
            // btn_Send
            // 
            this.btn_Send.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Send.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btn_Send.Location = new System.Drawing.Point(16, 278);
            this.btn_Send.Name = "btn_Send";
            this.btn_Send.Size = new System.Drawing.Size(61, 23);
            this.btn_Send.TabIndex = 8;
            this.btn_Send.Text = "Send";
            this.btn_Send.UseVisualStyleBackColor = true;
            this.btn_Send.Click += new System.EventHandler(this.btn_Send_Click);
            // 
            // btn_Cansel
            // 
            this.btn_Cansel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Cansel.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btn_Cansel.Location = new System.Drawing.Point(83, 278);
            this.btn_Cansel.Name = "btn_Cansel";
            this.btn_Cansel.Size = new System.Drawing.Size(61, 23);
            this.btn_Cansel.TabIndex = 9;
            this.btn_Cansel.Text = "Cansel";
            this.btn_Cansel.UseVisualStyleBackColor = true;
            this.btn_Cansel.Click += new System.EventHandler(this.btn_Cansel_Click);
            // 
            // frmSendEmail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(445, 333);
            this.Controls.Add(this.btn_Cansel);
            this.Controls.Add(this.btn_Send);
            this.Controls.Add(this.btn_Italic);
            this.Controls.Add(this.btn_Under);
            this.Controls.Add(this.btn_Bold);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbl_Email);
            this.Controls.Add(this.label1);
            this.Name = "frmSendEmail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmSendEmail";
            this.Load += new System.EventHandler(this.frmSendEmail_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_Email;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btn_Bold;
        private System.Windows.Forms.Button btn_Under;
        private System.Windows.Forms.Button btn_Italic;
        private System.Windows.Forms.Button btn_Send;
        private System.Windows.Forms.Button btn_Cansel;
    }
}