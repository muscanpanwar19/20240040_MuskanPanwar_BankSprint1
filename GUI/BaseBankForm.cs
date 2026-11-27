using System;
using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    /// <summary>
    /// Base form providing consistent corporate branding, layout tokens,
    /// button styles, and dialog helpers across all Nova Premier Bank screens.
    /// </summary>
    public class BaseBankForm : Form
    {
        // Corporate Palette
        public static readonly Color BrandNavy = Color.FromArgb(15, 23, 42);
        public static readonly Color BrandNavyLight = Color.FromArgb(30, 41, 59);
        public static readonly Color BrandAccent = Color.FromArgb(2, 132, 199);
        public static readonly Color CanvasBg = Color.FromArgb(244, 246, 249);
        public static readonly Color CardBg = Color.White;
        public static readonly Color BorderColor = Color.FromArgb(220, 226, 234);
        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color SuccessGreen = Color.FromArgb(22, 128, 61);
        public static readonly Color DangerRed = Color.FromArgb(185, 28, 28);
        public static readonly Color WarningAmber = Color.FromArgb(180, 83, 9);

        public BaseBankForm()
        {
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            BackColor = CanvasBg;
            ForeColor = TextPrimary;
            StartPosition = FormStartPosition.CenterParent;
        }

        /// <summary>
        /// Creates a clean corporate header bar with a subtle bottom accent line.
        /// </summary>
        protected Panel CreateBrandedHeader(string title, string subtitle, int height = 64)
        {
            Panel container = new Panel
            {
                Dock = DockStyle.Top,
                Height = height,
                BackColor = BrandNavy
            };

            Panel accentLine = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 3,
                BackColor = BrandAccent
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.White,
                Location = new Point(20, 10),
                AutoSize = true
            };

            Label lblSub = new Label
            {
                Text = subtitle,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(21, 35),
                AutoSize = true
            };

            container.Controls.Add(lblTitle);
            container.Controls.Add(lblSub);
            container.Controls.Add(accentLine);
            return container;
        }

        protected void ShowSuccess(string message, string title = "Success")
        {
            MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected void ShowWarning(string message, string title = "Notice")
        {
            MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        protected void ShowError(string message, string title = "Error")
        {
            MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected void StylePrimaryButton(Button btn)
        {
            btn.BackColor = BrandAccent;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(3, 105, 161);
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        protected void StyleSuccessButton(Button btn)
        {
            btn.BackColor = SuccessGreen;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 101, 52);
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        protected void StyleSecondaryButton(Button btn)
        {
            btn.BackColor = Color.White;
            btn.ForeColor = TextPrimary;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
        }

        protected void StyleDangerOutlineButton(Button btn)
        {
            btn.BackColor = Color.White;
            btn.ForeColor = DangerRed;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
        }
    }
}
