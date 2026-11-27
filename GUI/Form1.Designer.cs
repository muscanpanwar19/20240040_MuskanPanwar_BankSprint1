namespace GUI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelAccentLine = new System.Windows.Forms.Panel();
            this.lblRoleBadge = new System.Windows.Forms.Label();
            this.lblActiveCustomer = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.lblBrandLogo = new System.Windows.Forms.Label();
            this.grpCustomerManagement = new System.Windows.Forms.GroupBox();
            this.lblCustMessage = new System.Windows.Forms.Label();
            this.btnCustClear = new System.Windows.Forms.Button();
            this.btnCustDelete = new System.Windows.Forms.Button();
            this.btnCustUpdate = new System.Windows.Forms.Button();
            this.btnCustCreate = new System.Windows.Forms.Button();
            this.chkCustStaff = new System.Windows.Forms.CheckBox();
            this.txtCustContact = new System.Windows.Forms.TextBox();
            this.lblCustContact = new System.Windows.Forms.Label();
            this.txtCustName = new System.Windows.Forms.TextBox();
            this.lblCustName = new System.Windows.Forms.Label();
            this.txtCustId = new System.Windows.Forms.TextBox();
            this.lblCustId = new System.Windows.Forms.Label();
            this.cboCustomers = new System.Windows.Forms.ComboBox();
            this.lblSelectCustomer = new System.Windows.Forms.Label();
            this.grpTransactions = new System.Windows.Forms.GroupBox();
            this.btnAddAccount = new System.Windows.Forms.Button();
            this.cboAccounts = new System.Windows.Forms.ComboBox();
            this.lblSelectAccount = new System.Windows.Forms.Label();
            this.lblBalanceHeader = new System.Windows.Forms.Label();
            this.lblBalanceValue = new System.Windows.Forms.Label();
            this.lblAccountRules = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnDeposit = new System.Windows.Forms.Button();
            this.btnWithdraw = new System.Windows.Forms.Button();
            this.btnInterest = new System.Windows.Forms.Button();
            this.btnTransfer = new System.Windows.Forms.Button();
            this.lblStatusMessage = new System.Windows.Forms.Label();
            this.grpAccountsGrid = new System.Windows.Forms.GroupBox();
            this.dgvAccounts = new System.Windows.Forms.DataGridView();
            this.grpHistory = new System.Windows.Forms.GroupBox();
            this.btnSaveState = new System.Windows.Forms.Button();
            this.btnReloadState = new System.Windows.Forms.Button();
            this.btnClearHistory = new System.Windows.Forms.Button();
            this.lstHistory = new System.Windows.Forms.ListBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelHeader.SuspendLayout();
            this.grpCustomerManagement.SuspendLayout();
            this.grpTransactions.SuspendLayout();
            this.grpAccountsGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).BeginInit();
            this.grpHistory.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.panelHeader.Controls.Add(this.panelAccentLine);
            this.panelHeader.Controls.Add(this.lblRoleBadge);
            this.panelHeader.Controls.Add(this.lblActiveCustomer);
            this.panelHeader.Controls.Add(this.lblTagline);
            this.panelHeader.Controls.Add(this.lblBrandLogo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1100, 64);
            this.panelHeader.TabIndex = 0;
            // 
            // panelAccentLine
            // 
            this.panelAccentLine.BackColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.panelAccentLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelAccentLine.Location = new System.Drawing.Point(0, 61);
            this.panelAccentLine.Name = "panelAccentLine";
            this.panelAccentLine.Size = new System.Drawing.Size(1100, 3);
            this.panelAccentLine.TabIndex = 4;
            // 
            // lblRoleBadge
            // 
            this.lblRoleBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRoleBadge.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.lblRoleBadge.Location = new System.Drawing.Point(760, 34);
            this.lblRoleBadge.Name = "lblRoleBadge";
            this.lblRoleBadge.Size = new System.Drawing.Size(320, 20);
            this.lblRoleBadge.TabIndex = 3;
            this.lblRoleBadge.Text = "Regular Customer";
            this.lblRoleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblActiveCustomer
            // 
            this.lblActiveCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblActiveCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblActiveCustomer.ForeColor = System.Drawing.Color.White;
            this.lblActiveCustomer.Location = new System.Drawing.Point(680, 11);
            this.lblActiveCustomer.Name = "lblActiveCustomer";
            this.lblActiveCustomer.Size = new System.Drawing.Size(400, 20);
            this.lblActiveCustomer.TabIndex = 2;
            this.lblActiveCustomer.Text = "Active: Muskan Panwar (20240040)";
            this.lblActiveCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTagline
            // 
            this.lblTagline.AutoSize = true;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblTagline.Location = new System.Drawing.Point(21, 35);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(210, 15);
            this.lblTagline.TabIndex = 1;
            this.lblTagline.Text = "Customer & Account Workstation";
            // 
            // lblBrandLogo
            // 
            this.lblBrandLogo.AutoSize = true;
            this.lblBrandLogo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBrandLogo.ForeColor = System.Drawing.Color.White;
            this.lblBrandLogo.Location = new System.Drawing.Point(19, 10);
            this.lblBrandLogo.Name = "lblBrandLogo";
            this.lblBrandLogo.Size = new System.Drawing.Size(195, 25);
            this.lblBrandLogo.TabIndex = 0;
            this.lblBrandLogo.Text = "NOVA PREMIER BANK";
            // 
            // grpCustomerManagement
            // 
            this.grpCustomerManagement.BackColor = System.Drawing.Color.White;
            this.grpCustomerManagement.Controls.Add(this.lblCustMessage);
            this.grpCustomerManagement.Controls.Add(this.btnCustClear);
            this.grpCustomerManagement.Controls.Add(this.btnCustDelete);
            this.grpCustomerManagement.Controls.Add(this.btnCustUpdate);
            this.grpCustomerManagement.Controls.Add(this.btnCustCreate);
            this.grpCustomerManagement.Controls.Add(this.chkCustStaff);
            this.grpCustomerManagement.Controls.Add(this.txtCustContact);
            this.grpCustomerManagement.Controls.Add(this.lblCustContact);
            this.grpCustomerManagement.Controls.Add(this.txtCustName);
            this.grpCustomerManagement.Controls.Add(this.lblCustName);
            this.grpCustomerManagement.Controls.Add(this.txtCustId);
            this.grpCustomerManagement.Controls.Add(this.lblCustId);
            this.grpCustomerManagement.Controls.Add(this.cboCustomers);
            this.grpCustomerManagement.Controls.Add(this.lblSelectCustomer);
            this.grpCustomerManagement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpCustomerManagement.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.grpCustomerManagement.Location = new System.Drawing.Point(18, 76);
            this.grpCustomerManagement.Name = "grpCustomerManagement";
            this.grpCustomerManagement.Size = new System.Drawing.Size(470, 232);
            this.grpCustomerManagement.TabIndex = 1;
            this.grpCustomerManagement.TabStop = false;
            this.grpCustomerManagement.Text = " Customer Profile ";
            // 
            // lblSelectCustomer
            // 
            this.lblSelectCustomer.AutoSize = true;
            this.lblSelectCustomer.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectCustomer.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSelectCustomer.Location = new System.Drawing.Point(16, 28);
            this.lblSelectCustomer.Name = "lblSelectCustomer";
            this.lblSelectCustomer.Size = new System.Drawing.Size(96, 15);
            this.lblSelectCustomer.TabIndex = 0;
            this.lblSelectCustomer.Text = "Select Customer:";
            // 
            // cboCustomers
            // 
            this.cboCustomers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboCustomers.FormattingEnabled = true;
            this.cboCustomers.Location = new System.Drawing.Point(120, 24);
            this.cboCustomers.Name = "cboCustomers";
            this.cboCustomers.Size = new System.Drawing.Size(332, 23);
            this.cboCustomers.TabIndex = 1;
            this.cboCustomers.SelectedIndexChanged += new System.EventHandler(this.cboCustomers_SelectedIndexChanged);
            // 
            // lblCustId
            // 
            this.lblCustId.AutoSize = true;
            this.lblCustId.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCustId.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCustId.Location = new System.Drawing.Point(16, 62);
            this.lblCustId.Name = "lblCustId";
            this.lblCustId.Size = new System.Drawing.Size(76, 15);
            this.lblCustId.TabIndex = 2;
            this.lblCustId.Text = "Customer ID:";
            // 
            // txtCustId
            // 
            this.txtCustId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCustId.Location = new System.Drawing.Point(120, 58);
            this.txtCustId.Name = "txtCustId";
            this.txtCustId.Size = new System.Drawing.Size(110, 23);
            this.txtCustId.TabIndex = 3;
            // 
            // lblCustName
            // 
            this.lblCustName.AutoSize = true;
            this.lblCustName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCustName.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCustName.Location = new System.Drawing.Point(242, 62);
            this.lblCustName.Name = "lblCustName";
            this.lblCustName.Size = new System.Drawing.Size(42, 15);
            this.lblCustName.TabIndex = 4;
            this.lblCustName.Text = "Name:";
            // 
            // txtCustName
            // 
            this.txtCustName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCustName.Location = new System.Drawing.Point(290, 58);
            this.txtCustName.Name = "txtCustName";
            this.txtCustName.Size = new System.Drawing.Size(162, 23);
            this.txtCustName.TabIndex = 5;
            // 
            // lblCustContact
            // 
            this.lblCustContact.AutoSize = true;
            this.lblCustContact.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCustContact.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCustContact.Location = new System.Drawing.Point(16, 95);
            this.lblCustContact.Name = "lblCustContact";
            this.lblCustContact.Size = new System.Drawing.Size(52, 15);
            this.lblCustContact.TabIndex = 6;
            this.lblCustContact.Text = "Contact:";
            // 
            // txtCustContact
            // 
            this.txtCustContact.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCustContact.Location = new System.Drawing.Point(120, 91);
            this.txtCustContact.Name = "txtCustContact";
            this.txtCustContact.Size = new System.Drawing.Size(185, 23);
            this.txtCustContact.TabIndex = 7;
            // 
            // chkCustStaff
            // 
            this.chkCustStaff.AutoSize = true;
            this.chkCustStaff.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.chkCustStaff.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.chkCustStaff.Location = new System.Drawing.Point(315, 94);
            this.chkCustStaff.Name = "chkCustStaff";
            this.chkCustStaff.Size = new System.Drawing.Size(137, 19);
            this.chkCustStaff.TabIndex = 8;
            this.chkCustStaff.Text = "Staff (50% Discount)";
            this.chkCustStaff.UseVisualStyleBackColor = true;
            // 
            // btnCustCreate
            // 
            this.btnCustCreate.Location = new System.Drawing.Point(16, 130);
            this.btnCustCreate.Name = "btnCustCreate";
            this.btnCustCreate.Size = new System.Drawing.Size(103, 30);
            this.btnCustCreate.TabIndex = 9;
            this.btnCustCreate.Text = "Add";
            this.btnCustCreate.Click += new System.EventHandler(this.btnCustCreate_Click);
            // 
            // btnCustUpdate
            // 
            this.btnCustUpdate.Location = new System.Drawing.Point(126, 130);
            this.btnCustUpdate.Name = "btnCustUpdate";
            this.btnCustUpdate.Size = new System.Drawing.Size(103, 30);
            this.btnCustUpdate.TabIndex = 10;
            this.btnCustUpdate.Text = "Update";
            this.btnCustUpdate.Click += new System.EventHandler(this.btnCustUpdate_Click);
            // 
            // btnCustDelete
            // 
            this.btnCustDelete.Location = new System.Drawing.Point(236, 130);
            this.btnCustDelete.Name = "btnCustDelete";
            this.btnCustDelete.Size = new System.Drawing.Size(103, 30);
            this.btnCustDelete.TabIndex = 11;
            this.btnCustDelete.Text = "Delete";
            this.btnCustDelete.Click += new System.EventHandler(this.btnCustDelete_Click);
            // 
            // btnCustClear
            // 
            this.btnCustClear.Location = new System.Drawing.Point(346, 130);
            this.btnCustClear.Name = "btnCustClear";
            this.btnCustClear.Size = new System.Drawing.Size(106, 30);
            this.btnCustClear.TabIndex = 12;
            this.btnCustClear.Text = "New / Clear";
            this.btnCustClear.Click += new System.EventHandler(this.btnCustClear_Click);
            // 
            // lblCustMessage
            // 
            this.lblCustMessage.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblCustMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCustMessage.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCustMessage.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCustMessage.Location = new System.Drawing.Point(16, 172);
            this.lblCustMessage.Name = "lblCustMessage";
            this.lblCustMessage.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblCustMessage.Size = new System.Drawing.Size(436, 44);
            this.lblCustMessage.TabIndex = 13;
            this.lblCustMessage.Text = "Select a customer to view or update, or click 'New / Clear' to register.";
            this.lblCustMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpTransactions
            // 
            this.grpTransactions.BackColor = System.Drawing.Color.White;
            this.grpTransactions.Controls.Add(this.lblStatusMessage);
            this.grpTransactions.Controls.Add(this.btnTransfer);
            this.grpTransactions.Controls.Add(this.btnInterest);
            this.grpTransactions.Controls.Add(this.btnWithdraw);
            this.grpTransactions.Controls.Add(this.btnDeposit);
            this.grpTransactions.Controls.Add(this.txtAmount);
            this.grpTransactions.Controls.Add(this.lblAmount);
            this.grpTransactions.Controls.Add(this.lblAccountRules);
            this.grpTransactions.Controls.Add(this.lblBalanceValue);
            this.grpTransactions.Controls.Add(this.lblBalanceHeader);
            this.grpTransactions.Controls.Add(this.btnAddAccount);
            this.grpTransactions.Controls.Add(this.cboAccounts);
            this.grpTransactions.Controls.Add(this.lblSelectAccount);
            this.grpTransactions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpTransactions.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.grpTransactions.Location = new System.Drawing.Point(18, 318);
            this.grpTransactions.Name = "grpTransactions";
            this.grpTransactions.Size = new System.Drawing.Size(470, 290);
            this.grpTransactions.TabIndex = 2;
            this.grpTransactions.TabStop = false;
            this.grpTransactions.Text = " Account Operations & Transfers ";
            // 
            // lblSelectAccount
            // 
            this.lblSelectAccount.AutoSize = true;
            this.lblSelectAccount.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectAccount.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSelectAccount.Location = new System.Drawing.Point(16, 28);
            this.lblSelectAccount.Name = "lblSelectAccount";
            this.lblSelectAccount.Size = new System.Drawing.Size(92, 15);
            this.lblSelectAccount.TabIndex = 0;
            this.lblSelectAccount.Text = "Active Account:";
            // 
            // cboAccounts
            // 
            this.cboAccounts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAccounts.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboAccounts.FormattingEnabled = true;
            this.cboAccounts.Location = new System.Drawing.Point(120, 24);
            this.cboAccounts.Name = "cboAccounts";
            this.cboAccounts.Size = new System.Drawing.Size(218, 23);
            this.cboAccounts.TabIndex = 1;
            this.cboAccounts.SelectedIndexChanged += new System.EventHandler(this.cboAccounts_SelectedIndexChanged);
            // 
            // btnAddAccount
            // 
            this.btnAddAccount.Location = new System.Drawing.Point(346, 22);
            this.btnAddAccount.Name = "btnAddAccount";
            this.btnAddAccount.Size = new System.Drawing.Size(106, 28);
            this.btnAddAccount.TabIndex = 2;
            this.btnAddAccount.Text = "Add Account";
            this.btnAddAccount.Click += new System.EventHandler(this.btnAddAccount_Click);
            // 
            // lblBalanceHeader
            // 
            this.lblBalanceHeader.AutoSize = true;
            this.lblBalanceHeader.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblBalanceHeader.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblBalanceHeader.Location = new System.Drawing.Point(16, 62);
            this.lblBalanceHeader.Name = "lblBalanceHeader";
            this.lblBalanceHeader.Size = new System.Drawing.Size(95, 13);
            this.lblBalanceHeader.TabIndex = 3;
            this.lblBalanceHeader.Text = "CURRENT BALANCE";
            // 
            // lblBalanceValue
            // 
            this.lblBalanceValue.AutoSize = true;
            this.lblBalanceValue.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblBalanceValue.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblBalanceValue.Location = new System.Drawing.Point(15, 76);
            this.lblBalanceValue.Name = "lblBalanceValue";
            this.lblBalanceValue.Size = new System.Drawing.Size(96, 31);
            this.lblBalanceValue.TabIndex = 4;
            this.lblBalanceValue.Text = "$500.00";
            // 
            // lblAccountRules
            // 
            this.lblAccountRules.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblAccountRules.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAccountRules.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAccountRules.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAccountRules.Location = new System.Drawing.Point(165, 62);
            this.lblAccountRules.Name = "lblAccountRules";
            this.lblAccountRules.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.lblAccountRules.Size = new System.Drawing.Size(287, 52);
            this.lblAccountRules.TabIndex = 5;
            this.lblAccountRules.Text = "Everyday Account: 0% interest | No overdraft | $0 fee";
            this.lblAccountRules.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAmount.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAmount.Location = new System.Drawing.Point(16, 132);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(70, 15);
            this.lblAmount.TabIndex = 6;
            this.lblAmount.Text = "Amount ($):";
            // 
            // txtAmount
            // 
            this.txtAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAmount.Location = new System.Drawing.Point(120, 128);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(110, 24);
            this.txtAmount.TabIndex = 7;
            this.txtAmount.Text = "100.00";
            // 
            // btnDeposit
            // 
            this.btnDeposit.Location = new System.Drawing.Point(240, 126);
            this.btnDeposit.Name = "btnDeposit";
            this.btnDeposit.Size = new System.Drawing.Size(102, 30);
            this.btnDeposit.TabIndex = 8;
            this.btnDeposit.Text = "Deposit";
            this.btnDeposit.Click += new System.EventHandler(this.btnDeposit_Click);
            // 
            // btnWithdraw
            // 
            this.btnWithdraw.Location = new System.Drawing.Point(350, 126);
            this.btnWithdraw.Name = "btnWithdraw";
            this.btnWithdraw.Size = new System.Drawing.Size(102, 30);
            this.btnWithdraw.TabIndex = 9;
            this.btnWithdraw.Text = "Withdraw";
            this.btnWithdraw.Click += new System.EventHandler(this.btnWithdraw_Click);
            // 
            // btnInterest
            // 
            this.btnInterest.Location = new System.Drawing.Point(16, 168);
            this.btnInterest.Name = "btnInterest";
            this.btnInterest.Size = new System.Drawing.Size(214, 32);
            this.btnInterest.TabIndex = 10;
            this.btnInterest.Text = "Calculate & Apply Interest";
            this.btnInterest.Click += new System.EventHandler(this.btnInterest_Click);
            // 
            // btnTransfer
            // 
            this.btnTransfer.Location = new System.Drawing.Point(240, 168);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new System.Drawing.Size(212, 32);
            this.btnTransfer.TabIndex = 11;
            this.btnTransfer.Text = "Intra-Account Transfer...";
            this.btnTransfer.Click += new System.EventHandler(this.btnTransfer_Click);
            // 
            // lblStatusMessage
            // 
            this.lblStatusMessage.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblStatusMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatusMessage.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStatusMessage.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStatusMessage.Location = new System.Drawing.Point(16, 214);
            this.lblStatusMessage.Name = "lblStatusMessage";
            this.lblStatusMessage.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblStatusMessage.Size = new System.Drawing.Size(436, 60);
            this.lblStatusMessage.TabIndex = 12;
            this.lblStatusMessage.Text = "Ready for transactions.";
            this.lblStatusMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpAccountsGrid
            // 
            this.grpAccountsGrid.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAccountsGrid.BackColor = System.Drawing.Color.White;
            this.grpAccountsGrid.Controls.Add(this.dgvAccounts);
            this.grpAccountsGrid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpAccountsGrid.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.grpAccountsGrid.Location = new System.Drawing.Point(502, 76);
            this.grpAccountsGrid.Name = "grpAccountsGrid";
            this.grpAccountsGrid.Size = new System.Drawing.Size(580, 232);
            this.grpAccountsGrid.TabIndex = 3;
            this.grpAccountsGrid.TabStop = false;
            this.grpAccountsGrid.Text = " Customer Accounts Overview (1:N) ";
            // 
            // dgvAccounts
            // 
            this.dgvAccounts.AllowUserToAddRows = false;
            this.dgvAccounts.AllowUserToDeleteRows = false;
            this.dgvAccounts.AllowUserToResizeRows = false;
            this.dgvAccounts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAccounts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAccounts.BackgroundColor = System.Drawing.Color.White;
            this.dgvAccounts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvAccounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAccounts.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvAccounts.Location = new System.Drawing.Point(16, 24);
            this.dgvAccounts.MultiSelect = false;
            this.dgvAccounts.Name = "dgvAccounts";
            this.dgvAccounts.ReadOnly = true;
            this.dgvAccounts.RowHeadersVisible = false;
            this.dgvAccounts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAccounts.Size = new System.Drawing.Size(548, 194);
            this.dgvAccounts.TabIndex = 0;
            this.dgvAccounts.SelectionChanged += new System.EventHandler(this.dgvAccounts_SelectionChanged);
            // 
            // grpHistory
            // 
            this.grpHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpHistory.BackColor = System.Drawing.Color.White;
            this.grpHistory.Controls.Add(this.btnSaveState);
            this.grpHistory.Controls.Add(this.btnReloadState);
            this.grpHistory.Controls.Add(this.btnClearHistory);
            this.grpHistory.Controls.Add(this.lstHistory);
            this.grpHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpHistory.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.grpHistory.Location = new System.Drawing.Point(502, 318);
            this.grpHistory.Name = "grpHistory";
            this.grpHistory.Size = new System.Drawing.Size(580, 290);
            this.grpHistory.TabIndex = 4;
            this.grpHistory.TabStop = false;
            this.grpHistory.Text = " Activity Log & Data Persistence ";
            // 
            // lstHistory
            // 
            this.lstHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstHistory.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lstHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstHistory.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.lstHistory.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lstHistory.FormattingEnabled = true;
            this.lstHistory.HorizontalScrollbar = true;
            this.lstHistory.ItemHeight = 14;
            this.lstHistory.Location = new System.Drawing.Point(16, 24);
            this.lstHistory.Name = "lstHistory";
            this.lstHistory.Size = new System.Drawing.Size(548, 212);
            this.lstHistory.TabIndex = 0;
            // 
            // btnSaveState
            // 
            this.btnSaveState.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveState.Location = new System.Drawing.Point(16, 246);
            this.btnSaveState.Name = "btnSaveState";
            this.btnSaveState.Size = new System.Drawing.Size(115, 30);
            this.btnSaveState.TabIndex = 1;
            this.btnSaveState.Text = "Save JSON";
            this.btnSaveState.Click += new System.EventHandler(this.btnSaveState_Click);
            // 
            // btnReloadState
            // 
            this.btnReloadState.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnReloadState.Location = new System.Drawing.Point(140, 246);
            this.btnReloadState.Name = "btnReloadState";
            this.btnReloadState.Size = new System.Drawing.Size(115, 30);
            this.btnReloadState.TabIndex = 2;
            this.btnReloadState.Text = "Reload JSON";
            this.btnReloadState.Click += new System.EventHandler(this.btnReloadState_Click);
            // 
            // btnClearHistory
            // 
            this.btnClearHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearHistory.Location = new System.Drawing.Point(454, 246);
            this.btnClearHistory.Name = "btnClearHistory";
            this.btnClearHistory.Size = new System.Drawing.Size(110, 30);
            this.btnClearHistory.TabIndex = 3;
            this.btnClearHistory.Text = "Clear Log";
            this.btnClearHistory.Click += new System.EventHandler(this.btnClearHistory_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.White;
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip1.Location = new System.Drawing.Point(0, 622);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1100, 24);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 5;
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(200, 19);
            this.toolStripStatusLabel.Text = "Ready | Persistence: bank_data.json";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            this.ClientSize = new System.Drawing.Size(1100, 646);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.grpHistory);
            this.Controls.Add(this.grpAccountsGrid);
            this.Controls.Add(this.grpTransactions);
            this.Controls.Add(this.grpCustomerManagement);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nova Premier Bank — Customer & Account Workstation";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.grpCustomerManagement.ResumeLayout(false);
            this.grpCustomerManagement.PerformLayout();
            this.grpTransactions.ResumeLayout(false);
            this.grpTransactions.PerformLayout();
            this.grpAccountsGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).EndInit();
            this.grpHistory.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelAccentLine;
        private System.Windows.Forms.Label lblBrandLogo;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblActiveCustomer;
        private System.Windows.Forms.Label lblRoleBadge;
        private System.Windows.Forms.GroupBox grpCustomerManagement;
        private System.Windows.Forms.Label lblSelectCustomer;
        private System.Windows.Forms.ComboBox cboCustomers;
        private System.Windows.Forms.Label lblCustId;
        private System.Windows.Forms.TextBox txtCustId;
        private System.Windows.Forms.Label lblCustName;
        private System.Windows.Forms.TextBox txtCustName;
        private System.Windows.Forms.Label lblCustContact;
        private System.Windows.Forms.TextBox txtCustContact;
        private System.Windows.Forms.CheckBox chkCustStaff;
        private System.Windows.Forms.Button btnCustCreate;
        private System.Windows.Forms.Button btnCustUpdate;
        private System.Windows.Forms.Button btnCustDelete;
        private System.Windows.Forms.Button btnCustClear;
        private System.Windows.Forms.Label lblCustMessage;
        private System.Windows.Forms.GroupBox grpTransactions;
        private System.Windows.Forms.Label lblSelectAccount;
        private System.Windows.Forms.ComboBox cboAccounts;
        private System.Windows.Forms.Button btnAddAccount;
        private System.Windows.Forms.Label lblBalanceHeader;
        private System.Windows.Forms.Label lblBalanceValue;
        private System.Windows.Forms.Label lblAccountRules;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Button btnDeposit;
        private System.Windows.Forms.Button btnWithdraw;
        private System.Windows.Forms.Button btnInterest;
        private System.Windows.Forms.Button btnTransfer;
        private System.Windows.Forms.Label lblStatusMessage;
        private System.Windows.Forms.GroupBox grpAccountsGrid;
        private System.Windows.Forms.DataGridView dgvAccounts;
        private System.Windows.Forms.GroupBox grpHistory;
        private System.Windows.Forms.ListBox lstHistory;
        private System.Windows.Forms.Button btnSaveState;
        private System.Windows.Forms.Button btnReloadState;
        private System.Windows.Forms.Button btnClearHistory;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
    }
}
