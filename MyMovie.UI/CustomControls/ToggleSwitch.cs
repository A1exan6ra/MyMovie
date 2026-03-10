using MyMovie.UI.Styles;
using System.Drawing.Drawing2D;

namespace MyMovie.UI.CustomControls
{
    public class ToggleSwitch : Control
    {
        private bool _checked = true;
        private Rectangle _toggleRect;
        private bool _isHovered;

        public ToggleSwitch()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.UserPaint |
                    ControlStyles.DoubleBuffer |
                    ControlStyles.ResizeRedraw, true);

            Size = new Size(48, 24);
            Cursor = Cursors.Hand;
        }

        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    Invalidate();
                    CheckedChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public event EventHandler? CheckedChanged;

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Фон переключателя
            var bgColor = _checked ? Colors.Success : Colors.InputBorder;
            if (_isHovered) bgColor = ControlPaint.Light(bgColor);

            using (var bgBrush = new SolidBrush(bgColor))
            {
                e.Graphics.FillPath(bgBrush, GetRoundedRectangle(new Rectangle(2, 2, 44, 20), 10));
            }

            // Кружок
            var knobX = _checked ? 26 : 4;
            using (var knobBrush = new SolidBrush(Color.White))
            {
                e.Graphics.FillEllipse(knobBrush, knobX, 4, 16, 16);
            }

            // Обводка
            using (var pen = new Pen(Colors.Border))
            {
                e.Graphics.DrawPath(pen, GetRoundedRectangle(new Rectangle(2, 2, 44, 20), 10));
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            Checked = !Checked;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            Invalidate();
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
