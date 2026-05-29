namespace FoodDeliveryApp.Forms
{
    partial class RegisterForm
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
            btnRegister = new Button();
            lblName = new Label();
            lblPassword = new Label();
            lblEmail = new Label();
            lblPhone = new Label();
            chkIsRestaurant = new CheckBox();
            txtName = new TextBox();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtDocument = new TextBox();
            lblDocument = new Label();
            SuspendLayout();
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(344, 305);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(75, 23);
            btnRegister.TabIndex = 0;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnConfirm_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(192, 134);
            lblName.Name = "lblName";
            lblName.Size = new Size(45, 15);
            lblName.TabIndex = 1;
            lblName.Text = "Name :";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(174, 163);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(63, 15);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password :";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(195, 192);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(42, 15);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email :";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(143, 221);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(94, 15);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Phone Number :";
            // 
            // chkIsRestaurant
            // 
            chkIsRestaurant.AutoSize = true;
            chkIsRestaurant.Location = new Point(404, 271);
            chkIsRestaurant.Name = "chkIsRestaurant";
            chkIsRestaurant.Size = new Size(143, 19);
            chkIsRestaurant.TabIndex = 5;
            chkIsRestaurant.Text = "Are you a Restaurant ?";
            chkIsRestaurant.UseVisualStyleBackColor = true;
            chkIsRestaurant.CheckedChanged += chkIsRestaurant_CheckedChanged;
            // 
            // txtName
            // 
            txtName.Location = new Point(243, 126);
            txtName.Name = "txtName";
            txtName.Size = new Size(304, 23);
            txtName.TabIndex = 6;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(243, 155);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(304, 23);
            txtPassword.TabIndex = 7;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(243, 184);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(304, 23);
            txtEmail.TabIndex = 8;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(243, 213);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(304, 23);
            txtPhone.TabIndex = 9;
            // 
            // txtDocument
            // 
            txtDocument.Location = new Point(243, 242);
            txtDocument.Name = "txtDocument";
            txtDocument.Size = new Size(304, 23);
            txtDocument.TabIndex = 10;
            // 
            // lblDocument
            // 
            lblDocument.AutoSize = true;
            lblDocument.Location = new Point(203, 250);
            lblDocument.Name = "lblDocument";
            lblDocument.Size = new Size(34, 15);
            lblDocument.TabIndex = 11;
            lblDocument.Text = "CPF :";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblDocument);
            Controls.Add(txtDocument);
            Controls.Add(txtPhone);
            Controls.Add(txtEmail);
            Controls.Add(txtPassword);
            Controls.Add(txtName);
            Controls.Add(chkIsRestaurant);
            Controls.Add(lblPhone);
            Controls.Add(lblEmail);
            Controls.Add(lblPassword);
            Controls.Add(lblName);
            Controls.Add(btnRegister);
            Name = "RegisterForm";
            Text = "RegisterForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegister;
        private Label lblName;
        private Label lblPassword;
        private Label lblEmail;
        private Label lblPhone;
        private CheckBox chkIsRestaurant;
        private TextBox txtName;
        private TextBox txtPassword;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtDocument;
        private Label lblDocument;
    }
}