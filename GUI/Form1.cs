using System;
using System.Drawing;
using System.Windows.Forms;
using _20240040_MuskanPanwar_BankSprint1;

namespace GUI
{
    /// <summary>
    /// Primary Banking Workstation inheriting BaseBankForm.
    /// Acts strictly as the MVC View, delegating all business logic and persistence to CustomerController.
    /// </summary>
    public partial class Form1 : BaseBankForm
    {
        private readonly CustomerController _controller;
        private Customer? _selectedCustomer;
        private bool _syncingSelection = false;

        public Form1()
        {
            InitializeComponent();
            _controller = new CustomerController();
            ApplyButtonTheme();
            ConfigureAccountsGrid();
        }

        private void ApplyButtonTheme()
        {
            StyleSuccessButton(btnCustCreate);
            StyleSecondaryButton(btnCustUpdate);
            StyleDangerOutlineButton(btnCustDelete);
            StyleSecondaryButton(btnCustClear);

            StyleSecondaryButton(btnAddAccount);
            StyleSuccessButton(btnDeposit);
            StyleDangerOutlineButton(btnWithdraw);
            StyleSecondaryButton(btnInterest);
            StylePrimaryButton(btnTransfer);

            StyleSecondaryButton(btnSaveState);
            StyleSecondaryButton(btnReloadState);
            StyleSecondaryButton(btnClearHistory);
        }

        private void ConfigureAccountsGrid()
        {
            dgvAccounts.Columns.Clear();
            dgvAccounts.Columns.Add("AccountNo", "Account No");
            dgvAccounts.Columns.Add("Type", "Type");
            dgvAccounts.Columns.Add("Balance", "Balance");
            dgvAccounts.Columns.Add("Terms", "Terms");
            dgvAccounts.Columns.Add("Status", "Last Status");

            dgvAccounts.Columns["AccountNo"].FillWeight = 18;
            dgvAccounts.Columns["Type"].FillWeight = 15;
            dgvAccounts.Columns["Balance"].FillWeight = 16;
            dgvAccounts.Columns["Terms"].FillWeight = 23;
            dgvAccounts.Columns["Status"].FillWeight = 28;

            dgvAccounts.EnableHeadersVisualStyles = false;
            dgvAccounts.ColumnHeadersDefaultCellStyle.BackColor = BrandNavy;
            dgvAccounts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvAccounts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dgvAccounts.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F);
            dgvAccounts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 242, 254);
            dgvAccounts.DefaultCellStyle.SelectionForeColor = BrandNavy;
        }

        // =========================================================================
        // LIFECYCLE & DATA PERSISTENCE
        // =========================================================================

        private void Form1_Load(object sender, EventArgs e)
        {
            AddHistoryLog("System initialized.");
            try
            {
                bool loaded = _controller.LoadFromFile();
                if (loaded)
                {
                    AddHistoryLog($"Loaded {_controller.CustomerCount} customers from {_controller.PersistenceFilePath}.");
                }
                else
                {
                    AddHistoryLog("No saved data file found. Loaded default customers.");
                }
            }
            catch (Exception ex)
            {
                AddHistoryLog($"Load error: {ex.Message}");
                ShowError($"Failed to load saved data: {ex.Message}\nStarting with default records.", "Load Warning");
            }

            RefreshCustomerDropdown();
            UpdateStatusBar();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                _controller.SaveToFile();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to auto-save application state on exit:\n{ex.Message}", "Auto-Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStatusBar()
        {
            toolStripStatusLabel.Text = $"Ready  |  Customers: {_controller.CustomerCount}  |  Storage: {_controller.PersistenceFilePath} (Auto-save enabled)";
        }

        private void btnSaveState_Click(object sender, EventArgs e)
        {
            try
            {
                _controller.SaveToFile();
                AddHistoryLog($"Saved {_controller.CustomerCount} customers to {_controller.PersistenceFilePath}.");
                ShowSuccess($"Saved {_controller.CustomerCount} customer records to '{_controller.PersistenceFilePath}'.", "Data Saved");
            }
            catch (Exception ex)
            {
                ShowError("Error saving system state: " + ex.Message, "Save Failed");
            }
        }

        private void btnReloadState_Click(object sender, EventArgs e)
        {
            try
            {
                if (_controller.LoadFromFile())
                {
                    RefreshCustomerDropdown();
                    UpdateStatusBar();
                    AddHistoryLog($"Reloaded {_controller.CustomerCount} customers from {_controller.PersistenceFilePath}.");
                    ShowSuccess($"Reloaded {_controller.CustomerCount} customer records from storage.", "Data Loaded");
                }
                else
                {
                    ShowWarning($"File '{_controller.PersistenceFilePath}' does not exist yet.", "File Not Found");
                }
            }
            catch (Exception ex)
            {
                ShowError("Error reloading system state: " + ex.Message, "Load Failed");
            }
        }

        // =========================================================================
        // CUSTOMER DATA BINDING & CRUD
        // =========================================================================

        private void RefreshCustomerDropdown(string? selectCustomerNumber = null)
        {
            cboCustomers.Items.Clear();

            var customers = _controller.GetAllCustomers();
            if (customers.Count == 0)
            {
                _selectedCustomer = null;
                ClearCustomerFields();
                cboAccounts.Items.Clear();
                dgvAccounts.Rows.Clear();
                ResetAccountDisplay();
                lblActiveCustomer.Text = "No Customers Registered";
                lblRoleBadge.Text = "No Active Role";
                lblCustMessage.Text = "No customer records exist. Enter details above to register.";
                UpdateStatusBar();
                return;
            }

            int selectedIndex = 0;
            for (int i = 0; i < customers.Count; i++)
            {
                Customer c = customers[i];
                string roleTag = c.IsStaff ? " [Staff]" : " [Regular]";
                cboCustomers.Items.Add($"{c.CustomerNumber} - {c.Name}{roleTag}");

                if (selectCustomerNumber != null && string.Equals(c.CustomerNumber, selectCustomerNumber, StringComparison.OrdinalIgnoreCase))
                {
                    selectedIndex = i;
                }
            }

            cboCustomers.SelectedIndex = selectedIndex;
            UpdateStatusBar();
        }

        private void cboCustomers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCustomers.SelectedIndex < 0) return;

            var customers = _controller.GetAllCustomers();
            if (cboCustomers.SelectedIndex < customers.Count)
            {
                _selectedCustomer = customers[cboCustomers.SelectedIndex];
                PopulateCustomerFields(_selectedCustomer);
                PopulateAccountViews();
                UpdateHeaderInfo();
            }
        }

        private void PopulateCustomerFields(Customer customer)
        {
            if (customer == null) return;

            txtCustId.Text = customer.CustomerNumber;
            txtCustId.ReadOnly = true;
            txtCustName.Text = customer.Name;
            txtCustContact.Text = customer.ContactDetails;
            chkCustStaff.Checked = customer.IsStaff;

            lblCustMessage.ForeColor = TextMuted;
            lblCustMessage.Text = $"Viewing {customer.Name} ({customer.CustomerNumber}) — {customer.Accounts.Count} active account(s).";
        }

        private void UpdateHeaderInfo()
        {
            if (_selectedCustomer == null) return;

            lblActiveCustomer.Text = $"Active: {_selectedCustomer.Name} ({_selectedCustomer.CustomerNumber})";
            if (_selectedCustomer.IsStaff)
            {
                lblRoleBadge.Text = "Bank Staff (50% Fee Discount)";
                lblRoleBadge.ForeColor = Color.FromArgb(245, 158, 11);
            }
            else
            {
                lblRoleBadge.Text = "Regular Customer";
                lblRoleBadge.ForeColor = Color.FromArgb(148, 163, 184);
            }
        }

        private void btnCustCreate_Click(object sender, EventArgs e)
        {
            string id = txtCustId.Text.Trim();
            string name = txtCustName.Text.Trim();
            string contact = txtCustContact.Text.Trim();
            bool isStaff = chkCustStaff.Checked;

            try
            {
                Customer newCust = _controller.CreateCustomer(id, name, contact, isStaff);
                AddHistoryLog($"Created customer {newCust.Name} ({newCust.CustomerNumber}).");

                lblCustMessage.ForeColor = SuccessGreen;
                lblCustMessage.Text = $"Customer '{newCust.Name}' registered with standard accounts.";

                RefreshCustomerDropdown(newCust.CustomerNumber);
            }
            catch (ArgumentException ex)
            {
                ShowWarning(ex.Message, "Validation Error");
                lblCustMessage.ForeColor = DangerRed;
                lblCustMessage.Text = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message, "Duplicate ID");
                lblCustMessage.ForeColor = DangerRed;
                lblCustMessage.Text = ex.Message;
            }
            catch (Exception ex)
            {
                ShowError("Unexpected error creating customer: " + ex.Message);
            }
        }

        private void btnCustUpdate_Click(object sender, EventArgs e)
        {
            string id = txtCustId.Text.Trim();
            string name = txtCustName.Text.Trim();
            string contact = txtCustContact.Text.Trim();
            bool isStaff = chkCustStaff.Checked;

            if (string.IsNullOrWhiteSpace(id))
            {
                ShowWarning("Please select a customer to update.", "Selection Required");
                return;
            }

            try
            {
                _controller.UpdateCustomer(id, name, contact, isStaff);
                AddHistoryLog($"Updated customer {id} ({name}, Staff={isStaff}).");

                lblCustMessage.ForeColor = BrandAccent;
                lblCustMessage.Text = $"Updated profile for '{name}'.";

                RefreshCustomerDropdown(id);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message, "Update Error");
                lblCustMessage.ForeColor = DangerRed;
                lblCustMessage.Text = ex.Message;
            }
        }

        private void btnCustDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCustomer == null)
            {
                ShowWarning("Please select a customer to delete.", "Selection Required");
                return;
            }

            string customerId = _selectedCustomer.CustomerNumber;
            string customerName = _selectedCustomer.Name;

            if (MessageBox.Show(this,
                $"Delete customer '{customerName}' ({customerId}) and all associated accounts?",
                "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (_controller.DeleteCustomer(customerId))
                {
                    AddHistoryLog($"Deleted customer {customerName} ({customerId}).");
                    lblCustMessage.ForeColor = DangerRed;
                    lblCustMessage.Text = $"Deleted customer '{customerName}'.";
                    RefreshCustomerDropdown();
                }
            }
        }

        private void btnCustClear_Click(object sender, EventArgs e)
        {
            ClearCustomerFields();
            txtCustId.Focus();
            lblCustMessage.ForeColor = TextMuted;
            lblCustMessage.Text = "Enter new customer ID, name, and contact, then click Add.";
        }

        private void ClearCustomerFields()
        {
            txtCustId.ReadOnly = false;
            txtCustId.Clear();
            txtCustName.Clear();
            txtCustContact.Clear();
            chkCustStaff.Checked = false;
        }

        // =========================================================================
        // ACCOUNT SELECTION, GRID OVERVIEW & DYNAMIC CREATION
        // =========================================================================

        private void PopulateAccountViews(string? selectAccountNumber = null)
        {
            _syncingSelection = true;
            cboAccounts.Items.Clear();
            dgvAccounts.Rows.Clear();

            if (_selectedCustomer == null || _selectedCustomer.Accounts == null)
            {
                _syncingSelection = false;
                ResetAccountDisplay();
                return;
            }

            int selectedIndex = 0;
            for (int i = 0; i < _selectedCustomer.Accounts.Count; i++)
            {
                Account acc = _selectedCustomer.Accounts[i];
                cboAccounts.Items.Add($"{acc.AccountNumber} ({acc.AccountType})");

                string terms = acc switch
                {
                    InvestmentAccount inv => $"{inv.InterestRate:F1}% | Fee ${inv.FailedFee:F0}",
                    OmniAccount omni => $"{omni.InterestRate:F1}% >$1k | OD ${omni.OverdraftLimit:F0}",
                    _ => "0% | No OD | $0 Fee"
                };

                string balStr = acc.Balance < 0 ? $"-${Math.Abs(acc.Balance):F2}" : $"${acc.Balance:F2}";
                dgvAccounts.Rows.Add(acc.AccountNumber, acc.AccountType, balStr, terms, acc.LastTransactionStatus);

                if (selectAccountNumber != null && string.Equals(acc.AccountNumber, selectAccountNumber, StringComparison.OrdinalIgnoreCase))
                {
                    selectedIndex = i;
                }
            }

            _syncingSelection = false;

            if (cboAccounts.Items.Count > 0)
            {
                cboAccounts.SelectedIndex = selectedIndex;
                if (selectedIndex < dgvAccounts.Rows.Count)
                {
                    dgvAccounts.Rows[selectedIndex].Selected = true;
                }
            }
            else
            {
                ResetAccountDisplay();
            }
        }

        private Account? GetSelectedAccount()
        {
            if (_selectedCustomer == null) return null;
            if (cboAccounts.SelectedIndex >= 0 && cboAccounts.SelectedIndex < _selectedCustomer.Accounts.Count)
            {
                return _selectedCustomer.Accounts[cboAccounts.SelectedIndex];
            }
            return null;
        }

        private void cboAccounts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_syncingSelection) return;
            _syncingSelection = true;
            if (cboAccounts.SelectedIndex >= 0 && cboAccounts.SelectedIndex < dgvAccounts.Rows.Count)
            {
                dgvAccounts.Rows[cboAccounts.SelectedIndex].Selected = true;
            }
            _syncingSelection = false;
            UpdateAccountDisplay();
        }

        private void dgvAccounts_SelectionChanged(object sender, EventArgs e)
        {
            if (_syncingSelection || dgvAccounts.SelectedRows.Count == 0) return;
            int idx = dgvAccounts.SelectedRows[0].Index;
            _syncingSelection = true;
            if (idx >= 0 && idx < cboAccounts.Items.Count)
            {
                cboAccounts.SelectedIndex = idx;
            }
            _syncingSelection = false;
            UpdateAccountDisplay();
        }

        private void UpdateAccountDisplay()
        {
            Account? acc = GetSelectedAccount();
            if (acc == null)
            {
                ResetAccountDisplay();
                return;
            }

            lblBalanceValue.Text = acc.Balance < 0 ? $"-${Math.Abs(acc.Balance):F2}" : $"${acc.Balance:F2}";
            lblBalanceValue.ForeColor = acc.Balance < 0 ? DangerRed : BrandAccent;

            lblStatusMessage.ForeColor = TextPrimary;
            lblStatusMessage.Text = acc.LastTransactionStatus;

            if (acc is EverydayAccount)
            {
                lblAccountRules.Text = "Everyday Account: 0% interest | No overdraft | $0 failed fee.";
            }
            else if (acc is InvestmentAccount inv)
            {
                lblAccountRules.Text = $"Investment Account: {inv.InterestRate:F1}% interest | No overdraft | Failed fee ${inv.FailedFee:F2} (${inv.FailedFee * 0.5m:F2} staff).";
            }
            else if (acc is OmniAccount omni)
            {
                lblAccountRules.Text = $"Omni Account: {omni.InterestRate:F1}% interest on >$1,000 | Overdraft ${omni.OverdraftLimit:F2} | Failed fee ${omni.FailedFee:F2}.";
            }
        }

        private void ResetAccountDisplay()
        {
            lblBalanceValue.Text = "$0.00";
            lblBalanceValue.ForeColor = BrandAccent;
            lblAccountRules.Text = "No account selected.";
            lblStatusMessage.Text = "No active account.";
        }

        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            if (_selectedCustomer == null)
            {
                ShowWarning("Please select a customer first.", "Selection Required");
                return;
            }

            using var form = new AddAccountForm(_controller, _selectedCustomer, () =>
            {
                PopulateAccountViews();
                PopulateCustomerFields(_selectedCustomer);
                AddHistoryLog($"Opened new account for {_selectedCustomer.Name} (Total: {_selectedCustomer.Accounts.Count}).");
            });
            form.ShowDialog(this);
        }

        // =========================================================================
        // TRANSACTIONS & INTRA-ACCOUNT TRANSFERS
        // =========================================================================

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            Account? acc = GetSelectedAccount();
            if (acc == null) { ShowWarning("Please select an account first."); return; }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                ShowError("Please enter a valid numeric amount.", "Invalid Input");
                return;
            }

            try
            {
                _controller.Deposit(acc, amount);
                PopulateAccountViews(acc.AccountNumber);
                lblStatusMessage.ForeColor = SuccessGreen;
                AddHistoryLog($"DEPOSIT {acc.AccountNumber}: +${amount:F2} -> ${acc.Balance:F2}");
            }
            catch (BankingException ex)
            {
                lblStatusMessage.ForeColor = DangerRed;
                lblStatusMessage.Text = ex.Message;
                AddHistoryLog($"DEPOSIT REJECTED {acc.AccountNumber}: {ex.Message}");
                ShowWarning(ex.Message, "Deposit Rejected");
            }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            Account? acc = GetSelectedAccount();
            if (acc == null) { ShowWarning("Please select an account first."); return; }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                ShowError("Please enter a valid numeric amount.", "Invalid Input");
                return;
            }

            try
            {
                _controller.Withdraw(acc, amount);
                PopulateAccountViews(acc.AccountNumber);
                lblStatusMessage.ForeColor = SuccessGreen;
                AddHistoryLog($"WITHDRAW {acc.AccountNumber}: -${amount:F2} -> ${acc.Balance:F2}");
            }
            catch (InsufficientFundsException ex)
            {
                PopulateAccountViews(acc.AccountNumber);
                lblStatusMessage.ForeColor = DangerRed;
                lblStatusMessage.Text = ex.Message;
                AddHistoryLog($"DECLINED {acc.AccountNumber}: {ex.Message}");
                ShowError(ex.Message, "Insufficient Funds");
            }
            catch (BankingException ex)
            {
                lblStatusMessage.ForeColor = DangerRed;
                lblStatusMessage.Text = ex.Message;
                AddHistoryLog($"ERROR {acc.AccountNumber}: {ex.Message}");
                ShowWarning(ex.Message, "Transaction Error");
            }
        }

        private void btnInterest_Click(object sender, EventArgs e)
        {
            Account? acc = GetSelectedAccount();
            if (acc == null) { ShowWarning("Please select an account first."); return; }

            try
            {
                decimal interest = _controller.CalculateInterest(acc);
                PopulateAccountViews(acc.AccountNumber);
                lblStatusMessage.ForeColor = interest > 0 ? SuccessGreen : TextMuted;
                AddHistoryLog($"INTEREST {acc.AccountNumber}: +${interest:F2} -> ${acc.Balance:F2}");
            }
            catch (Exception ex)
            {
                ShowError("Error calculating interest: " + ex.Message);
            }
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            if (_selectedCustomer == null) { ShowWarning("Please select a customer first."); return; }
            if (_selectedCustomer.Accounts.Count < 2)
            {
                ShowWarning("This customer needs at least 2 accounts to perform an intra-account transfer.", "Insufficient Accounts");
                return;
            }

            string? currentAcc = GetSelectedAccount()?.AccountNumber;
            using var transferForm = new TransferForm(_controller, _selectedCustomer, () =>
            {
                PopulateAccountViews(currentAcc);
                AddHistoryLog($"TRANSFER completed for {_selectedCustomer.Name}.");
            });
            transferForm.ShowDialog(this);
        }

        private void AddHistoryLog(string message)
        {
            string timeStamp = DateTime.Now.ToString("HH:mm:ss");
            lstHistory.Items.Add($"[{timeStamp}] {message}");
            lstHistory.TopIndex = lstHistory.Items.Count - 1;
        }

        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            lstHistory.Items.Clear();
            AddHistoryLog("Log cleared.");
        }
    }
}
