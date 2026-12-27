using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QuanLyMuaHangHollyWoodFurniture.UI
{
    public static class UiKit
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public static void SetCue(TextBox textBox, string text)
        {
            if (textBox == null) return;
            Action apply = delegate
            {
                if (textBox.IsHandleCreated) SendMessage(textBox.Handle, EM_SETCUEBANNER, new IntPtr(1), text ?? string.Empty);
            };
            textBox.HandleCreated += delegate { apply(); };
            apply();
        }

        public static void WireRounded(Control control, int radius)
        {
            if (control == null) return;
            Action apply = delegate { Round(control, radius); };
            control.Resize += delegate { apply(); };
            control.HandleCreated += delegate { apply(); };
            apply();
        }

        public static void Round(Control control, int radius)
        {
            if (control == null || control.Width <= 1 || control.Height <= 1) return;
            int d = Math.Max(2, radius * 2);
            using (GraphicsPath path = new GraphicsPath())
            {
                Rectangle r = new Rectangle(0, 0, control.Width - 1, control.Height - 1);
                path.AddArc(r.Left, r.Top, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                Region old = control.Region;
                control.Region = new Region(path);
                if (old != null) old.Dispose();
            }
        }

        public static Panel CreateCard()
        {
            Panel card = new Panel { BackColor = Color.White, Padding = new Padding(18), Margin = new Padding(0) };
            WireRounded(card, 9);
            return card;
        }

        public static Label CreateSectionLabel(string text)
        {
            return new Label
            {
                Text = (text ?? string.Empty).ToUpperInvariant(),
                AutoSize = false,
                Height = 30,
                ForeColor = Color.FromArgb(154, 164, 158),
                Font = Theme.Section,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(12, 0, 0, 5),
                UseMnemonic = false
            };
        }
    }
}
