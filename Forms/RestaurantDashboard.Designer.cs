namespace FoodDeliveryApp.Forms
{
    partial class RestaurantDashboard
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
            lblWelcome = new Label();
            lblProducts = new Label();
            listBoxProducts = new ListBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblProductPrice = new Label();
            lblProductDescription = new Label();
            lblDishType = new Label();
            lblDrinkType = new Label();
            cmbDishType = new ComboBox();
            cmbDrinkType = new ComboBox();
            txtProductPrice = new TextBox();
            txtProductDescription = new TextBox();
            btnAddDrink = new Button();
            btnAddDish = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(333, 34);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(84, 15);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome auto";
            // 
            // lblProducts
            // 
            lblProducts.AutoSize = true;
            lblProducts.Location = new Point(149, 76);
            lblProducts.Name = "lblProducts";
            lblProducts.Size = new Size(81, 15);
            lblProducts.TabIndex = 1;
            lblProducts.Text = "Your Products";
            // 
            // listBoxProducts
            // 
            listBoxProducts.FormattingEnabled = true;
            listBoxProducts.Location = new Point(24, 94);
            listBoxProducts.Name = "listBoxProducts";
            listBoxProducts.Size = new Size(341, 244);
            listBoxProducts.TabIndex = 2;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(418, 99);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(45, 15);
            lblProductName.TabIndex = 3;
            lblProductName.Text = "Name :";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(469, 91);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(295, 23);
            txtProductName.TabIndex = 4;
            // 
            // lblProductPrice
            // 
            lblProductPrice.AutoSize = true;
            lblProductPrice.Location = new Point(418, 133);
            lblProductPrice.Name = "lblProductPrice";
            lblProductPrice.Size = new Size(39, 15);
            lblProductPrice.TabIndex = 5;
            lblProductPrice.Text = "Price :";
            // 
            // lblProductDescription
            // 
            lblProductDescription.AutoSize = true;
            lblProductDescription.Location = new Point(384, 164);
            lblProductDescription.Name = "lblProductDescription";
            lblProductDescription.Size = new Size(73, 15);
            lblProductDescription.TabIndex = 6;
            lblProductDescription.Text = "Description :";
            // 
            // lblDishType
            // 
            lblDishType.AutoSize = true;
            lblDishType.Location = new Point(393, 294);
            lblDishType.Name = "lblDishType";
            lblDishType.Size = new Size(64, 15);
            lblDishType.TabIndex = 7;
            lblDishType.Text = "Dish Type :";
            // 
            // lblDrinkType
            // 
            lblDrinkType.AutoSize = true;
            lblDrinkType.Location = new Point(388, 323);
            lblDrinkType.Name = "lblDrinkType";
            lblDrinkType.Size = new Size(69, 15);
            lblDrinkType.TabIndex = 8;
            lblDrinkType.Text = "Drink Type :";
            // 
            // cmbDishType
            // 
            cmbDishType.FormattingEnabled = true;
            cmbDishType.Location = new Point(469, 291);
            cmbDishType.Name = "cmbDishType";
            cmbDishType.Size = new Size(195, 23);
            cmbDishType.TabIndex = 9;
            // 
            // cmbDrinkType
            // 
            cmbDrinkType.FormattingEnabled = true;
            cmbDrinkType.Location = new Point(469, 320);
            cmbDrinkType.Name = "cmbDrinkType";
            cmbDrinkType.Size = new Size(195, 23);
            cmbDrinkType.TabIndex = 10;
            // 
            // txtProductPrice
            // 
            txtProductPrice.Location = new Point(469, 125);
            txtProductPrice.Name = "txtProductPrice";
            txtProductPrice.Size = new Size(295, 23);
            txtProductPrice.TabIndex = 11;
            // 
            // txtProductDescription
            // 
            txtProductDescription.Location = new Point(469, 161);
            txtProductDescription.Multiline = true;
            txtProductDescription.Name = "txtProductDescription";
            txtProductDescription.Size = new Size(295, 109);
            txtProductDescription.TabIndex = 12;
            // 
            // btnAddDrink
            // 
            btnAddDrink.Location = new Point(689, 320);
            btnAddDrink.Name = "btnAddDrink";
            btnAddDrink.Size = new Size(75, 23);
            btnAddDrink.TabIndex = 13;
            btnAddDrink.Text = "Add Drink";
            btnAddDrink.UseVisualStyleBackColor = true;
            btnAddDrink.Click += btnAddDrink_Click;
            // 
            // btnAddDish
            // 
            btnAddDish.Location = new Point(689, 291);
            btnAddDish.Name = "btnAddDish";
            btnAddDish.Size = new Size(75, 23);
            btnAddDish.TabIndex = 14;
            btnAddDish.Text = "Add Dish";
            btnAddDish.UseVisualStyleBackColor = true;
            btnAddDish.Click += btnAddDish_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(689, 30);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(75, 23);
            btnLogout.TabIndex = 15;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // RestaurantDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogout);
            Controls.Add(btnAddDish);
            Controls.Add(btnAddDrink);
            Controls.Add(txtProductDescription);
            Controls.Add(txtProductPrice);
            Controls.Add(cmbDrinkType);
            Controls.Add(cmbDishType);
            Controls.Add(lblDrinkType);
            Controls.Add(lblDishType);
            Controls.Add(lblProductDescription);
            Controls.Add(lblProductPrice);
            Controls.Add(txtProductName);
            Controls.Add(lblProductName);
            Controls.Add(listBoxProducts);
            Controls.Add(lblProducts);
            Controls.Add(lblWelcome);
            Name = "RestaurantDashboard";
            Text = "RestaurantDashboard";
            Load += RestaurantDashboard_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Label lblProducts;
        private ListBox listBoxProducts;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblProductPrice;
        private Label lblProductDescription;
        private Label lblDishType;
        private Label lblDrinkType;
        private ComboBox cmbDishType;
        private ComboBox cmbDrinkType;
        private TextBox txtProductPrice;
        private TextBox txtProductDescription;
        private Button btnAddDrink;
        private Button btnAddDish;
        private Button btnLogout;
    }
}