using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace QuanLyMuaHangHollyWoodFurniture.UI
{
    // Office Open XML packages; no Office installation or external NuGet dependency.
    public static class ReportExport
    {
        private static readonly XNamespace S="http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private static readonly XNamespace W="http://schemas.openxmlformats.org/wordprocessingml/2006/main";
        private static readonly XNamespace R="http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        private static readonly XNamespace P="http://schemas.openxmlformats.org/package/2006/relationships";
        private static readonly XNamespace C="http://schemas.openxmlformats.org/package/2006/content-types";
        private static readonly CultureInfo Inv=CultureInfo.InvariantCulture;
        private static XElement Rel(string id,string type,string target){return new XElement(P+"Relationship",new XAttribute("Id",id),new XAttribute("Type",R.NamespaceName+"/"+type),new XAttribute("Target",target));}
        private static XElement Override(string path,string type){return new XElement(C+"Override",new XAttribute("PartName","/"+path),new XAttribute("ContentType",type));}
        private static void Write(ZipArchive z,string name,XElement element)
        {var e=z.CreateEntry(name,CompressionLevel.Optimal);using(var stream=e.Open())using(var writer=new StreamWriter(stream,new UTF8Encoding(false)))new XDocument(new XDeclaration("1.0","utf-8","yes"),element).Save(writer);}
        private static XElement Types(params XElement[] parts){return new XElement(C+"Types",new XElement(C+"Default",new XAttribute("Extension","rels"),new XAttribute("ContentType","application/vnd.openxmlformats-package.relationships+xml")),new XElement(C+"Default",new XAttribute("Extension","xml"),new XAttribute("ContentType","application/xml")),parts);}
        private static string Clean(string s){return new string((s??"").Where(ch=>ch=='\t'||ch=='\r'||ch=='\n'||(ch>=32&&ch!=0xfffe&&ch!=0xffff)).ToArray());}
        public static void Save(string path,string ext,string title,string summary,string user,DateTime date,List<string> headers,List<string[]> rows,List<object[]> raw)
        {
            if(ext!="xlsx"&&ext!="docx")throw new ArgumentException("Định dạng không được hỗ trợ.");
            string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            try { using(var z=new ZipArchive(File.Create(temp),ZipArchiveMode.Create)) { if(ext=="xlsx")Excel(z,title,summary,user,date,headers,rows,raw);else Word(z,title,summary,user,date,headers,rows); } if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path); }
            finally {if(File.Exists(temp))File.Delete(temp);}
        }
        private static string Col(int i){string x="";for(i++;i>0;i=(i-1)/26)x=(char)('A'+(i-1)%26)+x;return x;}
        private static XElement XCell(int row,int col,string value,int style,object raw=null,string header=null)
        {
            var cell=new XElement(S+"c",new XAttribute("r",Col(col)+row),new XAttribute("s",style));
            if(raw is DateTime){cell.SetAttributeValue("s", value.Contains(":")?9:4);cell.Add(new XElement(S+"v",((DateTime)raw).ToOADate().ToString("R",Inv)));}
            else if(raw is decimal||raw is int||raw is long||raw is double||raw is float||raw is short||raw is byte){cell.SetAttributeValue("s", IsMoney(header)?6:Convert.ToDecimal(raw)==decimal.Truncate(Convert.ToDecimal(raw))?8:7);cell.Add(new XElement(S+"v",Convert.ToString(raw,Inv)));}
            else {if(style==2 && AlignmentFor(header)=="center")cell.SetAttributeValue("s",12);cell.SetAttributeValue("t","inlineStr");cell.Add(new XElement(S+"is",new XElement(S+"t",new XAttribute(XNamespace.Xml+"space","preserve"),Clean(value))));}return cell;
        }
        public static string AlignmentFor(string header, bool numeric=false)
        {
            string h=(header??"").Trim().ToLowerInvariant();
            if(IsMoney(header))return "right";
            if(numeric || h.StartsWith("mã ") || h.StartsWith("số lượng") || h.StartsWith("sl ") || h.StartsWith("ngày ") || h.StartsWith("hạn ") || h=="thời gian" || h=="đơn vị tính" || h=="đvt" || h=="trạng thái" || h=="tình trạng" || h=="kết quả" || h=="đơn đặt mua" || h=="từ ngày" || h=="đến ngày")return "center";
            return "left";
        }
        private static bool IsMoney(string header){return (header??"").IndexOf("VNĐ",StringComparison.OrdinalIgnoreCase)>=0 || (header??"").IndexOf("VND",StringComparison.OrdinalIgnoreCase)>=0;}
        private static XElement Xf(int font,int fill,int border,int format,bool wrap,string align="left"){return new XElement(S+"xf",new XAttribute("numFmtId",format),new XAttribute("fontId",font),new XAttribute("fillId",fill),new XAttribute("borderId",border),new XAttribute("xfId",0),new XAttribute("applyAlignment",1),new XAttribute("applyNumberFormat",1),new XElement(S+"alignment",new XAttribute("vertical","center"),new XAttribute("horizontal",align),new XAttribute("wrapText",wrap?1:0)));}
        private static void Excel(ZipArchive z,string title,string summary,string user,DateTime date,List<string> headers,List<string[]> rows,List<object[]> raw)
        {
            Write(z,"[Content_Types].xml",Types(Override("xl/workbook.xml","application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"),Override("xl/worksheets/sheet1.xml","application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"),Override("xl/styles.xml","application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml")));
            Write(z,"_rels/.rels",new XElement(P+"Relationships",Rel("rId1","officeDocument","xl/workbook.xml")));
            Write(z,"xl/workbook.xml",new XElement(S+"workbook",new XElement(S+"sheets",new XElement(S+"sheet",new XAttribute("name","Báo cáo"),new XAttribute("sheetId",1),new XAttribute(R+"id","rId1"))),new XElement(S+"definedNames",new XElement(S+"definedName",new XAttribute("name","_xlnm.Print_Titles"),new XAttribute("localSheetId",0),"'Báo cáo'!$7:$7"))));
            Write(z,"xl/_rels/workbook.xml.rels",new XElement(P+"Relationships",Rel("rId1","worksheet","worksheets/sheet1.xml"),Rel("rId2","styles","styles.xml")));
            var border=new XElement(S+"border",new[]{"left","right","top","bottom"}.Select(n=>new XElement(S+n,new XAttribute("style","thin"),new XElement(S+"color",new XAttribute("rgb","FFD7E0D9")))),new XElement(S+"diagonal"));
            Write(z,"xl/styles.xml",new XElement(S+"styleSheet",new XElement(S+"numFmts",new XAttribute("count",3),new XElement(S+"numFmt",new XAttribute("numFmtId",166),new XAttribute("formatCode","dd/mm/yyyy hh:mm")),new XElement(S+"numFmt",new XAttribute("numFmtId",164),new XAttribute("formatCode","#,##0.##")),new XElement(S+"numFmt",new XAttribute("numFmtId",165),new XAttribute("formatCode","dd/mm/yyyy"))),new XElement(S+"fonts",new XAttribute("count",2),new XElement(S+"font",new XElement(S+"sz",new XAttribute("val",11)),new XElement(S+"name",new XAttribute("val","Calibri"))),new XElement(S+"font",new XElement(S+"b"),new XElement(S+"sz",new XAttribute("val",11)),new XElement(S+"color",new XAttribute("rgb","FF174C3C")),new XElement(S+"name",new XAttribute("val","Calibri")))),new XElement(S+"fills",new XAttribute("count",3),new XElement(S+"fill",new XElement(S+"patternFill",new XAttribute("patternType","none"))),new XElement(S+"fill",new XElement(S+"patternFill",new XAttribute("patternType","gray125"))),new XElement(S+"fill",new XElement(S+"patternFill",new XAttribute("patternType","solid"),new XElement(S+"fgColor",new XAttribute("rgb","FFE5EFE9")),new XElement(S+"bgColor",new XAttribute("indexed",64))))),new XElement(S+"borders",new XAttribute("count",2),new XElement(S+"border"),border),new XElement(S+"cellStyleXfs",new XAttribute("count",1),new XElement(S+"xf",new XAttribute("numFmtId",0),new XAttribute("fontId",0),new XAttribute("fillId",0),new XAttribute("borderId",0))),new XElement(S+"cellXfs",new XAttribute("count",13),Xf(0,0,0,0,true),Xf(1,2,1,0,true,"center"),Xf(0,0,1,0,true),Xf(0,0,1,164,false,"right"),Xf(0,0,1,165,false,"center"),Xf(1,0,0,0,true,"center"),Xf(0,0,1,3,false,"right"),Xf(0,0,1,164,false,"center"),Xf(0,0,1,3,false,"center"),Xf(0,0,1,166,false,"center"),Xf(1,2,1,0,true,"left"),Xf(1,2,1,0,true,"right"),Xf(0,0,1,0,true,"center")),new XElement(S+"cellStyles",new XAttribute("count",1),new XElement(S+"cellStyle",new XAttribute("name","Normal"),new XAttribute("xfId",0),new XAttribute("builtinId",0)))));
            var d=new XElement(S+"sheetData");string[] meta={"CÔNG TY TNHH HOLLY WOOD FURNITURE","HỆ THỐNG QUẢN LÝ MUA HÀNG",title.ToUpperInvariant(),"Ngày lập: "+date.ToString("dd/MM/yyyy HH:mm"),"Người lập: "+user,summary};for(int i=0;i<meta.Length;i++)d.Add(new XElement(S+"row",new XAttribute("r",i+1),new XAttribute("ht",i==5?Math.Max(36,Math.Min(120,18*(1+summary.Length/Math.Max(30,headers.Count*16)))):24),new XAttribute("customHeight",1),XCell(i+1,0,meta[i],i<3?5:0)));
            d.Add(new XElement(S+"row",new XAttribute("r",7),new XAttribute("ht",36),new XAttribute("customHeight",1),headers.Select((v,i)=>XCell(7,i,v,AlignmentFor(v,raw.Count>0 && raw[0][i] is IConvertible && !(raw[0][i] is string) && !(raw[0][i] is DateTime) && !(raw[0][i] is DBNull))=="right"?11:AlignmentFor(v,raw.Count>0 && (raw[0][i] is decimal || raw[0][i] is int || raw[0][i] is long || raw[0][i] is DateTime))=="center"?1:10))));
            for(int r=0;r<rows.Count;r++)d.Add(new XElement(S+"row",new XAttribute("r",r+8),new XAttribute("ht",Math.Min(180,Math.Max(22,rows[r].Max(v=>18*(1+(v??"").Length/35))))),new XAttribute("customHeight",1),rows[r].Select((v,i)=>XCell(r+8,i,v,2,r<raw.Count?raw[r][i]:null,headers[i]))));
            string last=Col(headers.Count-1);var cols=new XElement(S+"cols",headers.Select((h,i)=>new XElement(S+"col",new XAttribute("min",i+1),new XAttribute("max",i+1),new XAttribute("width",Math.Min(48,Math.Max(16,Math.Max(h.Length+3,rows.Select(r=>r[i].Length).DefaultIfEmpty(0).Max()+2)))),new XAttribute("customWidth",1))));
            var ws=new XElement(S+"worksheet",new XElement(S+"sheetPr",new XElement(S+"pageSetUpPr",new XAttribute("fitToPage",1))),new XElement(S+"sheetViews",new XElement(S+"sheetView",new XAttribute("workbookViewId",0),new XElement(S+"pane",new XAttribute("ySplit",7),new XAttribute("topLeftCell","A8"),new XAttribute("activePane","bottomLeft"),new XAttribute("state","frozen")))),cols,d,new XElement(S+"autoFilter",new XAttribute("ref","A7:"+last+(rows.Count+7))));
            if(headers.Count>1)ws.Add(new XElement(S+"mergeCells",new XAttribute("count",6),Enumerable.Range(1,6).Select(i=>new XElement(S+"mergeCell",new XAttribute("ref","A"+i+":"+last+i)))));
            ws.Add(new XElement(S+"printOptions",new XAttribute("horizontalCentered",1)));
            ws.Add(new XElement(S+"pageMargins",new XAttribute("left",0.3),new XAttribute("right",0.3),new XAttribute("top",0.4),new XAttribute("bottom",0.4),new XAttribute("header",0.2),new XAttribute("footer",0.2)));
            ws.Add(new XElement(S+"pageSetup",new XAttribute("paperSize",9),new XAttribute("orientation",headers.Count>6?"landscape":"portrait"),new XAttribute("fitToWidth",1),new XAttribute("fitToHeight",0)));
            Write(z,"xl/worksheets/sheet1.xml",ws);
        }
        private static XElement Para(string text,bool bold=false,int size=20,bool center=false,string alignment=null){return new XElement(W+"p",new XElement(W+"pPr",new XElement(W+"spacing",new XAttribute(W+"after",60)),new XElement(W+"jc",new XAttribute(W+"val",alignment??(center?"center":"left")))),new XElement(W+"r",new XElement(W+"rPr",new XElement(W+"rFonts",new XAttribute(W+"ascii","Times New Roman"),new XAttribute(W+"hAnsi","Times New Roman")),bold?new XElement(W+"b"):null,new XElement(W+"sz",new XAttribute(W+"val",size))),new XElement(W+"t",new XAttribute(XNamespace.Xml+"space","preserve"),Clean(text))));}
        private static XElement WordRow(IEnumerable<string> values,int[] widths,bool head,List<string> headers){return new XElement(W+"tr",new XElement(W+"trPr",new XElement(W+"cantSplit"),head?new XElement(W+"tblHeader"):null),values.Select((v,i)=>new XElement(W+"tc",new XElement(W+"tcPr",new XElement(W+"tcW",new XAttribute(W+"w",widths[i]),new XAttribute(W+"type","dxa")),head?new XElement(W+"shd",new XAttribute(W+"fill","E5EFE9")):null),Para(v,head,18,false,AlignmentFor(headers[i])))));}
        private static void Word(ZipArchive z,string title,string summary,string user,DateTime date,List<string> headers,List<string[]> rows)
        {
            Write(z,"[Content_Types].xml",Types(Override("word/document.xml","application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml")));Write(z,"_rels/.rels",new XElement(P+"Relationships",Rel("rId1","officeDocument","word/document.xml")));
            bool landscape=headers.Count>6;int pageWidth=landscape?16838:11906,pageHeight=landscape?11906:16838;int area=pageWidth-1440;
            var weights=headers.Select(h=>h.Contains("Nhà cung cấp")||h.Contains("Vật tư")||h.Contains("Nguyên vật liệu")||h.Contains("Ghi chú")?1.8:1.0).ToArray();int[] widths=weights.Select(x=>(int)(area*x/weights.Sum())).ToArray();
            var borders=new XElement(W+"tblBorders",new[]{"top","left","bottom","right","insideH","insideV"}.Select(n=>new XElement(W+n,new XAttribute(W+"val","single"),new XAttribute(W+"sz",4),new XAttribute(W+"color","B0BCB3"))));
            var table=new XElement(W+"tbl",new XElement(W+"tblPr",new XElement(W+"tblW",new XAttribute(W+"w",area),new XAttribute(W+"type","dxa")),borders,new XElement(W+"tblLayout",new XAttribute(W+"type","fixed"))),new XElement(W+"tblGrid",widths.Select(x=>new XElement(W+"gridCol",new XAttribute(W+"w",x)))),WordRow(headers,widths,true,headers),rows.Select(r=>WordRow(r,widths,false,headers)));
            Write(z,"word/document.xml",new XElement(W+"document",new XElement(W+"body",Para("CÔNG TY TNHH HOLLY WOOD FURNITURE",true,26,true),Para("HỆ THỐNG QUẢN LÝ MUA HÀNG",true,22,true),Para(title.ToUpperInvariant(),true,30,true),Para(summary,false,20,true),Para("Ngày lập: "+date.ToString("dd/MM/yyyy HH:mm")),Para("Người lập: "+user),table,Para("Người lập báo cáo (ký, ghi rõ họ tên)",true,20),new XElement(W+"sectPr",new XElement(W+"pgSz",new XAttribute(W+"w",pageWidth),new XAttribute(W+"h",pageHeight),landscape?new XAttribute(W+"orient","landscape"):null),new XElement(W+"pgMar",new XAttribute(W+"top",720),new XAttribute(W+"bottom",720),new XAttribute(W+"left",720),new XAttribute(W+"right",720))))));
        }
    }
}
