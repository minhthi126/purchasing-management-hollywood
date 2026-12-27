namespace QuanLyMuaHangHollyWoodFurniture.Forms
{
 partial class FrmBaoCaoPreview
 {
  private System.ComponentModel.IContainer components=null; private System.Windows.Forms.PrintPreviewControl preview;
  protected override void Dispose(bool disposing){if(disposing&&components!=null)components.Dispose();base.Dispose(disposing);}
  private void InitializeComponent(){this.preview=new System.Windows.Forms.PrintPreviewControl();this.SuspendLayout();this.ClientSize=new System.Drawing.Size(1000,720);this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent;this.preview.Dock=System.Windows.Forms.DockStyle.Fill;this.preview.AutoZoom=false;this.preview.Zoom=0.8D;this.Controls.Add(this.preview);this.Name="FrmBaoCaoPreview";this.Text="Xem trước báo cáo";this.ResumeLayout(false);}
 }
}
