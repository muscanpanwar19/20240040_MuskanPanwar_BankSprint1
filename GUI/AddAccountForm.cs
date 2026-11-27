using System;
using System.Drawing;
using System.Windows.Forms;
using _20240040_MuskanPanwar_BankSprint1;

namespace GUI
{
    /// <summary>
    /// Dynamic Account Creation dialog inheriting BaseBankForm.
    /// Allows bank staff to open new Everyday, Investment, or Omni accounts for a customer at runtime.
    /// </summary>
    public class AddAccountForm : BaseBankForm
    {
        private readonly CustomerController _controller;
        private readonly Customer _customer;
        private readonly Action _onAccountCreated;

        private ComboBox cboAccountType = null!;
        private TextBox txtAccountNumber = null!;
        private TextBox txtInitialDeposit = null!;
        private TextBox txtInterestRate = null!;
        private TextBox txtOverdraftLimit = null!;
        private Label lblTypeInfo = null!;
        private Button btnCreate = null!;
        private Button btnCancel = null!;

        public AddAccountForm(CustomerController controller, Customer customer, Action onAccountCreated)
        {
            _controller = controller ?? throw new ArgumentNullException(nameof(controller));
            _customer = customer ?? throw new ArgumentNullException(nameof(customer));
            _onAccountCreated = onAccountCreated;

            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            Text = "Open New Account — Nova Premier Bank";
            ClientSize = new Size(500, 420);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            Panel header = CreateBrandedHeader("Open New Account", $"Assign a new account to {_customer.Name} ({_customer.CustomerNumber})");
            Controls.Add(header);

            Panel card = new Panel
            {
                Location = new Point(20, 80),
                Size = new Size(460, 268),
                BackColor = CardBg,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Row 1: Type & Number
            Label lblType = new Label { Text = "Account Type", Location = new Point(18, 16), AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            cboAccountType = new ComboBox { Location = new Point(18, 38), Size = new Size(202, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboAccountType.Items.AddRange(new object[] { "Everyday Account", "Investment Account", "Omni Account" });
            cboAccountType.SelectedIndex = 0;
            cboAccountType.SelectedIndexChanged += CboAccountType_SelectedIndexChanged;

            Label lblNum = new Label { Text = "Account Number", Location = new Point(238, 16), AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            txtAccountNumber = new TextBox { Location = new Point(238, 38), Size = new Size(202, 26) };

            // Row 2: Initial Deposit & Interest Rate
            Label lblDep = new Label { Text = "Opening Deposit ($)", Location = new Point(18, 78), AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            txtInitialDeposit = new TextBox { Location = new Point(18, 100), Size = new Size(202, 26), Text = "250.00" };

            Label lblRate = new Label { Text = "Interest Rate (%)", Location = new Point(238, 78), AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            txtInterestRate = new TextBox { Location = new Point(238, 100), Size = new Size(202, 26), Text = "4.50", Enabled = false };

            // Row 3: Overdraft Limit
            Label lblOd = new Label { Text = "Overdraft Limit ($)", Location = new Point(18, 140), AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            txtOverdraftLimit = new TextBox { Location = new Point(18, 162), Size = new Size(202, 26), Text = "500.00", Enabled = false };

            // Info Box
            lblTypeInfo = new Label
            {
                Text = "Everyday Account: 0% interest, no overdraft facility, and $0 failed transaction fees.",
                Location = new Point(18, 202),
                Size = new Size(422, 48),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = TextMuted,
                BackColor = CanvasBg,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(8, 6, 8, 6)
            };

            card.Controls.AddRange(new Control[] { lblType, cboAccountType, lblNum, txtAccountNumber, lblDep, txtInitialDeposit, lblRate, txtInterestRate, lblOd, txtOverdraftLimit, lblTypeInfo });
            Controls.Add(card);

            btnCreate = new Button { Text = "Open Account", Location = new Point(246, 364), Size = new Size(130, 34) };
            StyleSuccessButton(btnCreate);
            btnCreate.Click += BtnCreate_Click;

            btnCancel = new Button { Text = "Cancel", Location = new Point(386, 364), Size = new Size(94, 34) };
            StyleSecondaryButton(btnCancel);
            btnCancel.Click += (s, e) => Close();

            Controls.Add(btnCreate);
            Controls.Add(btnCancel);

            AcceptButton = btnCreate;
            CancelButton = btnCancel;
            SuggestAccountNumber();
        }

        private void CboAccountType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SuggestAccountNumber();
            switch (cboAccountType.SelectedIndex)
            {
                case 0:
                    txtInterestRate.Enabled = false;
                    txtOverdraftLimit.Enabled = false;
                    lblTypeInfo.Text = "Everyday Account: 0% interest, no overdraft facility, and $0 failed transaction fees.";
                    break;
                case 1:
                    txtInterestRate.Enabled = true;
                    txtOverdraftLimit.Enabled = false;
                    lblTypeInfo.Text = "Investment Account: Variable interest on positive balance. Failed withdrawals incur $10 fee ($5 staff).";
                    break;
                case 2:
                    txtInterestRate.Enabled = true;
                    txtOverdraftLimit.Enabled = true;
                    lblTypeInfo.Text = "Omni Account: Overdraft up to limit, interest on balances over $1,000, $10 failed fee ($5 staff).";
                    break;
            }
        }

        private void SuggestAccountNumber()
        {
            string prefix = cboAccountType.SelectedIndex switch { 1 => "INV", 2 => "OMN", _ => "ED" };
            txtAccountNumber.Text = $"{prefix}-{_customer.CustomerNumber}-0{_customer.Accounts.Count + 1}";
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            string accNum = txtAccountNumber.Text.Trim();
            if (string.IsNullOrWhiteSpace(accNum))
            {
                ShowWarning("Please enter an account number.");
                txtAccountNumber.Focus();
                return;
            }

            if (!decimal.TryParse(txtInitialDeposit.Text.Trim(), out decimal initialDeposit) || initialDeposit < 0)
            {
                ShowWarning("Opening deposit must be $0.00 or greater.");
                txtInitialDeposit.Focus();
                return;
            }

            decimal interestRate = 0m;
            decimal overdraftLimit = 0m;

            if (txtInterestRate.Enabled && (!decimal.TryParse(txtInterestRate.Text.Trim(), out interestRate) || interestRate < 0))
            {
                ShowWarning("Please enter a valid non-negative interest rate.");
                txtInterestRate.Focus();
                return;
            }

            if (txtOverdraftLimit.Enabled && (!decimal.TryParse(txtOverdraftLimit.Text.Trim(), out overdraftLimit) || overdraftLimit < 0))
            {
                ShowWarning("Please enter a valid non-negative overdraft limit.");
                txtOverdraftLimit.Focus();
                return;
            }

            string rawType = cboAccountType.SelectedIndex switch { 1 => "Investment", 2 => "Omni", _ => "Everyday" };

            try
            {
                Account newAcc = _controller.AddAccount(_customer.CustomerNumber, rawType, accNum, initialDeposit, interestRate, overdraftLimit);
                ShowSuccess($"Opened {newAcc.AccountType} account {newAcc.AccountNumber} with balance ${newAcc.Balance:F2}.", "Account Opened");
                _onAccountCreated?.Invoke();
                Close();
            }
            catch (ArgumentException ex)
            {
                ShowWarning(ex.Message, "Validation Error");
            }
            catch (Exception ex)
            {
                ShowError("Could not create account: " + ex.Message);
            }
        }
    }
}
