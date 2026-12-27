using System;
using System.Drawing;
using System.Windows.Forms;
namespace QuanLyMuaHangHollyWoodFurniture.UI
{
    public static class AppMessage
    {
        public static DialogResult Show(string text, string caption = "HOLLY WOOD FURNITURE", MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        { return Show(Form.ActiveForm,text,caption,buttons,icon,defaultButton); }
        public static DialogResult Show(IWin32Window owner, string text, string caption = "HOLLY WOOD FURNITURE", MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        {
            bool yesNo = buttons == MessageBoxButtons.YesNo;
            if(buttons != MessageBoxButtons.OK && !yesNo) return MessageBox.Show(owner,text,caption,buttons,icon,defaultButton);
            using(var f=new Form { Text=caption, FormBorderStyle=FormBorderStyle.FixedDialog, StartPosition=owner==null?FormStartPosition.CenterScreen:FormStartPosition.CenterParent, MaximizeBox=false, MinimizeBox=false, ShowInTaskbar=false, ClientSize=new Size(530,210), BackColor=Color.White, Font=new Font("Segoe UI",10F) })
            {
                var heading=new Label { Text=caption, Dock=DockStyle.Top, Height=50, Padding=new Padding(18,12,18,4), Font=new Font("Segoe UI Semibold",13F), ForeColor=Theme.Forest };
                var footer=new FlowLayoutPanel { Dock=DockStyle.Bottom, Height=60, FlowDirection=FlowDirection.RightToLeft, Padding=new Padding(14,10,14,10), WrapContents=false, BackColor=Theme.Canvas };
                var ok=new Button { Text=yesNo?"Xác nhận":"Đóng", Size=new Size(110,36), DialogResult=yesNo?DialogResult.Yes:DialogResult.OK }; Theme.StylePrimary(ok); footer.Controls.Add(ok);
                Button cancel=null;
                if(yesNo) { cancel=new Button { Text="Hủy bỏ", Size=new Size(100,36), DialogResult=DialogResult.No }; Theme.StyleSecondary(cancel); footer.Controls.Add(cancel); f.CancelButton=cancel; }
                else f.CancelButton=ok;
                var panel=new Panel { Dock=DockStyle.Fill, AutoScroll=true, Padding=new Padding(18,8,18,8) };
                var msg=new Label { Text=text??"", AutoSize=true, MaximumSize=new Size(480,0), ForeColor=icon==MessageBoxIcon.Error?Theme.Red:Theme.Ink, UseMnemonic=false, Location=new Point(18,8) };
                panel.Controls.Add(msg); f.Controls.Add(panel); f.Controls.Add(footer); f.Controls.Add(heading);
                int height=TextRenderer.MeasureText(msg.Text,msg.Font,new Size(480,0),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height;
                f.ClientSize=new Size(530, Math.Min(500,Math.Max(210, height+142)));
                f.AcceptButton=yesNo?cancel:ok;
                f.Shown+=delegate { if(yesNo) cancel.Focus(); else ok.Focus(); };
                var result=owner==null?f.ShowDialog():f.ShowDialog(owner);
                return yesNo && result!=DialogResult.Yes ? DialogResult.No : result;
            }
        }
    }
}
