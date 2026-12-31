# Art: Dấu hiệu sticker đang được chọn (`select-move`)

Nguồn: `docs/select-move/spec.md` (Approved, bản cập nhật được người dùng duyệt ngày 2026-12-31 theo phiên chính báo lại), `docs/select-move/flow.md`, `docs/drag-sticker/art.md`.

Style guide chung của game nằm ở mục 1 của `docs/drag-sticker/art.md`, không viết lại ở đây. File này chỉ thêm dấu hiệu chọn, thay khung cam tạm. **Không cần ảnh mới.**

Mọi con số là gợi ý, chốt khi thử trên máy thật.

## 1. Thiết kế

### 1.1. Tổng quan

Dấu hiệu có hai phần, chỉ sticker đang chọn mới có:

1. **Vòng viền** ôm theo dáng sticker, nằm sát ngoài viền trắng. Hai màu: xanh đậm bên trong, kem bên ngoài. Luôn hiện trên mọi sticker khác.
2. **Bóng hình**: chính hình của sticker đó, hiện mờ xuyên qua những sticker đang che nó.

Nét của vòng viền cho biết sticker có đang bị che không:

| Tình trạng | Vòng viền | Bóng hình |
|---|---|---|
| Không bị sticker nào che | Nét liền | Không thấy |
| Bị che một phần | Nét đứt cả vòng | Thấy ở phần bị che |
| Bị che toàn bộ | Nét đứt cả vòng | Thấy cả hình |

"Bị che" nghĩa là có sticker nằm trước và phần nhìn thấy của hai sticker chồng nhau. Nằm sát cạnh nhau, hoặc chỉ chồng ở vùng trong suốt, thì không tính.

Vì sao cần cả hai phần:

- Chỉ có vòng viền thì khi bị che toàn bộ, người chơi chỉ thấy một đường viền trống trên sofa.
- Hai sticker cùng mẫu trùng khít (AC-11) có vòng viền và bóng hình giống hệt nhau. Chỉ nét liền hoặc nét đứt mới cho biết đang chọn cái trước hay cái sau.

### 1.2. Vòng viền

| Mục | Giá trị gợi ý |
|---|---|
| Dải trong | Xanh đậm `#1B6480`, dày 2,5 dp, bắt đầu từ mép ngoài viền trắng |
| Dải ngoài | Kem `#FFF4E2` (màu có sẵn), dày 1,5 dp |
| Tổng độ dày | 4 dp, khoảng 12 px trên màn hình rộng 1080 px |
| Nét đứt | Dải xanh: gạch 8 dp, hở 5 dp. Chỗ hở tô kem, nên dải kem luôn liền một vòng |
| Khớp nét đứt | Chỉnh nhẹ độ dài để vừa số gạch nguyên, không lộ chỗ nối |
| Góc | Bo tròn, không để góc nhọn đâm ra |
| Đường đi | Một vòng theo mép ngoài phần nhìn thấy (tính cả viền trắng, không tính bóng). Không viền các lỗ bên trong hình |
| Chuyển động | Đứng yên, không nhấp nháy, không chạy nét |

- **Không phủ lên viền trắng**, để sticker vẫn trông như sticker.
- **Độ dày cố định trên màn hình** khi zoom hoặc khi sticker đổi kích thước.
- Khe hẹp giữa các lá cây có thể bị vòng viền lấp kín. Chấp nhận được.

**Vì sao chọn hai màu này.** Tỉ lệ tương phản tính theo công thức WCAG, từ mã màu:

| Nền sát vòng viền | Xanh `#1B6480` | Kem `#FFF4E2` |
|---|---|---|
| Viền trắng của sticker | 6,6 | 1,1 |
| Nền trời `#CFE3EA` | 5,0 | 1,2 |
| Tường phải `#EBD0B8` / trái `#E0C2A8` | 4,5 / 3,9 | 1,4 / 1,6 |
| Sàn `#D9B48C` | 3,4 | 1,8 |
| Đất nung `#D98A6A` | 2,5 | 2,5 |
| Xanh lá đậm `#6F9A78` | 2,1 | 2,9 |
| Ca cao `#6B4A3A` (tối nhất) | 1,2 | 7,2 |

- Nền sáng thì dải xanh nổi, nền tối thì dải kem nổi.
- Trên nền trung bình, từng dải không thật nổi so với nền, nhưng hai dải chênh nhau 6,1 lần nên vẫn đọc ra vòng viền. Đây là chỗ cần xem kỹ trên máy thật.
- Khác biệt nằm ở độ sáng tối và kiểu nét, không chỉ ở màu, nên người mù màu vẫn phân biệt được.
- Xanh đậm là màu mới, **chỉ dành cho dấu hiệu chọn**. Không dùng cam như khung tạm vì gần với màu đất nung, gỗ và tường.

### 1.3. Bóng hình

| Mục | Giá trị gợi ý |
|---|---|
| Hình | Đúng ảnh của sticker, gồm viền trắng, không gồm bóng đổ |
| Vị trí | Trùng khít với sticker thật |
| Độ đậm | 35%. Phải lớn hơn 0 |
| Lớp hiển thị | Trên mọi sticker trong phòng, dưới vòng viền |

- Bóng hình chỉ để nhìn. Thứ tự thật của sticker không đổi (AC-13), và nó không được tính khi xét điểm chạm.
- Độ đậm phải đủ thấp để thấy rõ sticker phía trước vẫn ở phía trước.

### 1.4. Theo từng trạng thái

| Trạng thái | Dấu hiệu |
|---|---|
| Đã chọn, không thao tác | Theo bảng ở mục 1.1 |
| Đang nhấn, chưa vượt ngưỡng | Giữ như trước khi nhấn. Không có hiệu ứng nhấn riêng |
| Vừa vượt ngưỡng | Dấu hiệu ở sticker cũ tắt, sticker đang kéo có dấu hiệu ngay |
| Đang kéo | Vòng viền nét liền, đi cùng sticker. **Tắt bóng hình** vì sticker đang ở trên cùng |
| Tâm ở trong khay, sắp xóa | Vòng viền mờ cùng sticker, theo đúng tham số "Độ mờ khi sắp hủy" (SP-03). Không đổi màu, không thêm biểu tượng |
| Tâm ra khỏi khay | Cả hai đậm lại như cũ |
| Thả vào phòng hoặc nền trời | Nét liền, vì sticker nằm trên cùng |
| Đã xóa, hoặc chạm chỗ trống | Không còn dấu hiệu nào |
| Bị gián đoạn | Dấu hiệu về sticker và kiểu nét trước thao tác, không còn mờ |

Bóng hình phải tắt khi đang kéo. Nếu không, nó chồng lên sticker đang mờ và làm độ mờ sai so với tham số.

### 1.5. Thứ tự hiển thị

Từ sau ra trước:

1. Các sticker trong phòng, theo thứ tự thật.
2. Bóng hình của sticker đang chọn.
3. Vòng viền của sticker đang chọn.
4. Nút và khay. Dấu hiệu bị chúng che giống như sticker.
5. Sticker đang kéo cùng vòng viền của nó.
6. Popup.

Kéo sticker mới từ khay thì sticker đó chưa có dấu hiệu, sticker đang chọn trong phòng vẫn giữ dấu hiệu đến khi thả xong (AC-33 và AC-35 của `drag-sticker`).

## 2. Bảng asset

| Loại | Cần tạo |
|---|---|
| Ảnh (PNG), atlas | **Không** |
| Prompt tạo ảnh | **Không** |

Không có kích thước, pivot hay import mới. Bóng hình dùng lại ảnh sticker. Vòng viền vẽ bằng hình học để ôm đúng dáng mọi sticker, kể cả sticker thêm về sau, và giữ độ dày khi zoom.

## 3. Đề xuất kỹ thuật cho `unity-developer`

Đây là đề xuất. Cách làm khác vẫn được nếu đúng mục 1.

| Phần | Cách làm đề xuất |
|---|---|
| Đường viền ngoài | Tính sẵn trong Editor cùng dữ liệu phần nhìn thấy: một vòng điểm cho mỗi sticker, theo mép alpha 50%. Có thể giảm số điểm, lệch không quá 2 px ảnh |
| Vòng viền | Một mesh gồm hai dải cạnh nhau, đẩy ra phía ngoài từ đường viền. Màu đặt ở đỉnh, dùng material Sprite-Unlit có sẵn. Tính lại khi đổi sticker, đổi kiểu nét hoặc đổi zoom |
| Bóng hình | Một `SpriteRenderer` dùng lại sprite của sticker |
| Xét bị che | Dùng dữ liệu phần nhìn thấy, không dùng khung chữ nhật. Chỉ cần xét lại khi lựa chọn, thứ tự hoặc vị trí chính thức thay đổi, không xét mỗi frame |
| Số lượng | Cả phòng chỉ cần một bộ dấu hiệu, vì tối đa một sticker được chọn |
| Tham số trong Inspector | Hai màu, độ dày hai dải, gạch, hở, độ đậm bóng hình. Độ mờ khi sắp xóa dùng tham số có sẵn, không tạo thêm |

Lưu ý:

- **Không nên dùng shader viền chạy trực tiếp trên sprite sticker.** Ảnh chỉ chừa lề 4 px và atlas dự kiến cách nhau 8 px, còn vòng viền dày khoảng 22 px ảnh khi chưa zoom. Vòng viền sẽ bị cắt, hoặc lấy nhầm màu của ảnh bên cạnh trong atlas.
- Hai dải nên nằm cạnh nhau, không chồng lên nhau. Nếu chồng, lúc mờ sẽ lộ màu kem dưới dải xanh. Ở góc lõm cũng tránh để hai đoạn chồng nhau thành vệt đậm.
- Khi có mirror, đường viền và bóng hình phải lật theo sticker.

## 4. Đối chiếu AC

Dấu hiệu chọn trực tiếp:

| AC | Phần thiết kế đáp ứng |
|---|---|
| AC-14 | Mục 1.1: cả phòng chỉ có một bộ dấu hiệu, gắn với sticker đang chọn |
| AC-15 | Vòng viền hiện trên sticker che (1.2, 1.5), nét đứt (1.1), bóng hình ở phần bị che (1.3) |
| AC-16 | Như AC-15. Vòng viền đủ một vòng và bóng hình hiện cả hình nên biết đó là món nào |

AC khác mà người chơi nhận biết kết quả qua dấu hiệu:

| AC | Phần thiết kế đáp ứng |
|---|---|
| AC-01, 02, 05, 08, 47 | Dấu hiệu nằm ở đúng sticker được chọn (1.1) |
| AC-03, 70, 71 | Đang nhấn thì dấu hiệu không đổi (1.4) |
| AC-06, 07, 09, 10, 86 | Mỗi lần chuyển lớp, vòng viền và bóng hình chuyển sang sticker khác, nét liền hoặc đứt cho biết trên hay dưới (1.1) |
| AC-11, 103 | Hai sticker trùng khít: cái trước nét liền, cái sau nét đứt (1.1) |
| AC-12, 13 | Bóng hình trùng vị trí thật và không đổi thứ tự thật (1.3) |
| AC-17 đến 19, 54, 84 | Không còn dấu hiệu nào (1.4) |
| AC-20, 60 đến 62 | Lựa chọn không đổi thì dấu hiệu không đổi. Nút và khay không ảnh hưởng (1.5) |
| AC-31 | Dấu hiệu chuyển sang sticker đang kéo ngay khi vượt ngưỡng (1.4) |
| AC-36, 45 | Thả xong vẫn có vòng viền, nét liền (1.4) |
| AC-39 | Vòng viền đi cùng sticker ở lớp trên cùng khi kéo (1.5) |
| AC-51, 52, 76, 102 | Vòng viền mờ và đậm lại cùng sticker, chung một tham số. Bóng hình tắt khi kéo nên không làm sai độ mờ (1.4) |
| AC-57 | Dấu hiệu nằm dưới nút cùng với sticker (1.5) |
| AC-74 | Dấu hiệu về như trước thao tác, hoặc không có nếu trước đó chưa chọn gì (1.4) |

**Giới hạn đã biết:** từ ba sticker **cùng mẫu** trùng khít trở lên, các cái nằm sau đều hiện nét đứt giống nhau, nên không phân biệt được cái giữa với cái dưới cùng. Khác mẫu thì bóng hình phân biệt được.

## 5. Kiểm tra trên máy thật

- [ ] Nhìn ra ngay sticker đang chọn trên tường, sàn, nền trời, và khi nằm chồng lên sofa, thảm, đồ màu ca cao.
- [ ] Cốc bị sofa che toàn bộ: nhận ra đó là cốc, và vẫn hiểu cốc nằm phía sau.
- [ ] Hai cốc cùng mẫu trùng khít: thấy khác biệt sau mỗi lần chạm.
- [ ] Nét đứt đọc ra là nét đứt trên cốc và bánh, là hai sticker nhỏ nhất.
- [ ] Vòng viền không lấn át hình của sticker nhỏ.
- [ ] Đèn và cây chậu: vòng viền ôm gọn, không gai nhọn.
- [ ] Kéo vào khay: sticker và vòng viền mờ đều, không có vệt đậm hoặc lộ màu.
- [ ] Zoom: độ dày trên màn hình không đổi.
- [ ] Cho trẻ khoảng 8 tuổi xem và hỏi "món nào đang được chọn", không giải thích trước.

## 6. Quyết định

Đã chốt (người dùng, 2026-12-31, theo phiên chính báo lại):

| ID | Quyết định | Lý do |
|---|---|---|
| SA-01 | Duyệt cả ba phần: vòng viền xanh và kem, nét đứt khi bị che, bóng hình mờ | Bỏ bóng hình thì khó biết món nào khi bị che toàn bộ. Bỏ nét đứt thì hai sticker trùng khít trông giống nhau |

Không còn câu hỏi mở. Không thấy mâu thuẫn giữa các AC về dấu hiệu chọn. SM-09 không ảnh hưởng đến phần này.

## BÀN GIAO
- Đã làm: Thiết kế dấu hiệu chọn gồm vòng viền hai màu, nét đứt khi bị che và bóng hình mờ. Có đủ các trạng thái, đề xuất kỹ thuật và đối chiếu AC. Không cần ảnh mới. Người dùng duyệt SA-01 ngày 2026-12-31 (theo phiên chính báo lại). Chưa thử trên máy hay trong Unity.
- File: `docs/select-move/art.md`
- Role sau cần:
  - **`unity-developer`:** thêm đường viền ngoài vào dữ liệu phần nhìn thấy đang định làm sớm. Thay khung cam trong `Sticker.prefab`. Đưa các giá trị ở mục 1.2 và 1.3 ra Inspector.
  - **`qa-tester`:** dùng mục 4 và mục 5. Thử AC-16 với cả sticker khác loại và sticker cùng mẫu trùng khít.
  - **Art, lần sửa `docs/drag-sticker/art.md` tiếp theo:** thêm `#1B6480` vào bảng màu mục 1.4, ghi rõ chỉ dành cho dấu hiệu chọn.
  - **License:** phần này không tạo ảnh AI. Sticker thật của `drag-sticker` vẫn phải kiểm tra license thương mại của công cụ tạo ảnh trước khi dùng.
- Câu hỏi còn mở: không có.
