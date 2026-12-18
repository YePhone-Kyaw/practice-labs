namespace Lab3
{
    partial class CustomerUI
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
            txtCustomerName = new TextBox();
            lblCustomerName = new Label();
            lblPhoneNumber = new Label();
            txtPhoneNumber = new TextBox();
            lblProductName = new Label();
            lblBillAmount = new Label();
            txtBillAmount = new TextBox();
            btnAdd = new Button();
            customersDataGrid = new DataGridView();
            lblCustomerId = new Label();
            txtCustomerId = new TextBox();
            btnUpdate = new Button();
            btnDelete = new Button();
            productDropdown = new ComboBox();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)customersDataGrid).BeginInit();
            SuspendLayout();
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(272, 86);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(286, 31);
            txtCustomerName.TabIndex = 0;
            txtCustomerName.TextChanged += textBox1_TextChanged;
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(59, 86);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(141, 25);
            lblCustomerName.TabIndex = 1;
            lblCustomerName.Text = "Customer Name";
            lblCustomerName.Click += label1_Click;
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(59, 145);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(132, 25);
            lblPhoneNumber.TabIndex = 3;
            lblPhoneNumber.Text = "Phone Number";
            lblPhoneNumber.Click += label1_Click_1;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(272, 145);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(286, 31);
            txtPhoneNumber.TabIndex = 2;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(648, 30);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(126, 25);
            lblProductName.TabIndex = 5;
            lblProductName.Text = "Product Name";
            // 
            // lblBillAmount
            // 
            lblBillAmount.AutoSize = true;
            lblBillAmount.Location = new Point(648, 98);
            lblBillAmount.Name = "lblBillAmount";
            lblBillAmount.Size = new Size(104, 25);
            lblBillAmount.TabIndex = 7;
            lblBillAmount.Text = "Bill Amount";
            // 
            // txtBillAmount
            // 
            txtBillAmount.Location = new Point(861, 98);
            txtBillAmount.Name = "txtBillAmount";
            txtBillAmount.Size = new Size(286, 31);
            txtBillAmount.TabIndex = 6;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(151, 209);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(178, 41);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // customersDataGrid
            // 
            customersDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            customersDataGrid.Location = new Point(59, 291);
            customersDataGrid.Name = "customersDataGrid";
            customersDataGrid.RowHeadersWidth = 62;
            customersDataGrid.Size = new Size(1088, 453);
            customersDataGrid.TabIndex = 9;
            customersDataGrid.RowEnter += customersDataGrid_RowEnter;
            // 
            // lblCustomerId
            // 
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(59, 30);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(112, 25);
            lblCustomerId.TabIndex = 11;
            lblCustomerId.Text = "Customer ID";
            // 
            // txtCustomerId
            // 
            txtCustomerId.Enabled = false;
            txtCustomerId.Location = new Point(272, 30);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(286, 31);
            txtCustomerId.TabIndex = 10;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(397, 209);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(178, 41);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(651, 209);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(178, 41);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // productDropdown
            // 
            productDropdown.FormattingEnabled = true;
            productDropdown.Location = new Point(861, 30);
            productDropdown.Name = "productDropdown";
            productDropdown.Size = new Size(286, 33);
            productDropdown.TabIndex = 14;
            productDropdown.SelectedIndexChanged += productDropdown_SelectedIndexChanged;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(898, 209);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(178, 41);
            btnSave.TabIndex = 15;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // CustomerUI
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1227, 816);
            Controls.Add(btnSave);
            Controls.Add(productDropdown);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(lblCustomerId);
            Controls.Add(txtCustomerId);
            Controls.Add(customersDataGrid);
            Controls.Add(btnAdd);
            Controls.Add(lblBillAmount);
            Controls.Add(txtBillAmount);
            Controls.Add(lblProductName);
            Controls.Add(lblPhoneNumber);
            Controls.Add(txtPhoneNumber);
            Controls.Add(lblCustomerName);
            Controls.Add(txtCustomerName);
            Name = "CustomerUI";
            Text = "Customer Management Application";
            Load += CustomerUI_Load;
            ((System.ComponentModel.ISupportInitialize)customersDataGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCustomerName;
        private Label lblCustomerName;
        private Label lblPhoneNumber;
        private TextBox txtPhoneNumber;
        private Label lblProductName;
        private Label lblBillAmount;
        private TextBox txtBillAmount;
        private Button btnAdd;
        private DataGridView customersDataGrid;
        private Label lblCustomerId;
        private TextBox txtCustomerId;
        private Button btnUpdate;
        private Button btnDelete;
        private ComboBox productDropdown;
        private Button btnSave;
    }
}
