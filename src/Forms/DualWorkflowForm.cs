using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms
{
    public class DualWorkflowForm : Form
    {
        private readonly FlowLayoutPanel nav = new FlowLayoutPanel();
        private readonly Panel content = new Panel();
        private readonly List<Button> tabs = new List<Button>();
        private Form current;
        private Button active;

        protected DualWorkflowForm(string title, string subtitle)
        {
            Theme.Apply(this);
            Text = title;
            ClientSize = new Size(1180, 760);
            MinimumSize = new Size(0, 0);

            Panel head = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = Theme.Canvas, Padding = new Padding(28, 14, 28, 4) };
            Controls.Add(head);
            var heading = new Label { Text = title, Font = Theme.PageTitle, ForeColor = Theme.Ink, AutoSize = true, UseMnemonic = false };
            var description = new Label { Text = subtitle, Font = new Font("Segoe UI", 9F), ForeColor = Theme.Muted, AutoSize = true, UseMnemonic = false };
            head.Controls.Add(heading); head.Controls.Add(description);
            Theme.LayoutPageHeading(head, heading, description);

            Panel navHost = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Theme.Canvas, Padding = new Padding(24, 2, 24, 10) };
            Controls.Add(navHost); navHost.BringToFront();
            nav.Dock = DockStyle.Fill; nav.FlowDirection = FlowDirection.LeftToRight; nav.WrapContents = false; nav.AutoScroll = true; nav.BackColor = Color.White; nav.Padding = new Padding(8, 5, 8, 5);
            navHost.Controls.Add(nav); UiKit.WireRounded(nav, 9);

            content.Dock = DockStyle.Fill; content.BackColor = Theme.Canvas; Controls.Add(content); content.BringToFront();
            Shown += delegate { if (tabs.Count > 0) tabs[0].PerformClick(); };
        }

        protected void AddView(string text, Func<Form> factory)
        {
            Button b = new Button { Text = text, Width = 190, Height = 38, Margin = new Padding(4, 1, 4, 1), FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = Theme.Muted, Font = new Font("Segoe UI Semibold", 9F), Cursor = Cursors.Hand, Tag = factory, UseMnemonic = false };
            b.FlatAppearance.BorderSize = 0; UiKit.WireRounded(b, 7);
            b.Click += delegate { OpenView(b, (Func<Form>)b.Tag); };
            nav.Controls.Add(b); tabs.Add(b);
        }

        private void OpenView(Button button, Func<Form> factory)
        {
            if (active != null) { active.BackColor = Color.White; active.ForeColor = Theme.Muted; }
            active = button; active.BackColor = Theme.Mint; active.ForeColor = Theme.Forest;
            if (current != null) { content.Controls.Remove(current); current.Close(); current.Dispose(); current = null; }
            current = factory(); current.TopLevel = false; current.FormBorderStyle = FormBorderStyle.None; current.Dock = DockStyle.Fill;
            content.Controls.Add(current); current.Show();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && current != null) { current.Close(); current.Dispose(); current = null; }
            base.Dispose(disposing);
        }
    }
}
