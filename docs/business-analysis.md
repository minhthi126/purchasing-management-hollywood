# Phân tích nghiệp vụ và thiết kế hệ thống quản lý mua hàng

Tài liệu trình bày phạm vi nghiệp vụ, yêu cầu hệ thống, vai trò của các bộ phận tham gia, quy tắc nghiệp vụ và các mô hình phân tích, thiết kế hệ thống quản lý mua hàng tại doanh nghiệp sản xuất nội thất.

## Phạm vi

Từ đơn hàng của khách, BOM và xác định nhu cầu nguyên vật liệu đến đặt mua, giao nhận, kiểm tra chất lượng và thanh toán nhà cung cấp. Hỗ trợ theo dõi nghiệp vụ theo quyền người dùng.

## Vai trò nghiệp vụ

| Vai trò | Trách nhiệm chính |
|---|---|
| Nhân viên kế hoạch | Đơn khách, sản phẩm, BOM |
| Nhân viên thu mua | Nhu cầu mua, yêu cầu mẫu, giá, hợp đồng, đơn đặt mua và theo dõi |
| Trưởng phòng thu mua | Phê duyệt cấp 1, giám sát |
| Giám đốc | Phê duyệt cấp 2 |
| Nhân viên QC | Xác nhận mẫu, kiểm tra hàng giao |
| Nhân viên kho | Tiếp nhận, nhập kho hàng đạt, trả hàng |
| Kế toán công nợ | Rà soát/chốt công nợ, hóa đơn, thanh toán |
| Quản trị hệ thống | Tài khoản, quyền truy cập theo vai trò, nhật ký |

## Các quy tắc nghiệp vụ tiêu biểu

| Nghiệp vụ | Kiểm soát được thiết kế |
|---|---|
| BOM và nhu cầu mua | Mỗi sản phẩm chỉ có một BOM đang áp dụng; tính số lượng cần mua từ nhu cầu theo BOM và lượng dư sử dụng |
| Mẫu, báo giá, hợp đồng | Vật tư bắt buộc xác nhận mẫu phải có kết quả đạt; giá và chứng từ căn cứ phải hợp lệ |
| Đơn đặt mua | Phê duyệt đúng thứ tự hai cấp trước khi gửi NCC; lưu lịch sử xử lý và trình duyệt lại khi cần |
| Giao hàng và QC | Theo dõi từng đợt; ghi nhận số đạt, không đạt; số lượng giao và QC phải nhất quán với chứng từ liên quan |
| Nhập kho, trả hàng, giao bù | Chỉ nhập số lượng QC đạt; hàng không đạt được trả và theo dõi khắc phục/giao bù |
| Đối chiếu và hóa đơn | Đối chiếu theo kỳ; xử lý chênh lệch và chốt trước khi ghi nhận hóa đơn |
| Thanh toán | Theo dõi từng lần thanh toán, hạn thanh toán và phần giá trị còn lại |
| Quyền truy cập | Giới hạn chức năng theo vai trò; ghi nhật ký thao tác; đổi mật khẩu tạm thời |

## Sáu báo cáo

1. Tiến độ đáp ứng đơn khách
2. Theo dõi xác nhận mẫu
3. Giao hàng – kiểm tra chất lượng – hàng bù
4. Tổng hợp giá trị mua
5. Đối chiếu theo kỳ
6. Công nợ và hạn thanh toán

## Các yêu cầu chất lượng

Báo cáo xác định 8 yêu cầu phi chức năng, bao gồm hiệu năng, ổn định, bảo mật, dễ sử dụng, toàn vẹn dữ liệu. Đây là yêu cầu thiết kế, không phải chứng nhận hiệu năng hoặc bảo mật đã được kiểm thử độc lập.

## Kịch bản minh họa nên trình bày khi phỏng vấn

- Tạo nhu cầu mua từ đơn khách và BOM, kiểm tra lượng cần mua sau khi trừ lượng dư.
- Lập đơn mua, từ chối ở cấp 1, chỉnh sửa, trình lại, phê duyệt đủ hai cấp rồi ghi nhận gửi NCC.
- Ghi nhận đợt giao có hàng không đạt, nhập kho phần đạt và lập phiếu trả, theo dõi giao bù.
- Tạo kỳ đối chiếu, xử lý chênh lệch, chốt công nợ, ghi nhận hóa đơn và thanh toán.
- Đăng nhập với các vai trò khác nhau để minh họa giới hạn chức năng.

Các kịch bản được đề xuất dựa trên quy trình thao tác trong Chương 4; không phải kết quả chạy kiểm thử mới.

## Mô hình

Xem [Use Case](diagrams/use-case-overview.png), [BFD](diagrams/bfd.png), [DFD mức ngữ cảnh](diagrams/dfd-context.png), [DFD mức 1](diagrams/dfd-level-1.png), [DFD cấp 2](diagrams/dfd-level-2-purchase-order.png) và [ERD](diagrams/erd.png). Các ảnh được trích nguyên từ báo cáo, không tạo lại.

## Danh mục yêu cầu (trích Chương 3)

### 21 yêu cầu chức năng

| Mã | Yêu cầu |
|---|---|
| FR1 | Đăng nhập, đăng xuất và đổi mật khẩu |
| FR2 | Quản lý nguyên vật liệu |
| FR3 | Quản lý nhà cung cấp |
| FR4 | Quản lý khách hàng và đơn hàng khách hàng |
| FR5 | Quản lý sản phẩm và định mức nguyên vật liệu |
| FR6 | Quản lý nhu cầu mua hàng |
| FR7 | Xác nhận mẫu |
| FR8 | Quản lý báo giá nhà cung cấp |
| FR9 | Quản lý hợp đồng mua hàng |
| FR10 | Lập đơn đặt mua hàng |
| FR11 | Phê duyệt đơn đặt mua hàng |
| FR12 | Theo dõi tiến độ mua hàng và giao hàng |
| FR13 | Kiểm tra chất lượng đầu vào |
| FR14 | Nhập kho hàng mua |
| FR15 | Quản lý trả hàng và giao bù |
| FR16 | Đối chiếu công nợ nhà cung cấp |
| FR17 | Quản lý hóa đơn và thanh toán |
| FR18 | Tổng quan và báo cáo thống kê |
| FR19 | Quản lý tài khoản và phân quyền theo vai trò |
| FR20 | Quản lý nhân viên |
| FR21 | Tra cứu nhật ký hệ thống |

### 8 yêu cầu phi chức năng

| Mã | Yêu cầu |
|---|---|
| NFR1 | Hiệu năng |
| NFR2 | Tính ổn định |
| NFR3 | Tính bảo mật |
| NFR4 | Dễ sử dụng |
| NFR5 | Tính toàn vẹn dữ liệu |
| NFR6 | Tính nhất quán dữ liệu |
| NFR7 | Khả năng sao lưu và phục hồi |
| NFR8 | Khả năng bảo trì |
