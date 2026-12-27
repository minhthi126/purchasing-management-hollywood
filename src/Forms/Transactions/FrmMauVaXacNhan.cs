using QuanLyMuaHangHollyWoodFurniture.Forms;
namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public class FrmMauVaXacNhan : DualWorkflowForm
    {
        public FrmMauVaXacNhan() : base("Mẫu & xác nhận", "Theo dõi yêu cầu mẫu, các lần gửi mẫu và kết quả xác nhận của QC.")
        {
            AddView("Yêu cầu mẫu", delegate { return new FrmYeuCauMau(); });
            AddView("QC xác nhận mẫu", delegate { return new FrmXacNhanMau(); });
        }
    }
}
