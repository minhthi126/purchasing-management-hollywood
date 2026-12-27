using QuanLyMuaHangHollyWoodFurniture.Forms;
namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public class FrmTraHangGiaoBu : DualWorkflowForm
    {
        public FrmTraHangGiaoBu() : base("Trả hàng & giao bù", "Theo dõi hàng không đạt, phiếu trả nhà cung cấp và các lô giao bù phải QC lại.")
        {
            AddView("Trả hàng NCC", delegate { return new FrmTraHang(); });
            AddView("Giao bù", delegate { return new FrmGiaoBu(); });
        }
    }
}
