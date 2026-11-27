using System;
using System.Drawing;
using System.Windows.Forms;
using _20240040_MuskanPanwar_BankSprint1;

namespace GUI
{
    /// <summary>
    /// Dedicated Intra-Account Transfer dialog inheriting BaseBankForm.
    /// Allows bank staff to move funds between accounts owned by the active customer.
    /// </summary>
    public class TransferForm : BaseBankForm
    {
        private readonly CustomerController _controller;
        private readonly Customer _customer;
        private readonly Action _onTransferCompleted;

        private ComboBox cboSource = null!;
        private ComboBox cboDestination = null!;
        private TextBox txtAmount = null!;
        private Label lblSourceBalance = null!;
        private Label lblDestBalance = null!;
        private Button btnTransfer = null!;
        private Button btnClose = null!;

        public TransferForm(CustomerController controller, Customer customer, Action onTransferCompleted)
        {
            _controller = controller ?? throw new ArgumentNullException(nameof(controller));
            _customer = customer ?? throw new ArgumentNullException(nameof(customer));
            _onTransferCompleted = onTransferCompleted;

            InitializeCustomComponents();
            PopulateAccountDropdowns();
        }

        private void InitializeCustomComponents()
        {
            Text = "Intra-Account Transfer — Nova Premier Bank";
            ClientSize = new Size(540, 430);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            Panel header = CreateBrandedHeader("Intra-Account Transfer", $"Customer: {_customer.Name} ({_customer.CustomerNumber})");
            Controls.Add(header);

            // Customer Role Strip
            Panel roleBar = new Panel
            {
                Location = new Point(20, 78),
                Size = new Size(500, 36),
                BackColor = CardBg,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblRole = new Label
            {
                Text = _customer.IsStaff
                    ? "Account Tier: Bank Staff (50% discount applied on failed transaction fees)"
                    : "Account Tier: Regular Customer (Standard fee schedule applies)",
                Font = new Font("Segoe UI", 8.5F, _customer.IsStaff ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = _customer.IsStaff ? WarningAmber : TextMuted,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 10, 0)
            };
            roleBar.Controls.Add(lblRole);
            Controls.Add(roleBar);

            // Main Card
            Panel card = new Panel
            {
                Location = new Point(20, 126),
                Size = new Size(500, 232),
                BackColor = CardBg,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Source
            Label lblSrc = new Label
            {
                Text = "From Account (Source)",
                Location = new Point(18, 16),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = TextPrimary
            };
            lblSourceBalance = new Label
            {
                Text = "Balance: $0.00",
                Location = new Point(310, 16),
                Size = new Size(170, 18),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = BrandAccent
            };
            cboSource = new ComboBox
            {
                Location = new Point(18, 38),
                Size = new Size(462, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboSource.SelectedIndexChanged += (s, e) => UpdateAccountBalances();

            // Destination
            Label lblDst = new Label
            {
                Text = "To Account (Destination)",
                Location = new Point(18, 78),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = TextPrimary
            };
            lblDestBalance = new Label
            {
                Text = "Balance: $0.00",
                Location = new Point(310, 78),
                Size = new Size(170, 18),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = SuccessGreen
            };
            cboDestination = new ComboBox
            {
                Location = new Point(18, 100),
                Size = new Size(462, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboDestination.SelectedIndexChanged += (s, e) => UpdateAccountBalances();

            // Amount
            Label lblAmt = new Label
            {
                Text = "Transfer Amount ($)",
                Location = new Point(18, 142),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = TextPrimary
            };
            txtAmount = new TextBox
            {
                Location = new Point(18, 164),
                Size = new Size(180, 26),
                Font = new Font("Segoe UI", 10F),
                Text = "100.00"
            };

            Label lblHint = new Label
            {
                Text = "Transfers are restricted to accounts owned by the same customer.\nOverdraft limits and failed fees apply to the source account.",
                Location = new Point(212, 158),
                Size = new Size(270, 40),
                Font = new Font("Segoe UI", 8F),
                ForeColor = TextMuted
            };

            card.Controls.AddRange(new Control[] { lblSrc, lblSourceBalance, cboSource, lblDst, lblDestBalance, cboDestination, lblAmt, txtAmount, lblHint });
            Controls.Add(card);

            // Buttons
            btnTransfer = new Button
            {
                Text = "Transfer Funds",
                Location = new Point(276, 374),
                Size = new Size(140, 34)
            };
            StylePrimaryButton(btnTransfer);
            btnTransfer.Click += BtnTransfer_Click;

            btnClose = new Button
            {
                Text = "Cancel",
                Location = new Point(426, 374),
                Size = new Size(94, 34)
            };
            StyleSecondaryButton(btnClose);
            btnClose.Click += (s, e) => Close();

            Controls.Add(btnTransfer);
            Controls.Add(btnClose);

            AcceptButton = btnTransfer;
            CancelButton = btnClose;
        }

        private void PopulateAccountDropdowns()
        {
            cboSource.Items.Clear();
            cboDestination.Items.Clear();

            if (_customer.Accounts.Count == 0)
            {
                ShowWarning("This customer has no active accounts.", "No Accounts");
                btnTransfer.Enabled = false;
                return;
            }

            foreach (var acc in _customer.Accounts)
            {
                string label = $"{acc.AccountNumber}  —  {acc.AccountType} (${acc.Balance:F2})";
                cboSource.Items.Add(label);
                cboDestination.Items.Add(label);
            }

            cboSource.SelectedIndex = 0;
            cboDestination.SelectedIndex = cboDestination.Items.Count > 1 ? 1 : 0;
            UpdateAccountBalances();
        }

        private void UpdateAccountBalances()
        {
            if (cboSource.SelectedIndex >= 0 && cboSource.SelectedIndex < _customer.Accounts.Count)
            {
                var src = _customer.Accounts[cboSource.SelectedIndex];
                lblSourceBalance.Text = $"Balance: ${src.Balance:F2}";
            }

            if (cboDestination.SelectedIndex >= 0 && cboDestination.SelectedIndex < _customer.Accounts.Count)
            {
                var dst = _customer.Accounts[cboDestination.SelectedIndex];
                lblDestBalance.Text = $"Balance: ${dst.Balance:F2}";
            }
        }

        private void BtnTransfer_Click(object? sender, EventArgs e)
        {
            if (cboSource.SelectedIndex < 0 || cboDestination.SelectedIndex < 0)
            {
                ShowWarning("Please select both a source and destination account.");
                return;
            }

            if (cboSource.SelectedIndex == cboDestination.SelectedIndex)
            {
                ShowWarning("Source and destination accounts cannot be the same.");
                return;
            }

            if (!decimal.TryParse(txtAmount.Text.Trim(), out decimal amount) || amount <= 0)
            {
                ShowWarning("Please enter a valid positive transfer amount.");
                txtAmount.Focus();
                return;
            }

            Account sourceAcc = _customer.Accounts[cboSource.SelectedIndex];
            Account destAcc = _customer.Accounts[cboDestination.SelectedIndex];

            try
            {
                if (_controller.Transfer(_customer, sourceAcc, destAcc, amount))
                {
                    ShowSuccess(
                        $"Transferred ${amount:F2} from {sourceAcc.AccountNumber} to {destAcc.AccountNumber}.\n\n" +
                        $"{sourceAcc.AccountNumber}: ${sourceAcc.Balance:F2}\n" +
                        $"{destAcc.AccountNumber}: ${destAcc.Balance:F2}",
                        "Transfer Complete");
                    _onTransferCompleted?.Invoke();
                    Close();
                }
            }
            catch (InsufficientFundsException ex)
            {
                ShowError(ex.Message, "Transfer Declined");
                UpdateAccountBalances();
                _onTransferCompleted?.Invoke();
            }
            catch (BankingException ex)
            {
                ShowWarning(ex.Message, "Transfer Rejected");
            }
            catch (Exception ex)
            {
                ShowError("Unexpected error: " + ex.Message);
            }
        }
    }
}
