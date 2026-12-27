# Phân tích nghiệp vụ và thiết kế hệ thống quản lý mua hàng

Tài liệu mô tả phạm vi nghiệp vụ, quy trình xử lý, yêu cầu hệ thống, vai trò của các bộ phận tham gia và các quy tắc nghiệp vụ trong hệ thống quản lý mua hàng tại Công ty TNHH Holly Wood Furniture.

## 1. Bối cảnh và mục tiêu nghiệp vụ

Trong doanh nghiệp sản xuất nội thất, hoạt động mua hàng đóng vai trò quan trọng trong việc đảm bảo nguồn cung nguyên vật liệu, đáp ứng tiến độ sản xuất và kiểm soát chi phí.

Quy trình mua hàng đòi hỏi sự phối hợp giữa nhiều bộ phận, từ lập kế hoạch, xác định nhu cầu nguyên vật liệu, đặt mua, kiểm tra chất lượng, nhập kho đến đối chiếu công nợ và thanh toán nhà cung cấp.

Hệ thống được xây dựng hướng đến các mục tiêu:

- Tập trung hóa thông tin và chứng từ liên quan đến hoạt động mua hàng.
- Hỗ trợ xác định nhu cầu nguyên vật liệu dựa trên đơn hàng khách hàng và định mức sản phẩm.
- Chuẩn hóa quy trình lập, phê duyệt và theo dõi đơn đặt mua.
- Kiểm soát số lượng, chất lượng và tiến độ giao nhận nguyên vật liệu.
- Hỗ trợ đối chiếu công nợ, quản lý hóa đơn và theo dõi thanh toán.
- Đảm bảo tính toàn vẹn dữ liệu và kiểm soát quyền truy cập theo vai trò.

## 2. Phạm vi nghiệp vụ (Business Scope)

| Nhóm nghiệp vụ | Phạm vi xử lý |
|---|---|
| Quản lý danh mục (Master Data) | Khách hàng, nhà cung cấp, sản phẩm và nguyên vật liệu |
| Xác định nhu cầu mua | Đơn hàng khách hàng, định mức nguyên vật liệu (BOM), lượng dư sử dụng và số lượng cần mua |
| Quản lý đặt mua (Purchasing) | Yêu cầu mẫu, xác nhận mẫu, báo giá, hợp đồng, lập và phê duyệt đơn đặt mua |
| Quản lý giao nhận | Theo dõi giao hàng, kiểm tra chất lượng, nhập kho, trả hàng và giao bù |
| Quản lý công nợ | Đối chiếu theo kỳ, xử lý chênh lệch, chốt công nợ, hóa đơn và thanh toán |
| Báo cáo thống kê | Theo dõi tiến độ, chất lượng, giá trị mua hàng và tình hình công nợ |
| Quản trị hệ thống | Quản lý nhân viên, tài khoản, phân quyền và nhật ký hệ thống |

Phạm vi hệ thống tập trung vào nghiệp vụ mua hàng và các nghiệp vụ liên quan trực tiếp. Hệ thống không thay thế toàn bộ chức năng của một giải pháp ERP tích hợp.

## 3. Các bên liên quan và vai trò nghiệp vụ (Stakeholders)

| Tác nhân | Vai trò và trách nhiệm |
|---|---|
| Nhân viên kế hoạch | Quản lý đơn hàng khách hàng, sản phẩm và định mức nguyên vật liệu phục vụ xác định nhu cầu mua |
| Nhân viên thu mua | Xác định nhu cầu mua, quản lý nhà cung cấp, yêu cầu mẫu, báo giá, hợp đồng, lập đơn đặt mua và theo dõi tiến độ |
| Trưởng phòng thu mua | Kiểm tra nội dung đơn đặt mua, thực hiện phê duyệt cấp một và giám sát hoạt động thu mua |
| Giám đốc | Xem xét và phê duyệt đơn đặt mua cấp hai |
| Nhân viên kiểm soát chất lượng (QC) | Kiểm tra, xác nhận mẫu nguyên vật liệu và đánh giá chất lượng hàng giao |
| Nhân viên kho | Tiếp nhận hàng, lập phiếu nhập kho đối với hàng đạt yêu cầu và xử lý nghiệp vụ trả hàng |
| Kế toán công nợ | Rà soát hồ sơ đối chiếu, xử lý chênh lệch, chốt công nợ, quản lý hóa đơn và thanh toán |
| Quản trị hệ thống | Quản lý thông tin nhân viên, tài khoản, quyền truy cập theo vai trò và nhật ký hệ thống |

Việc phân định vai trò và trách nhiệm là cơ sở xây dựng chức năng, luồng phê duyệt và cơ chế kiểm soát quyền truy cập của hệ thống.

## 4. Phân tích quy trình nghiệp vụ mua hàng

### 4.1. Quy trình tổng thể (Procure-to-Pay)

| Giai đoạn | Nội dung xử lý | Kết quả đầu ra |
|---|---|---|
| Xác định nhu cầu | Phân tích đơn hàng khách hàng, BOM đang áp dụng và lượng nguyên vật liệu dư có thể sử dụng | Nhu cầu mua nguyên vật liệu |
| Chuẩn bị đặt mua | Xác nhận mẫu đối với vật tư có yêu cầu, quản lý báo giá và hợp đồng hợp lệ | Thông tin làm căn cứ đặt mua |
| Lập và phê duyệt đơn đặt mua | Lập đơn theo nhu cầu, trình duyệt qua các cấp quản lý và xử lý trường hợp từ chối | Đơn đặt mua được phê duyệt |
| Giao nhận và kiểm tra chất lượng | Theo dõi từng đợt giao hàng, ghi nhận số lượng và kết quả kiểm tra chất lượng | Thông tin giao nhận và kết quả QC |
| Nhập kho và xử lý hàng không đạt | Nhập kho số lượng đạt yêu cầu, trả hàng không đạt và theo dõi giao bù | Phiếu nhập kho, phiếu trả hàng và thông tin giao bù |
| Đối chiếu công nợ | Đối chiếu số lượng, đơn giá và giá trị hàng mua; xử lý chênh lệch theo kỳ | Hồ sơ đối chiếu được xác nhận và chốt |
| Hóa đơn và thanh toán | Ghi nhận hóa đơn, xác định hạn thanh toán và theo dõi các lần thanh toán | Thông tin hóa đơn và công nợ còn lại |

### 4.2. Luồng dữ liệu và chứng từ nghiệp vụ

Các chứng từ được liên kết xuyên suốt quá trình xử lý:

Đơn hàng khách hàng → Định mức nguyên vật liệu (BOM) → Nhu cầu mua hàng → Đơn đặt mua → Phiếu giao hàng → Kết quả kiểm tra chất lượng → Phiếu nhập kho → Hồ sơ đối chiếu công nợ → Hóa đơn → Thanh toán.

Đối với hàng không đạt yêu cầu chất lượng, hệ thống hỗ trợ luồng xử lý trả hàng, giao bù và kiểm tra lại trước khi nhập kho.

Sự liên kết giữa các chứng từ giúp hỗ trợ truy xuất thông tin, kiểm soát tiến độ và đảm bảo tính nhất quán dữ liệu giữa các bộ phận.

## 5. Phân tích yêu cầu hệ thống (Requirements Analysis)

### 5.1. Yêu cầu chức năng (Functional Requirements)

| Mã yêu cầu | Tên yêu cầu | Mô tả nghiệp vụ |
|---|---|---|
| FR1 | Đăng nhập, đăng xuất và đổi mật khẩu | Xác thực người dùng, kiểm soát quyền truy cập và yêu cầu đổi mật khẩu tạm thời |
| FR2 | Quản lý nguyên vật liệu | Quản lý mã vật tư, tên nguyên vật liệu, quy cách, đơn vị tính, nhóm vật tư và yêu cầu xác nhận mẫu |
| FR3 | Quản lý nhà cung cấp | Quản lý thông tin nhà cung cấp, thời hạn thanh toán mặc định và trạng thái hợp tác |
| FR4 | Quản lý khách hàng và đơn hàng khách hàng | Quản lý thông tin khách hàng, sản phẩm, số lượng đặt và thời hạn giao hàng |
| FR5 | Quản lý sản phẩm và định mức nguyên vật liệu | Quản lý sản phẩm, phiên bản BOM và số lượng nguyên vật liệu sử dụng cho từng sản phẩm |
| FR6 | Quản lý nhu cầu mua hàng | Tính toán nhu cầu theo đơn hàng và BOM, ghi nhận lượng dư sử dụng, xác định số lượng cần mua và số lượng còn cần đặt |
| FR7 | Xác nhận mẫu | Lập yêu cầu mẫu, ghi nhận kết quả từng lần xác nhận và kiểm soát điều kiện mẫu đạt trước khi đặt mua |
| FR8 | Quản lý báo giá nhà cung cấp | Quản lý báo giá theo nguyên vật liệu, nhà cung cấp và thời gian hiệu lực; kiểm soát trùng khoảng hiệu lực |
| FR9 | Quản lý hợp đồng mua hàng | Quản lý thông tin hợp đồng, thời hạn hiệu lực, điều khoản giao hàng và thanh toán |
| FR10 | Lập đơn đặt mua hàng | Lập, chỉnh sửa, tra cứu và in đơn đặt mua căn cứ vào nhu cầu, báo giá và hợp đồng hợp lệ |
| FR11 | Phê duyệt đơn đặt mua hàng | Trình duyệt, phê duyệt, từ chối và trình duyệt lại; lưu lịch sử và kiểm soát điều kiện gửi đơn |
| FR12 | Theo dõi tiến độ mua hàng và giao hàng | Ghi nhận từng đợt giao hàng, theo dõi số lượng đã đặt, đã giao, đã nhập kho và còn thiếu |
| FR13 | Kiểm tra chất lượng đầu vào | Ghi nhận số lượng đạt, không đạt và lý do không đạt theo từng đợt giao hàng |
| FR14 | Nhập kho hàng mua | Lập, tra cứu và in phiếu nhập kho đối với số lượng nguyên vật liệu đạt yêu cầu chất lượng |
| FR15 | Quản lý trả hàng và giao bù | Lập phiếu trả hàng, theo dõi phương án khắc phục, số lượng giao bù và kết quả kiểm tra lại |
| FR16 | Đối chiếu công nợ nhà cung cấp | Lập hồ sơ theo kỳ, đối chiếu số lượng, đơn giá và giá trị hàng mua; xử lý chênh lệch, xác nhận và chốt công nợ |
| FR17 | Quản lý hóa đơn và thanh toán | Ghi nhận hóa đơn sau khi chốt công nợ, xác định hạn thanh toán và theo dõi các lần thanh toán |
| FR18 | Tổng quan và báo cáo thống kê | Hiển thị thông tin tổng quan, hỗ trợ xem, lọc, in và xuất báo cáo theo quyền truy cập |
| FR19 | Quản lý tài khoản và phân quyền | Tạo, khóa, mở khóa tài khoản, đặt lại mật khẩu và tra cứu quyền sử dụng chức năng theo vai trò |
| FR20 | Quản lý nhân viên | Quản lý thông tin nhân viên, bộ phận, chức vụ, trạng thái làm việc và điều kiện liên kết dữ liệu |
| FR21 | Tra cứu nhật ký hệ thống | Tra cứu người dùng, thời gian, thao tác, đối tượng và nội dung xử lý trên hệ thống |

### 5.2. Yêu cầu phi chức năng (Non-functional Requirements)

| Mã yêu cầu | Yêu cầu | Tiêu chí thiết kế |
|---|---|---|
| NFR1 | Hiệu năng (Performance) | Đáp ứng thời gian xử lý, cập nhật, tra cứu và tổng hợp báo cáo phù hợp với nhu cầu sử dụng |
| NFR2 | Tính ổn định (Reliability) | Hạn chế gián đoạn trong quá trình xử lý nghiệp vụ; cung cấp thông báo lỗi rõ ràng |
| NFR3 | Tính bảo mật (Security) | Xác thực, kiểm soát quyền truy cập theo vai trò, bảo vệ mật khẩu và không ghi mật khẩu vào nhật ký |
| NFR4 | Khả năng sử dụng (Usability) | Giao diện rõ ràng, thuật ngữ thống nhất, hỗ trợ tìm kiếm, lọc, in và xuất dữ liệu |
| NFR5 | Tính toàn vẹn dữ liệu (Data Integrity) | Kiểm soát số lượng, ngày tháng, dữ liệu liên kết, điều kiện cập nhật và xóa dữ liệu |
| NFR6 | Tính nhất quán dữ liệu (Data Consistency) | Đảm bảo các cập nhật trong cùng một nghiệp vụ được thực hiện đồng bộ, hạn chế lưu dữ liệu dở dang khi xảy ra lỗi |
| NFR7 | Khả năng sao lưu và phục hồi (Backup & Recovery) | Xác định nhu cầu sao lưu và phục hồi dữ liệu khi xảy ra sự cố |
| NFR8 | Khả năng bảo trì (Maintainability) | Tổ chức mã nguồn và cơ sở dữ liệu rõ ràng, hỗ trợ sửa lỗi, bảo trì và mở rộng chức năng |

Các tiêu chí trên là yêu cầu thiết kế hệ thống, không đồng nghĩa với kết quả đánh giá hiệu năng, bảo mật hoặc vận hành độc lập trong môi trường thực tế.

## 6. Quy tắc nghiệp vụ (Business Rules)

| Nhóm nghiệp vụ | Quy tắc kiểm soát |
|---|---|
| Định mức nguyên vật liệu | Mỗi sản phẩm chỉ có một phiên bản BOM đang áp dụng tại một thời điểm |
| Xác định nhu cầu mua | Số lượng cần mua được xác định dựa trên nhu cầu nguyên vật liệu và lượng dư có thể sử dụng |
| Xác nhận mẫu | Nguyên vật liệu bắt buộc xác nhận mẫu phải có kết quả đạt yêu cầu trước khi thực hiện đặt mua |
| Quản lý báo giá | Báo giá phải phù hợp với nguyên vật liệu, nhà cung cấp và thời gian hiệu lực; không được trùng khoảng hiệu lực |
| Quản lý hợp đồng | Hợp đồng làm căn cứ đặt mua phải đáp ứng điều kiện hiệu lực theo nghiệp vụ |
| Phê duyệt đơn đặt mua | Đơn đặt mua phải được phê duyệt đúng trình tự qua hai cấp trước khi gửi nhà cung cấp |
| Xử lý đơn bị từ chối | Đơn đặt mua bị từ chối phải được điều chỉnh và trình duyệt lại theo quy trình |
| Kiểm tra chất lượng | Số lượng đạt và không đạt phải phù hợp với số lượng nguyên vật liệu được kiểm tra |
| Nhập kho hàng mua | Chỉ cho phép nhập kho số lượng nguyên vật liệu đạt yêu cầu chất lượng |
| Trả hàng và giao bù | Hàng không đạt được xử lý theo nghiệp vụ trả hàng; hàng giao bù phải được kiểm tra lại |
| Đối chiếu công nợ | Số liệu chênh lệch phải được xử lý trước khi xác nhận và chốt công nợ |
| Hóa đơn nhà cung cấp | Ghi nhận hóa đơn sau khi hoàn tất chốt hồ sơ đối chiếu công nợ |
| Thanh toán | Theo dõi số tiền đã thanh toán và công nợ còn lại, đảm bảo giá trị thanh toán phù hợp với nghĩa vụ phải trả |
| Phân quyền | Người dùng chỉ được truy cập và xử lý nghiệp vụ thuộc phạm vi quyền hạn được phân công |

Các quy tắc nghiệp vụ được sử dụng làm cơ sở xây dựng luồng xử lý, chức năng phần mềm và các ràng buộc kiểm soát dữ liệu.

## 7. Mô hình hóa và thiết kế hệ thống

### 7.1. Mô hình Use Case

Xác định các tác nhân, phạm vi chức năng và sự tương tác giữa người dùng với hệ thống.

| Mô hình | Tài liệu |
|---|---|
| Use Case tổng thể | [Xem sơ đồ](diagrams/use-case-overview.png) |
| Quản lý định mức nguyên vật liệu | [Xem sơ đồ](diagrams/use-case-bom.png) |
| Quản lý nhu cầu mua hàng | [Xem sơ đồ](diagrams/use-case-purchase-demand.png) |
| Quản lý đơn đặt mua | [Xem sơ đồ](diagrams/use-case-purchase-order.png) |
| Kiểm tra chất lượng | [Xem sơ đồ](diagrams/use-case-quality-control.png) |
| Quản lý công nợ | [Xem sơ đồ](diagrams/use-case-payables.png) |

### 7.2. Mô hình phân rã chức năng (BFD)

Phân rã hệ thống thành các nhóm chức năng nghiệp vụ và chức năng thành phần, làm cơ sở xác định phạm vi thiết kế và tổ chức các phân hệ.

![Mô hình phân rã chức năng](diagrams/bfd.png)

### 7.3. Mô hình luồng dữ liệu (DFD)

Mô hình hóa quá trình tiếp nhận, xử lý, lưu trữ và trao đổi dữ liệu giữa các tác nhân, tiến trình nghiệp vụ và kho dữ liệu.

| Mô hình | Tài liệu |
|---|---|
| DFD mức ngữ cảnh | [Xem sơ đồ](diagrams/dfd-context.png) |
| DFD mức 1 | [Xem sơ đồ](diagrams/dfd-level-1.png) |
| DFD mức 2 – Quản lý nhu cầu mua | [Xem sơ đồ](diagrams/dfd-level-2-purchase-demand.png) |
| DFD mức 2 – Quản lý đặt mua | [Xem sơ đồ](diagrams/dfd-level-2-purchase-order.png) |
| DFD mức 2 – Quản lý giao nhận | [Xem sơ đồ](diagrams/dfd-level-2-receiving.png) |
| DFD mức 2 – Quản lý công nợ | [Xem sơ đồ](diagrams/dfd-level-2-payables.png) |

### 7.4. Mô hình thực thể – kết hợp (ERD)

Xác định các thực thể, thuộc tính và mối quan hệ trong hệ thống, làm cơ sở thiết kế cơ sở dữ liệu quan hệ và đảm bảo liên kết thông tin giữa các nghiệp vụ.

[Xem mô hình ERD tổng thể](diagrams/erd.png)

### 7.5. Thiết kế cơ sở dữ liệu

Cơ sở dữ liệu được xây dựng trên Microsoft SQL Server với các nhóm dữ liệu liên quan đến danh mục, nhu cầu mua, đặt mua, giao nhận, công nợ và quản trị hệ thống.

- Thiết kế cấu trúc bảng, khóa chính, khóa ngoại và mối quan hệ giữa các thực thể.
- Xây dựng các ràng buộc nhằm đảm bảo tính toàn vẹn và nhất quán dữ liệu.
- Sử dụng View và Trigger để hỗ trợ truy vấn, xử lý và kiểm soát nghiệp vụ.
- Tổ chức dữ liệu phục vụ tra cứu chứng từ và tổng hợp báo cáo.

[Xem mã nguồn cơ sở dữ liệu](../src/Database/QuanLyMuaHangHollyWood.sql)

## 8. Yêu cầu báo cáo và thông tin quản lý

| Báo cáo | Mục đích nghiệp vụ |
|---|---|
| Tiến độ đáp ứng đơn hàng khách hàng | Theo dõi khả năng đáp ứng nhu cầu nguyên vật liệu phục vụ sản xuất |
| Theo dõi xác nhận mẫu | Kiểm soát tình trạng yêu cầu mẫu và kết quả xác nhận nguyên vật liệu |
| Giao hàng, kiểm tra chất lượng và giao bù | Theo dõi tiến độ cung ứng, chất lượng hàng giao và tình trạng xử lý hàng không đạt |
| Tổng hợp giá trị mua hàng | Tổng hợp giá trị đặt mua và giá trị hàng đã nhập kho |
| Đối chiếu công nợ theo kỳ | Theo dõi tình trạng đối chiếu, xác nhận và chốt công nợ nhà cung cấp |
| Công nợ và hạn thanh toán | Theo dõi số tiền phải trả, tình trạng thanh toán và thời hạn thanh toán |

[Xem giao diện báo cáo và chức năng hệ thống](screenshots/README.md)

## 9. Kịch bản kiểm tra nghiệp vụ (Business Test Scenarios)

Các kịch bản dưới đây mô tả điều kiện xử lý và kết quả mong đợi, làm cơ sở kiểm tra sự phù hợp giữa chức năng phần mềm và yêu cầu nghiệp vụ.

| Kịch bản | Nội dung kiểm tra | Kết quả mong đợi |
|---|---|---|
| Xác định nhu cầu mua | Tính nhu cầu từ đơn hàng khách hàng và BOM đang áp dụng, sau khi ghi nhận lượng dư sử dụng | Xác định đúng số lượng nguyên vật liệu cần mua |
| Phê duyệt đơn đặt mua | Trình duyệt đơn qua các cấp quản lý | Chỉ cho phép gửi đơn đặt mua sau khi hoàn tất phê duyệt |
| Xử lý đơn bị từ chối | Từ chối, điều chỉnh và trình duyệt lại đơn đặt mua | Ghi nhận lịch sử xử lý và đảm bảo đúng trình tự phê duyệt |
| Giao nhận và kiểm tra chất lượng | Ghi nhận đợt giao hàng gồm nguyên vật liệu đạt và không đạt yêu cầu | Chỉ nhập kho số lượng nguyên vật liệu đạt chất lượng |
| Trả hàng và giao bù | Lập phiếu trả hàng, ghi nhận giao bù và kiểm tra lại | Theo dõi được tiến độ xử lý và số lượng hàng giao bù |
| Đối chiếu công nợ | Ghi nhận chênh lệch, xử lý, xác nhận và chốt công nợ | Hồ sơ đối chiếu được chốt khi đáp ứng các điều kiện nghiệp vụ |
| Ghi nhận hóa đơn và thanh toán | Ghi nhận hóa đơn, theo dõi các lần thanh toán | Cập nhật được số tiền đã thanh toán và công nợ còn lại |
| Kiểm soát quyền truy cập | Đăng nhập với các vai trò người dùng khác nhau | Chỉ truy cập được các chức năng thuộc phạm vi quyền hạn tương ứng |

Các kịch bản thể hiện kết quả mong đợi theo yêu cầu nghiệp vụ, không phải biên bản xác nhận kết quả kiểm thử hoặc nghiệm thu độc lập.

## 10. Phạm vi ứng dụng và định hướng phát triển

Hệ thống thể hiện sự liên kết giữa các nghiệp vụ kế hoạch, thu mua, kiểm soát chất lượng, kho và kế toán công nợ thông qua quy trình xử lý và dữ liệu được tổ chức thống nhất.

Đây là nền tảng để tiếp cận việc phân tích, thiết kế và triển khai các hệ thống thông tin quản lý doanh nghiệp, đặc biệt đối với nghiệp vụ quản lý mua hàng, quản lý vật tư và quy trình Procure-to-Pay (P2P).

Trong tương lai, hệ thống có thể được mở rộng theo hướng:

- Tích hợp với các phân hệ quản lý kho, sản xuất và kế toán.
- Bổ sung chức năng đánh giá hiệu quả hoạt động của nhà cung cấp.
- Hoàn thiện cơ chế cấu hình quyền truy cập và thông báo nghiệp vụ.
- Hoàn thiện phương án sao lưu, phục hồi và kiểm thử hệ thống trong môi trường vận hành thực tế.

---

[Quay lại trang giới thiệu dự án](../README.md) |
[Xem giao diện hệ thống](screenshots/README.md)
