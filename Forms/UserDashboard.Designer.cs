namespace FoodDeliveryApp.Forms
{
    partial class UserDashboard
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
            lblRestaurants = new Label();
            listBoxRestaurants = new ListBox();
            lblWelcome = new Label();
            listBoxProducts = new ListBox();
            lblProducts = new Label();
            lblOrderTotal = new Label();
            btnAddOrder = new Button();
            btnFinishOrder = new Button();
            btnCancelOrder = new Button();
            btnLogout = new Button();
            listBoxOrderItems = new ListBox();
            txtSearch = new TextBox();
            lblSearch = new Label();
            SuspendLayout();
            // 
            // lblRestaurants
            // 
            lblRestaurants.AutoSize = true;
            lblRestaurants.Location = new Point(12, 79);
            lblRestaurants.Name = "lblRestaurants";
            lblRestaurants.Size = new Size(68, 15);
            lblRestaurants.TabIndex = 0;
            lblRestaurants.Text = "Restaurants";
            // 
            // listBoxRestaurants
            // 
            listBoxRestaurants.FormattingEnabled = true;
            listBoxRestaurants.Location = new Point(12, 97);
            listBoxRestaurants.Name = "listBoxRestaurants";
            listBoxRestaurants.Size = new Size(360, 154);
            listBoxRestaurants.TabIndex = 1;
            listBoxRestaurants.SelectedIndexChanged += listBoxRestaurants_SelectedIndexChanged;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(334, 23);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(90, 15);
            lblWelcome.TabIndex = 2;
            lblWelcome.Text = "welcome (auto)";
            // 
            // listBoxProducts
            // 
            listBoxProducts.FormattingEnabled = true;
            listBoxProducts.Location = new Point(12, 284);
            listBoxProducts.Name = "listBoxProducts";
            listBoxProducts.Size = new Size(360, 154);
            listBoxProducts.TabIndex = 3;
            // 
            // lblProducts
            // 
            lblProducts.AutoSize = true;
            lblProducts.Location = new Point(12, 261);
            lblProducts.Name = "lblProducts";
            lblProducts.Size = new Size(54, 15);
            lblProducts.TabIndex = 4;
            lblProducts.Text = "Products";
            // 
            // lblOrderTotal
            // 
            lblOrderTotal.AutoSize = true;
            lblOrderTotal.Location = new Point(411, 261);
            lblOrderTotal.Name = "lblOrderTotal";
            lblOrderTotal.Size = new Size(42, 15);
            lblOrderTotal.TabIndex = 5;
            lblOrderTotal.Text = "Total : ";
            // 
            // btnAddOrder
            // 
            btnAddOrder.Location = new Point(378, 415);
            btnAddOrder.Name = "btnAddOrder";
            btnAddOrder.Size = new Size(94, 23);
            btnAddOrder.TabIndex = 6;
            btnAddOrder.Text = "Add to Order";
            btnAddOrder.UseVisualStyleBackColor = true;
            btnAddOrder.Click += btnAddToOrder_Click;
            // 
            // btnFinishOrder
            // 
            btnFinishOrder.Location = new Point(677, 264);
            btnFinishOrder.Name = "btnFinishOrder";
            btnFinishOrder.Size = new Size(96, 23);
            btnFinishOrder.TabIndex = 7;
            btnFinishOrder.Text = "Finish Order";
            btnFinishOrder.UseVisualStyleBackColor = true;
            btnFinishOrder.Click += btnFinishOrder_Click;
            // 
            // btnCancelOrder
            // 
            btnCancelOrder.Location = new Point(677, 293);
            btnCancelOrder.Name = "btnCancelOrder";
            btnCancelOrder.Size = new Size(94, 23);
            btnCancelOrder.TabIndex = 8;
            btnCancelOrder.Text = "Cancel Order";
            btnCancelOrder.UseVisualStyleBackColor = true;
            btnCancelOrder.Click += btnCancelOrder_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(679, 19);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 23);
            btnLogout.TabIndex = 9;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // listBoxOrderItems
            // 
            listBoxOrderItems.FormattingEnabled = true;
            listBoxOrderItems.Location = new Point(411, 89);
            listBoxOrderItems.Name = "listBoxOrderItems";
            listBoxOrderItems.Size = new Size(360, 169);
            listBoxOrderItems.TabIndex = 10;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(66, 48);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(300, 23);
            txtSearch.TabIndex = 11;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(12, 56);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(48, 15);
            lblSearch.TabIndex = 12;
            lblSearch.Text = "Search :";
            // 
            // UserDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(listBoxOrderItems);
            Controls.Add(btnLogout);
            Controls.Add(btnCancelOrder);
            Controls.Add(btnFinishOrder);
            Controls.Add(btnAddOrder);
            Controls.Add(lblOrderTotal);
            Controls.Add(lblProducts);
            Controls.Add(listBoxProducts);
            Controls.Add(lblWelcome);
            Controls.Add(listBoxRestaurants);
            Controls.Add(lblRestaurants);
            Name = "UserDashboard";
            Text = "UserDashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRestaurants;
        private ListBox listBoxRestaurants;
        private Label lblWelcome;
        private ListBox listBoxProducts;
        private Label lblProducts;
        private Label lblOrderTotal;
        private Button btnAddOrder;
        private Button btnFinishOrder;
        private Button btnCancelOrder;
        private Button btnLogout;
        private ListBox listBoxOrderItems;
        private TextBox txtSearch;
        private Label lblSearch;
    }
}