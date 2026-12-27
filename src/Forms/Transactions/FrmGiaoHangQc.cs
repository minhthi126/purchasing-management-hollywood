using QuanLyMuaHangHollyWoodFurniture.Forms;
namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public class FrmGiaoHangQc : DualWorkflowForm
    {
        public FrmGiaoHangQc() : base("Giao hàng và kiểm tra chất lượng", "Theo dõi từng đợt giao và kết quả kiểm tra chất lượng trước khi nhập kho.")
        {
            AddView("Đợt giao hàng", delegate { return new FrmDotGiaoHang(); });
            AddView("Kiểm tra chất lượng", delegate { return new FrmKiemTraChatLuong(); });
        }
    }
}
