# Hệ thống quản lý mua hàng – Holly Wood Furniture


## 1. Tổng quan dự án

Hệ thống quản lý mua hàng tại Công ty TNHH Holly Wood Furniture là đề tài khóa luận tốt nghiệp ngành Hệ thống thông tin quản lý, tập trung phân tích, thiết kế và xây dựng hệ thống hỗ trợ hoạt động mua nguyên vật liệu trong doanh nghiệp sản xuất nội thất.

Dự án bao quát quy trình nghiệp vụ từ tiếp nhận đơn hàng khách hàng, xác định nhu cầu nguyên vật liệu, lựa chọn nhà cung cấp, lập và phê duyệt đơn đặt mua đến giao nhận, kiểm tra chất lượng, đối chiếu công nợ và thanh toán.

Hệ thống hướng đến tập trung hóa dữ liệu, chuẩn hóa quy trình xử lý, tăng cường khả năng kiểm soát nghiệp vụ và hỗ trợ sự phối hợp giữa các bộ phận trong doanh nghiệp.

## Tài liệu dự án

- [Báo cáo phân tích, thiết kế và xây dựng hệ thống (PDF)](docs/purchasing-management-case-study.pdf)
- [Tài liệu phân tích nghiệp vụ (Business Analysis)](docs/business-analysis.md)
- [Sơ đồ phân tích và thiết kế hệ thống](docs/diagrams/)
- [Giao diện và chức năng hệ thống](docs/screenshots/README.md)

## 2. Phạm vi thực hiện

| Nội dung | Công việc thực hiện |
|---|---|
| Khảo sát hiện trạng | Tìm hiểu quy trình mua hàng, nhu cầu quản lý, chứng từ nghiệp vụ và sự phối hợp giữa các bộ phận |
| Phân tích nghiệp vụ | Xác định tác nhân, trách nhiệm, luồng xử lý, điều kiện nghiệp vụ và các trường hợp ngoại lệ |
| Phân tích yêu cầu | Xác định yêu cầu chức năng, yêu cầu phi chức năng và các quy tắc nghiệp vụ làm cơ sở thiết kế hệ thống |
| Mô hình hóa hệ thống | Xây dựng các mô hình Use Case, BFD, DFD và ERD |
| Thiết kế cơ sở dữ liệu | Xác định thực thể, thuộc tính, mối quan hệ và các ràng buộc toàn vẹn dữ liệu |
| Phát triển hệ thống | Chuyển đổi yêu cầu nghiệp vụ thành các chức năng phần mềm bằng C# WinForms và SQL Server |
| Kiểm soát nghiệp vụ | Xây dựng luồng phê duyệt, kiểm soát chứng từ, phân quyền theo vai trò và ghi nhận nhật ký hệ thống |

## 3. Phân tích quy trình nghiệp vụ

### Quy trình mua hàng tổng thể (Procure-to-Pay)

```mermaid
---
config:
  flowchart:
    curve: stepBefore
---
flowchart TD
    A["Đơn hàng khách hàng và định mức BOM"]
    B["Xác định nhu cầu mua nguyên vật liệu"]
    C["Lựa chọn nhà cung cấp, xác nhận mẫu, báo giá và hợp đồng"]
    D["Lập đơn đặt mua - Purchase Order"]
    E{"Phê duyệt cấp 1 - Trưởng phòng thu mua"}
    F{"Phê duyệt cấp 2 - Giám đốc"}
    G["Gửi đơn đặt mua và theo dõi giao hàng"]
    H{"Kiểm tra chất lượng - QC"}
    I["Nhập kho hàng mua - Goods Receipt"]
    J["Trả hàng và giao bù"]
    K["Đối chiếu và chốt công nợ"]
    L["Ghi nhận hóa đơn và thanh toán"]

    A --> B
    B --> C
    C --> D
    D -->|Trình phê duyệt| E
    E -->|Đồng ý| F
    E -->|Từ chối| D
    F -->|Đồng ý| G
    F -->|Từ chối| D
    G --> H
    H -->|Hàng đạt| I
    H -->|Hàng không đạt| J
    J -->|Kiểm tra lại hàng bù| H
    I --> K
    K --> L
```
### Vai trò và trách nhiệm

| Vai trò | Trách nhiệm nghiệp vụ |
|---|---|
| Nhân viên kế hoạch | Quản lý đơn hàng khách hàng, sản phẩm và định mức nguyên vật liệu |
| Nhân viên thu mua | Xác định nhu cầu mua, quản lý nhà cung cấp, lập đơn đặt mua và theo dõi tiến độ |
| Trưởng phòng thu mua | Kiểm tra và phê duyệt đơn đặt mua cấp 1 |
| Giám đốc | Phê duyệt đơn đặt mua cấp 2 |
| Nhân viên kiểm soát chất lượng | Xác nhận mẫu và kiểm tra chất lượng hàng giao |
| Nhân viên kho | Tiếp nhận, nhập kho hàng đạt yêu cầu và xử lý hàng trả |
| Kế toán công nợ | Rà soát, chốt công nợ, quản lý hóa đơn và thanh toán |
| Quản trị hệ thống | Quản lý tài khoản, quyền truy cập và nhật ký hệ thống |

### Quy tắc nghiệp vụ tiêu biểu

- **Xác định nhu cầu mua hàng:** Tính toán nhu cầu nguyên vật liệu dựa trên số lượng sản phẩm trong đơn hàng khách hàng, định mức nguyên vật liệu (BOM) đang áp dụng và lượng nguyên vật liệu dư có thể sử dụng.
- **Kiểm soát đặt mua:** Kiểm tra các điều kiện liên quan đến xác nhận mẫu, báo giá và hợp đồng trước khi thực hiện đặt mua.
- **Phê duyệt đơn đặt mua:** Kiểm soát trình tự phê duyệt qua hai cấp, lưu lịch sử xử lý và hỗ trợ điều chỉnh, trình duyệt lại đối với đơn bị từ chối.
- **Kiểm soát giao nhận:** Theo dõi số lượng đặt mua, số lượng đã giao, số lượng đạt chất lượng, số lượng đã nhập kho và số lượng còn thiếu.
- **Xử lý hàng không đạt:** Chỉ nhập kho số lượng đạt yêu cầu; theo dõi trả hàng, giao bù và kiểm tra chất lượng hàng giao bù.
- **Đối chiếu công nợ:** Kiểm tra số lượng, đơn giá và giá trị hàng mua; xử lý chênh lệch trước khi chốt công nợ, ghi nhận hóa đơn và thanh toán.
- **Kiểm soát quyền truy cập:** Giới hạn chức năng theo vai trò người dùng và ghi nhận lịch sử thao tác trên hệ thống.

## 4. Chức năng chính

| Phân hệ | Chức năng |
|---|---|
| Quản lý danh mục (Master Data) | Quản lý khách hàng, nhà cung cấp, sản phẩm và nguyên vật liệu |
| Quản lý nhu cầu mua hàng | Quản lý đơn hàng khách hàng, phiên bản BOM, tính toán nhu cầu và xác định số lượng nguyên vật liệu cần mua |
| Quản lý đặt mua (Purchasing) | Yêu cầu mẫu, xác nhận mẫu, báo giá, hợp đồng, lập đơn đặt mua và phê duyệt hai cấp |
| Quản lý giao nhận | Theo dõi tiến độ, ghi nhận đợt giao hàng, kiểm tra chất lượng, nhập kho, trả hàng và giao bù |
| Quản lý công nợ và thanh toán | Đối chiếu công nợ, xử lý chênh lệch, ghi nhận hóa đơn và theo dõi thanh toán |
| Báo cáo thống kê (Reporting) | Báo cáo tiến độ đáp ứng đơn hàng, xác nhận mẫu, giao nhận và chất lượng, giá trị mua, đối chiếu và công nợ |
| Quản trị hệ thống | Quản lý nhân viên, tài khoản, phân quyền theo vai trò và nhật ký hệ thống |

## 5. Phân tích và thiết kế hệ thống

### 5.1. Phân tích yêu cầu

Xác định và phân tích các yêu cầu của hệ thống trên cơ sở quy trình nghiệp vụ và nhu cầu quản lý của các bộ phận tham gia.

- **Yêu cầu chức năng (Functional Requirements):** Xác định các chức năng cần thiết để hỗ trợ quá trình xử lý nghiệp vụ mua hàng, giao nhận, công nợ, báo cáo và quản trị hệ thống.
- **Yêu cầu phi chức năng (Non-functional Requirements):** Xác định các yêu cầu về tính bảo mật, hiệu năng, tính ổn định, khả năng sử dụng và tính toàn vẹn dữ liệu.
- **Quy tắc nghiệp vụ (Business Rules):** Xác định các điều kiện xử lý, ràng buộc và nguyên tắc kiểm soát trong từng nghiệp vụ.

[Xem tài liệu phân tích nghiệp vụ](docs/business-analysis.md)

### 5.2. Mô hình hóa hệ thống

| Mô hình | Mục đích | Tài liệu |
|---|---|---|
| Use Case | Xác định tác nhân, chức năng và phạm vi tương tác với hệ thống | [Xem sơ đồ](docs/diagrams/use-case-overview.png) |
| BFD | Phân rã và tổ chức các nhóm chức năng nghiệp vụ | [Xem sơ đồ](docs/diagrams/bfd.png) |
| DFD mức ngữ cảnh | Xác định phạm vi hệ thống và luồng dữ liệu với các tác nhân bên ngoài | [Xem sơ đồ](docs/diagrams/dfd-context.png) |
| DFD mức 1 | Mô hình hóa các tiến trình xử lý, kho dữ liệu và luồng dữ liệu chính | [Xem sơ đồ](docs/diagrams/dfd-level-1.png) |
| DFD mức 2 | Chi tiết hóa các tiến trình nhu cầu mua, đặt mua, giao nhận và công nợ | [Xem sơ đồ](docs/diagrams/) |
| ERD | Mô hình hóa thực thể, thuộc tính và mối quan hệ dữ liệu | [Xem sơ đồ](docs/diagrams/erd.png) |

![Sơ đồ phân rã chức năng](docs/diagrams/bfd.png)

[Xem toàn bộ mô hình phân tích và thiết kế hệ thống](docs/diagrams/)

### 5.3. Thiết kế cơ sở dữ liệu

Cơ sở dữ liệu được thiết kế trên Microsoft SQL Server nhằm đảm bảo tính toàn vẹn, nhất quán và liên kết dữ liệu xuyên suốt quy trình mua hàng.

- Thiết kế cấu trúc bảng, khóa chính, khóa ngoại và mối quan hệ giữa các thực thể.
- Xây dựng các ràng buộc toàn vẹn dữ liệu và quy tắc kiểm soát nghiệp vụ.
- Sử dụng View và Trigger để hỗ trợ truy vấn, xử lý và kiểm soát dữ liệu.
- Tổ chức dữ liệu phục vụ tra cứu, theo dõi chứng từ, báo cáo và tổng hợp thông tin quản lý.

[Xem mã nguồn cơ sở dữ liệu SQL Server](src/Database/QuanLyMuaHangHollyWood.sql)

## 6. Giao diện hệ thống

### Tổng quan hoạt động mua hàng

![Dashboard](docs/screenshots/dashboard.png)

### Các chức năng nghiệp vụ tiêu biểu

| Quản lý sản phẩm và BOM | Quản lý nhu cầu mua hàng |
|---|---|
| ![BOM](docs/screenshots/products-and-bom.png) | ![Nhu cầu mua hàng](docs/screenshots/purchase-demand.png) |
| **Quản lý đơn đặt mua** | **Phê duyệt đơn đặt mua** |
| ![Đơn đặt mua](docs/screenshots/purchase-orders.png) | ![Phê duyệt](docs/screenshots/approval-workflow.png) |
| **Giao hàng và kiểm tra chất lượng** | **Đối chiếu công nợ** |
| ![Kiểm tra chất lượng](docs/screenshots/delivery-and-qc.png) | ![Đối chiếu công nợ](docs/screenshots/payables-reconciliation.png) |

[Xem toàn bộ hình ảnh giao diện và báo cáo nghiệp vụ](docs/screenshots/README.md)

## 7. Công nghệ và công cụ sử dụng

| Thành phần | Công nghệ và công cụ |
|---|---|
| Phân tích và mô hình hóa hệ thống | Use Case, BFD, DFD, ERD |
| Công cụ mô hình hóa | Enterprise Architect, PowerDesigner, Draw.io |
| Ngôn ngữ lập trình | C# |
| Giao diện ứng dụng | Windows Forms |
| Nền tảng | .NET Framework 4.8 |
| Cơ sở dữ liệu | Microsoft SQL Server |
| Kết nối cơ sở dữ liệu | ADO.NET |
| Công cụ phát triển | Visual Studio |
| Công cụ quản trị cơ sở dữ liệu | SQL Server Management Studio (SSMS) |
| Quản lý mã nguồn | Git, GitHub |

## 8. Hướng dẫn cài đặt

1. Cài đặt Visual Studio, .NET Framework 4.8 Developer Pack, SQL Server và SSMS trên Windows.
2. Chạy file `src/Database/QuanLyMuaHangHollyWood.sql` trên môi trường SQL Server demo với cơ sở dữ liệu mới, trống.
3. Chạy file `src/Database/02_CreateDemoAccounts.sql` để khởi tạo tài khoản demo theo các vai trò người dùng.
4. Mở file `src/QuanLyMuaHangHollyWoodFurniture.sln` bằng Visual Studio.
5. Điều chỉnh chuỗi kết nối cơ sở dữ liệu trong `App.config` phù hợp với SQL Server trên máy.
6. Build và chạy ứng dụng. Sử dụng thông tin đăng nhập được tạo ở bước 3 và thực hiện đổi mật khẩu lần đầu.

Bản đóng gói GitHub đã được kiểm tra cấu trúc tệp và cần được kiểm thử lại trên môi trường Windows và SQL Server.

## 9. Kết quả đạt được

- Vận dụng kiến thức về quản lý mua hàng, quản lý nguyên vật liệu, kho vận và công nợ trong doanh nghiệp sản xuất.
- Nắm bắt mối liên hệ giữa các phòng ban, chứng từ nghiệp vụ và luồng dữ liệu xuyên suốt quy trình Procure-to-Pay (P2P).
- Vận dụng phương pháp khảo sát hiện trạng, phân tích yêu cầu, mô hình hóa nghiệp vụ và thiết kế hệ thống thông tin.
- Chuyển đổi yêu cầu nghiệp vụ thành các chức năng phần mềm, quy trình xử lý và cơ chế kiểm soát dữ liệu.
- Vận dụng kiến thức về cơ sở dữ liệu quan hệ và lập trình ứng dụng để giải quyết bài toán quản lý doanh nghiệp.
- Xây dựng nền tảng kiến thức về hệ thống quản trị doanh nghiệp (ERP), làm cơ sở tiếp cận các giải pháp và quy trình triển khai phần mềm doanh nghiệp.

---

**Lưu ý:** Dự án được thực hiện phục vụ mục đích học tập và nghiên cứu. Dữ liệu nghiệp vụ do sinh viên tự xây dựng để minh họa, không phải dữ liệu vận hành thực tế của doanh nghiệp. Hệ thống được phát triển độc lập bằng C# WinForms và SQL Server.
