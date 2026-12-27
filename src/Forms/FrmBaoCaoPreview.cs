using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms
{
    public partial class FrmBaoCaoPreview : Form
    {
        private readonly PrintDocument doc = new PrintDocument();
        private readonly List<string> headers = new List<string>();
        private readonly List<bool> numeric = new List<bool>();
        private readonly List<object[]> rawRows = new List<object[]>();
        private readonly List<string[]> rows = new List<string[]>();
        private readonly string title, summary, preparedBy;
        private readonly DateTime created = DateTime.Now;
        private int rowIndex, page, pageCount;
        private Label pageLabel;

        public FrmBaoCaoPreview() : this("Báo cáo", null) { }
        public FrmBaoCaoPreview(string t, DataTable d) : this(t, d, "") { }
        private FrmBaoCaoPreview(string t, DataTable d, string info)
        {
            title = t ?? "Báo cáo"; summary = info ?? ""; preparedBy = Session.HoTen ?? "";
            InitializeComponent();
            if (d != null)
            {
                var cols = d.Columns.Cast<DataColumn>().Where(c => !c.ColumnName.Equals("MatKhau", StringComparison.OrdinalIgnoreCase)).ToArray();
                foreach (var c in cols) { headers.Add(GridPresentation.Header(c.ColumnName)); numeric.Add(IsNumeric(c.DataType)); }
                foreach (DataRow r in d.Rows) { rawRows.Add(cols.Select(c=>r[c]).ToArray()); rows.Add(cols.Select(c => GridPresentation.FormatValue(c.ColumnName, r[c])).ToArray()); }
            }
            InitializePrinting();
        }
        private static bool IsNumeric(Type t) { return t == typeof(decimal) || t == typeof(int) || t == typeof(long) || t == typeof(double) || t == typeof(float) || t == typeof(short); }
        public static void ShowGrid(IWin32Window owner, string title, DataGridView grid, string summary = "")
        {
            if (grid == null || !grid.Rows.Cast<DataGridViewRow>().Any(r => !r.IsNewRow && r.Visible)) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(owner,"Không có dữ liệu để in."); return; }
            try
            {
            using (var f = new FrmBaoCaoPreview(title, null, summary))
            {
                var cols = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible && !c.Name.Equals("MatKhau",StringComparison.OrdinalIgnoreCase) && !c.DataPropertyName.Equals("MatKhau",StringComparison.OrdinalIgnoreCase)).OrderBy(c => c.DisplayIndex).ToArray();
                if(cols.Length==0){QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(owner,"Không có cột để in.");return;}
                foreach (var c in cols) { f.headers.Add(c.HeaderText); f.numeric.Add(IsNumeric(c.ValueType)); }
                foreach (DataGridViewRow row in grid.Rows)
                    if (!row.IsNewRow && row.Visible) { f.rawRows.Add(cols.Select(c=>row.Cells[c.Index].Value).ToArray()); f.rows.Add(cols.Select(c => Convert.ToString(row.Cells[c.Index].FormattedValue, System.Globalization.CultureInfo.GetCultureInfo("vi-VN"))).ToArray()); }
                f.doc.DefaultPageSettings.Landscape = cols.Length > 6;
                f.ShowDialog(owner);
            }
            }
            catch (Exception ex) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(owner,QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),"Không thể in",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
        }
        private void InitializePrinting()
        {
            Text = "In - " + title; WindowState = FormWindowState.Maximized; MinimumSize = new Size(720,480);
            doc.DocumentName = title; doc.DefaultPageSettings.Margins = new Margins(35,35,35,35);
            doc.DefaultPageSettings.Landscape = headers.Count > 6;
            if(doc.PrinterSettings.IsValid) foreach (PaperSize size in doc.PrinterSettings.PaperSizes) if (size.Kind == PaperKind.A4) { doc.DefaultPageSettings.PaperSize = size; break; }
            doc.BeginPrint += delegate { rowIndex=0; page=0; };
            doc.PrintPage += PrintPage;
            preview.AutoZoom = true;
            var tools = new FlowLayoutPanel { Dock=DockStyle.Top, Height=58, BackColor=Color.White, Padding=new Padding(10,8,8,4), WrapContents=false, AutoScroll=true };
            Controls.Add(tools); tools.BringToFront();
            AddButton(tools,"In báo cáo",delegate { using(var dlg=new PrintDialog { Document=doc, UseEXDialog=true }) if(dlg.ShowDialog(this)==DialogResult.OK) { doc.Print(); RefreshPreview(); } },true);
            AddButton(tools,"Xuất file",ExportSafe,true);
            AddButton(tools,"Thiết lập trang",delegate { using(var dlg=new PageSetupDialog { Document=doc, EnableMetric=true }) if(dlg.ShowDialog(this)==DialogResult.OK) RefreshPreview(); });
            AddButton(tools,"Trang trước",delegate { preview.StartPage=Math.Max(0,preview.StartPage-1); });
            pageLabel=new Label{AutoSize=true,Margin=new Padding(8,10,8,0),Text="Trang 1"}; tools.Controls.Add(pageLabel);
            AddButton(tools,"Trang sau",delegate { if(pageCount==0 || preview.StartPage<pageCount-1) preview.StartPage++; });
            var zoom=new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList,Width=110,Margin=new Padding(8,5,8,0) };
            zoom.Items.AddRange(new object[]{"Vừa trang","75%","100%","125%","150%"}); zoom.SelectedIndex=0;
            zoom.SelectedIndexChanged+=delegate { if(zoom.SelectedIndex==0) preview.AutoZoom=true; else {preview.AutoZoom=false;preview.Zoom=new[]{1D,.75D,1D,1.25D,1.5D}[zoom.SelectedIndex];} }; tools.Controls.Add(zoom);
            AddButton(tools,"Đóng",delegate { Close(); });
            preview.StartPageChanged+=delegate {UpdatePageLabel();};
            Shown+=delegate { if (!doc.PrinterSettings.IsValid) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,"Chưa có máy in khả dụng. Hãy bật Microsoft Print to PDF hoặc cài máy in."); return; } RefreshPreview(); };
            Disposed+=delegate { doc.Dispose(); };
        }
        private void ExportSafe()
        {
            try
            {
                using(var dlg=new SaveFileDialog
                {
                    Title="Xuất báo cáo - " + title,
                    Filter="Excel (*.xlsx)|*.xlsx|Word (*.docx)|*.docx|PDF (*.pdf)|*.pdf",
                    FilterIndex=1,
                    AddExtension=true,
                    OverwritePrompt=true,
                    CheckPathExists=true,
                    RestoreDirectory=true,
                    FileName=string.Concat(title.Select(c=>System.IO.Path.GetInvalidFileNameChars().Contains(c)?'_':c))
                })
                {
                    if(dlg.ShowDialog(this)!=DialogResult.OK)return;
                    string ext=System.IO.Path.GetExtension(dlg.FileName).TrimStart('.').ToLowerInvariant();
                    string expected=new[]{"xlsx","docx","pdf"}[dlg.FilterIndex-1];
                    if(ext!=expected)
                        throw new InvalidOperationException("Phần mở rộng tên file phải khớp định dạng đã chọn (."+expected+").");
                    if(ext=="pdf")
                    {
                        string printer=PrinterSettings.InstalledPrinters.Cast<string>().FirstOrDefault(x=>x.Equals("Microsoft Print to PDF",StringComparison.OrdinalIgnoreCase));
                        if(printer==null)throw new InvalidOperationException("Cần bật Microsoft Print to PDF trong Windows.");
                        var previous=doc.PrinterSettings; var settings=(PageSettings)doc.DefaultPageSettings.Clone();
                        try { doc.PrinterSettings=new PrinterSettings {PrinterName=printer,PrintToFile=true,PrintFileName=dlg.FileName}; doc.DefaultPageSettings.Landscape=settings.Landscape; doc.DefaultPageSettings.Margins=settings.Margins; doc.Print(); }
                        finally { doc.PrinterSettings=previous; doc.DefaultPageSettings=settings; RefreshPreview(); }
                        if(!System.IO.File.Exists(dlg.FileName)) throw new InvalidOperationException("Trình điều khiển PDF chưa tạo file. Hãy dùng In báo cáo và chọn Microsoft Print to PDF.");
                    }
                    else ReportExport.Save(dlg.FileName,ext,title,summary,preparedBy,created,headers,rows,rawRows);
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,"Đã lưu: "+dlg.FileName,"Xuất file",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
            }
            catch(Exception ex){QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),"Không xuất được file",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        }
        private void AddButton(FlowLayoutPanel host,string text,Action action,bool primary=false)
        {
            var b=new Button{Text=text,AutoSize=true,Height=36,MinimumSize=new Size(76,36),Padding=new Padding(8,0,8,0)};
            if(primary) Theme.StylePrimary(b); else Theme.StyleSecondary(b);
            b.Click+=delegate {try{action();}catch(Exception ex){QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),"Không thể in",MessageBoxButtons.OK,MessageBoxIcon.Warning);}};host.Controls.Add(b);
        }
        private void UpdatePageLabel(){if(pageLabel!=null)pageLabel.Text="Trang "+(preview.StartPage+1)+(pageCount>0?" / "+pageCount:"");}
        private void RefreshPreview(){pageCount=0;preview.Document=doc;preview.StartPage=0;preview.InvalidatePreview();UpdatePageLabel();}
        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            page++; var g=e.Graphics; Rectangle b=e.MarginBounds;
            using(var company=new Font("Times New Roman",13,FontStyle.Bold))
            using(var heading=new Font("Times New Roman",16,FontStyle.Bold))
            using(var body=new Font("Times New Roman",9))
            using(var headerFont=new Font("Times New Roman",9,FontStyle.Bold))
            using(var border=new Pen(Color.FromArgb(160,173,166),.65f))
            using(var green=new SolidBrush(Theme.Forest))
            using(var pale=new SolidBrush(Color.FromArgb(229,239,233)))
            using(var zebra=new SolidBrush(Color.FromArgb(247,249,247)))
            using(var centered=new StringFormat { Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center })
            {
                float y=b.Top, width=b.Width;
                g.DrawString("CÔNG TY TNHH HOLLY WOOD FURNITURE",company,green,new RectangleF(b.Left,y,width,25),centered); y+=25;
                g.DrawString("HỆ THỐNG QUẢN LÝ MUA HÀNG",headerFont,Brushes.Black,new RectangleF(b.Left,y,width,18),centered);y+=22;
                float titleHeight=Math.Max(32,g.MeasureString(title.ToUpper(),heading,(int)width).Height+5);
                g.DrawString(title.ToUpper(),heading,Brushes.Black,new RectangleF(b.Left,y,width,titleHeight),centered);y+=titleHeight;
                string meta="Ngày lập: "+created.ToString("dd/MM/yyyy HH:mm")+"    |    Người lập: "+preparedBy;
                float mh=g.MeasureString(meta,body,(int)width).Height+6;g.DrawString(meta,body,Brushes.Black,new RectangleF(b.Left,y,width,mh));y+=mh;
                if(!string.IsNullOrWhiteSpace(summary)){float sh=g.MeasureString(summary,headerFont,(int)width-12).Height+12;g.FillRectangle(pale,b.Left,y,width,sh);g.DrawString(summary,headerFont,green,new RectangleF(b.Left+6,y+5,width-12,sh-6));y+=sh+7;}
                if(headers.Count==0){g.DrawString("Không có dữ liệu.",body,Brushes.Black,b.Left,y);e.HasMorePages=false;return;}
                float[] weights=headers.Select((h,i)=>numeric[i]?0.9f:(h.Contains("Vật tư")||h.Contains("Nguyên vật liệu")||h.Contains("Nhà cung cấp")||h.Contains("Ghi chú")||h.Contains("Nội dung")?1.75f:1.12f)).ToArray();
                float sum=weights.Sum();float[] widths=weights.Select(w=>w*width/sum).ToArray();
                float hh=30; for(int i=0;i<headers.Count;i++)hh=Math.Max(hh,g.MeasureString(headers[i],headerFont,Math.Max(8,(int)widths[i]-8)).Height+10);
                float bottom=b.Bottom-32; float x=b.Left;
                for(int i=0;i<headers.Count;i++){var r=new RectangleF(x,y,widths[i],hh);g.FillRectangle(pale,r);g.DrawRectangle(border,r.X,r.Y,r.Width,r.Height);DrawCell(g,headers[i],headerFont,r,CellAlignment(headers[i],numeric[i]));x+=widths[i];}y+=hh;
                int first=rowIndex;
                while(rowIndex<rows.Count)
                {
                    string[] cells=rows[rowIndex];float rh=22;
                    for(int i=0;i<cells.Length;i++)rh=Math.Max(rh,g.MeasureString(cells[i],body,Math.Max(8,(int)widths[i]-8)).Height+8);
                    if(y+rh>bottom && rowIndex>first) break;
                    // Guard pathological oversized notes: fit at least one row on a page.
                    rh=Math.Min(rh,Math.Max(22,bottom-y)); x=b.Left;
                    for(int i=0;i<cells.Length;i++){var r=new RectangleF(x,y,widths[i],rh);if(rowIndex%2==1)g.FillRectangle(zebra,r);g.DrawRectangle(border,r.X,r.Y,r.Width,r.Height);DrawCell(g,cells[i],body,r,CellAlignment(headers[i],numeric[i]));x+=widths[i];}y+=rh;rowIndex++;
                }
                g.DrawLine(border,b.Left,b.Bottom-24,b.Right,b.Bottom-24);
                g.DrawString("HOLLY WOOD FURNITURE • Báo cáo nội bộ",body,Brushes.DimGray,b.Left,b.Bottom-19);
                using(var right=new StringFormat{Alignment=StringAlignment.Far})g.DrawString("Trang "+page,body,Brushes.DimGray,new RectangleF(b.Left,b.Bottom-19,width,20),right);
                e.HasMorePages=rowIndex<rows.Count;
                if(!e.HasMorePages){pageCount=page;if(IsHandleCreated&&!IsDisposed)BeginInvoke(new Action(UpdatePageLabel));}
            }
        }
        private static StringAlignment CellAlignment(string header,bool number)
        {
            string a=ReportExport.AlignmentFor(header,number);
            return a=="right"?StringAlignment.Far:a=="center"?StringAlignment.Center:StringAlignment.Near;
        }
        private static void DrawCell(Graphics g,string value,Font font,RectangleF r,StringAlignment align)
        { using(var fmt=new StringFormat{Alignment=align,LineAlignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter}) { r.Inflate(-4,-3);g.DrawString(value??"",font,Brushes.Black,r,fmt); } }
    }
}
