# RoomDecor2D: Thiết kế tổng thể

**Trạng thái: Approved, người dùng duyệt ngày 2026-12-28.**

Tài liệu này chốt phạm vi và thứ tự làm. Hành vi chi tiết của từng tính năng nằm trong `docs/<feature>/spec.md`. Tham khảo: `docs/reference-cornerlet.md`.

## 1. Người dùng đã chốt

- Theme cozy chung chung. Theme riêng để sau.
- Chỉ làm Android, màn hình dọc. iOS và desktop không nằm trong phạm vi.
- Người chơi từ 8 tuổi trở lên, thích nghệ thuật và trang trí. Có trẻ em, nên phải theo chính sách Families của Google Play (mục 5).
- Art làm bằng công cụ AI. Xem `docs/ai-art-tools.md`.
- Xem quảng cáo để mở khóa sticker, background...
- Không timer, không điểm, không thua.

Các phần dưới đây là đề xuất đã được duyệt.

## 2. Vòng chơi

Chọn phòng → lấy sticker từ khay → sắp xếp → tự lưu → chụp ảnh → làm tiếp hoặc mở phòng mới.

## 3. Phạm vi bản đầu (MVP)

- 1 phòng, 3 background (2 miễn phí, 1 khóa).
- Khoảng 60 sticker: 20 loại đồ × 3 mẫu. Có sẵn nhiều mẫu mỗi loại để tính năng đổi mẫu có ý nghĩa.
- 48 sticker miễn phí, 12 sticker khóa (20%, bằng tỉ lệ của game gốc) chia thành 3 gói.
- Loại đồ nào cũng phải có ít nhất 2 mẫu miễn phí.
- Lưu trên thiết bị, không cần tài khoản.

Ngoài MVP: Puzzle mode, ngày/đêm, sticker gắn theo đồ nội thất, mua trong app, cloud save, chia sẻ phòng cho người khác.

### Hướng thao tác (học từ lần chơi thử)

- Phòng góc nhìn isometric, chiếm nửa trên màn hình. Khay sticker ở nửa dưới, dễ chạm bằng ngón cái.
- Khi kéo sticker từ khay, sticker nổi phía trên ngón tay để không bị che. Khi kéo sticker đã đặt trong phòng thì không nổi, giữ nguyên chỗ ngón tay đang nắm (SM-04 trong `docs/select-move/flow.md`).
- Nút chỉnh sửa nằm quanh sticker đang chọn và tự tránh mép màn hình.
- Kéo sticker đã đặt xuống khay để xóa, mờ đi để báo trước.
- Nút đổi lớp chỉ hiện khi sticker chồng nhau.

## 4. Thứ tự tính năng

| # | Thư mục docs | Nội dung | MVP |
|---|---|---|---|
| 1 | `drag-sticker` | Chạm hoặc kéo sticker từ khay vào phòng | Có |
| 1b | `hold-hint` | Hướng dẫn "nhấn giữ để kéo" cho lần chơi đầu (người dùng duyệt 2026-12-28) | Có |
| 2 | `select-move` | Chọn, di chuyển, chọn sticker bên dưới, kéo xuống khay để xóa | Có |
| 3 | `transform-sticker` | Resize, mirror (không xoay, theo D-08) | Có |
| 4 | `edit-sticker` | Đổi lớp, đổi mẫu, nút xóa | Có |
| 5 | `undo` | Hoàn tác | Có |
| 6 | `save-room` | Tự lưu và mở lại | Có |
| 7 | `zoom-pan` | Zoom, pan phòng | Có |
| 8 | `sticker-tray` | Tab nhóm và duyệt khay | Có |
| 9 | `background` | Đổi background | Có |
| 10 | `rewarded-unlock` | Xem quảng cáo để mở khóa | Có |
| 11 | `photo` | Lưu ảnh góc phòng | Có |
| 12 | `room-shelf` | Nhiều phòng, kệ các góc đã làm | Không |

## 5. Quảng cáo mở khóa

Nguyên tắc:

- Chỉ dùng rewarded ad do người chơi tự bấm. Không interstitial, không banner khi đang trang trí.
- Mở khóa **theo gói** hoặc theo background, không theo từng sticker lẻ, để tránh phải xem quá nhiều.
- Mở một lần, dùng vĩnh viễn trên thiết bị.
- Nội dung miễn phí đủ để hoàn thành một góc đẹp.
- Nội dung khóa vẫn nằm trong khay, có huy hiệu video. Chạm vào thì hiện popup ghi rõ phần thưởng, người chơi đồng ý mới chiếu quảng cáo. Game gốc bỏ qua bước hỏi này, mình không làm theo.
- Xem xong thì đặt luôn sticker vừa chạm vào phòng, cả gói được mở.
- Quảng cáo lỗi, không có mạng hoặc hết quảng cáo: báo nhẹ nhàng, phòng đang làm không bị ảnh hưởng.

Ràng buộc từ chính sách AdMob (https://support.google.com/admob/answer/7313578):

- Người chơi phải chủ động đồng ý trước khi quảng cáo hiện.
- Trước mỗi quảng cáo phải ghi rõ cần làm gì và nhận được gì. Cần nhiều quảng cáo thì ghi rõ số lượng.
- Phải có cách bỏ qua hoặc từ chối, và từ chối không được cản trở việc chơi bình thường.
- Xem xong thì phải trao thưởng.
- Phần thưởng chỉ dùng trong app và không chuyển nhượng được.

Ràng buộc vì có trẻ em, từ chính sách Families (https://support.google.com/googleplay/android-developer/answer/9893335) và AdMob (https://support.google.com/admob/answer/6223431):

- Chỉ dùng phiên bản ads SDK có trong danh sách Families self-certified. Cần kiểm tra danh sách trước khi chọn SDK.
- Không quảng cáo cá nhân hóa, không remarketing cho trẻ em hoặc người chưa rõ tuổi.
- Rewarded ad cũng phải **đóng được sau 5 giây**.
- Với AdMob: age treatment là `CHILD` và `max_ad_content_rating` là `G`.
- Không gửi mã quảng cáo Android (AAID) của trẻ em hoặc người chưa rõ tuổi.
- Đối tượng gồm cả trẻ em và người lớn: phải có màn hình hỏi tuổi trung lập (tự nhập ngày sinh, không điền sẵn).
- Phải có privacy policy. Không dùng lời lẽ gây áp lực để trẻ xem quảng cáo.
- Google Play không có nhóm "từ 8 tuổi". Các nhóm gần nhất là 6-8 và 9-12.

Đây là tóm tắt kỹ thuật, không phải tư vấn pháp lý. Chưa tra cứu: COPPA, GDPR và luật Việt Nam về dữ liệu trẻ em.

## 6. Quy tắc nội dung

- Cấu trúc: **theme → loại đồ (kind) → mẫu (variant)**, khớp với tên file `stk_<theme>_<kind>_<variant>.png`.
- Danh sách kind dùng chung cho mọi theme. Theme mới chỉ cần vẽ lại, không cần sửa code.
- Đổi mẫu chỉ đổi giữa các variant cùng theme và cùng kind.
- Tên game, sticker và bố cục phải tự làm. Không dùng hình của Cornerlet trong game hoặc làm ảnh tham chiếu cho AI.

## 7. Quyết định

Đã duyệt theo cột Quyết định. Riêng D-04 còn mở, chờ số đo hiệu năng.

| ID | Câu hỏi | Quyết định | Cần trước tính năng |
|---|---|---|---|
| D-01 | Pinch làm gì? | Giống game gốc: đang chọn thì resize sticker, không chọn gì thì zoom phòng | 3, 7 |
| D-02 | Kéo từ khay rồi thả ngoài phòng? | Thả lại trên khay thì hủy. Thả trên nền trời thì giữ, giống game gốc | 1 |
| D-03 | Một sticker dùng được nhiều lần? | Có, không giới hạn | 1 |
| D-04 | Giới hạn số sticker mỗi phòng? | Chốt sau khi đo hiệu năng trên máy thật | 6 |
| D-05 | Một quảng cáo mở được gì? | 1 gói 4 sticker hoặc 1 background. Game gốc: 1 quảng cáo mở 1 sticker, nhiều lượt xem hơn nhưng dễ gây phiền | 10 |
| D-06 | Chọn nhóm tuổi nào trên Google Play? | 9-12 trở lên. Muốn nhận cả trẻ 8 tuổi thì phải chọn thêm nhóm 6-8 | 10 |
| D-07 | Đóng quảng cáo sớm sau 5 giây thì có được thưởng không? | Không, nhưng được xem lại ngay. Phải ghi rõ trước khi xem | 10 |
| D-08 | Có cho xoay tự do không? | Không trong MVP: đồ isometric xoay nghiêng sẽ lệch phối cảnh với sàn. Mirror đã cho 2 hướng | 3 |
| D-09 | Thứ tự trước/sau tự tính hay theo lúc đặt? | Đặt sticker từ khay thì tự tính theo vị trí. Di chuyển sticker đã đặt thì sticker vừa kéo nằm trên cùng sau khi thả (người dùng chốt 2026-12-30, SP-02 trong `docs/select-move/flow.md`). Người chơi chỉnh thêm bằng nút đổi lớp | 1, 4 |
| D-10 | Undo mấy bước? | 20 bước. Game gốc chỉ có 1, đây là chỗ mình làm tốt hơn | 5 |
| D-11 | Đổi mẫu, đổi màu hay cả hai? | MVP chỉ đổi mẫu. Đổi màu theo từng phần cần art tách lớp, khó làm với ảnh AI | 4 |
