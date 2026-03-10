using MyMovie.UI.Styles;
using System.ComponentModel;

namespace MyMovie.UI.CustomControls
{
    public class CustomButton : Button
    {
        private bool _isHovered;

        public CustomButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Colors.PanelBg;
            ForeColor = Colors.TextPrimary;
            Font = new Font("Segoe UI", 10, FontStyle.Regular);
            Size = new Size(120, 40);
            Cursor = Cursors.Hand;
        }

        [Category("Appearance")]
        public Color HoverColor { get; set; } = Colors.HoverBg;

        [Category("Appearance")]
        public bool IsDanger { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            using (var bgBrush = new SolidBrush(IsDanger ? Colors.DangerBg : BackColor))
            {
                e.Graphics.FillRectangle(bgBrush, ClientRectangle);
            }

            // Рамка для опасных кнопок
            if (IsDanger)
            {
                using (var pen = new Pen(Colors.Danger, 1))
                {
                    e.Graphics.DrawRectangle(pen, new Rectangle(0, 0, Width - 1, Height - 1));
                }
            }

            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle,
                IsDanger ? Colors.Danger : ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            BackColor = IsDanger ? Colors.Danger : HoverColor;
            if (IsDanger) ForeColor = Color.White;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            BackColor = IsDanger ? Colors.DangerBg : Colors.PanelBg;
            if (IsDanger) ForeColor = Colors.Danger;
            Invalidate();
        }
    }
}