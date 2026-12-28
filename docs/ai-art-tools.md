# Công cụ AI làm art

Tra cứu ngày 2026-12-28 từ trang chính thức. Giá và điều khoản có thể đổi, cần xem lại trước khi mua. Chưa thử công cụ nào.

## Đề xuất

**Dùng Scenario**: gói Starter để tìm style, lên gói Pro để train style riêng rồi làm hàng loạt. Khó khăn chính của game này là giữ hàng chục đến hàng trăm sticker cùng một style, và train style riêng giải quyết đúng việc đó.

## So sánh

| Công cụ | Giữ style | Nền trong suốt | Thương mại | Giá |
|---|---|---|---|---|
| **Scenario** | Train model riêng (từ gói Pro) | Có Remove Background, chưa xác nhận chất lượng PNG | Mọi gói trả phí. Gói free chỉ để thử | Starter $15, Pro $45/tháng |
| **Recraft** | Custom style từ 1-10 ảnh qua API | Có xóa nền, chưa xác nhận PNG alpha | Gói trả phí. Gói free **không** được dùng thương mại | Basic $12/tháng |
| **GPT Image** (OpenAI) | Ảnh tham chiếu, có thể lệch giữa các lần | Hỗ trợ trực tiếp, PNG/WebP | Người dùng sở hữu output theo điều khoản consumer. Chưa đọc điều khoản API | Chưa xác nhận giá mỗi ảnh |
| **Nano Banana 3** (Google) | Tối đa 14 ảnh tham chiếu | Hỗ trợ trực tiếp, PNG RGBA | Chưa xác nhận. Ảnh có watermark ẩn SynthID | Chưa xác nhận |

Lưu ý:

- Scenario gói tự đăng ký có thể dùng nội dung của mình để cải thiện dịch vụ và model của họ. Chỉ Enterprise có cam kết không train.
- Recraft cấm dùng ảnh tạo ra để train model AI, nên **không** lấy ảnh Recraft làm bộ train cho Scenario. Với ảnh từ công cụ khác, kiểm tra điều khoản tương tự trước.
- Scenario không bảo đảm ảnh AI là độc nhất hoặc được bảo hộ bản quyền.

## Góc nhìn

Phòng isometric, nên mọi đồ đặt sàn phải vẽ cùng một góc isometric và cùng một hướng. Hướng còn lại có được nhờ mirror. Đồ treo tường vẽ theo mặt nghiêng của tường. Đây là lỗi dễ gặp nhất khi tạo ảnh hàng loạt, cần kiểm tra đầu tiên.

## Cách làm

1. Tạo 10 sticker thử, đủ loại: sofa, đèn, cây, mèo, bánh...
2. Đặt cạnh nhau trên một background và kiểm tra: cùng độ dày viền, góc nhìn, hướng sáng, bảng màu.
3. Người dùng chọn style. Sửa tay 10-30 ảnh tốt nhất rồi dùng làm bộ train.
4. Làm hàng loạt theo bảng asset trong `docs/<feature>/art.md`.
5. Kiểm tra từng ảnh: viền alpha sạch, không chữ lạ, không giống logo hoặc nhân vật có bản quyền.
6. Lưu lại công cụ, gói, ngày tạo và prompt của từng asset.

Viền trắng và bóng của sticker nên làm trong Unity hoặc xử lý hàng loạt, không để AI vẽ, để mọi sticker có viền đều nhau.

## Nguồn

- https://www.scenario.com/pricing
- https://www.scenario.com/terms-and-conditions
- https://www.recraft.ai/docs/plans-and-billing/commercial-rights-and-ownership.md
- https://www.recraft.ai/docs/plans-and-billing/paid-plans.md
- https://developers.openai.com/api/docs/guides/image-generation
- https://openai.com/policies/row-terms-of-use/
- https://aistudio.google.com/docs/image-generation
