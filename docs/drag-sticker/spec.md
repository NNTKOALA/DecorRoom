# Spec: Kéo sticker từ khay vào phòng (`drag-sticker`)

## 1. Trạng thái

**Approved.** Người dùng duyệt ngày 2026-12-28, cùng các đề xuất P-01 đến P-09 (theo phiên chính báo lại). P-11 đến P-13 phát sinh sau lần duyệt này và chưa được chốt.

Nguồn: `docs/drag-sticker/flow.md` (Q-01 đến Q-14 người dùng chốt ngày 2026-12-28), `docs/game-design.md` (Approved, viết tắt GD).

Mã `T-`, `E-`, `Q-`, `R-` nằm trong flow. Mã `D-` nằm trong GD. Mã `P-` là quyết định hoặc câu hỏi ở mục 6.

## 2. Mục tiêu

Người chơi lấy sticker từ khay vào phòng bằng hai cách:

- **Chạm nhanh:** sticker vào giữa phần phòng đang nhìn thấy.
- **Giữ rồi kéo:** sticker nằm đúng chỗ người chơi thả.

Vuốt trên khay vẫn là cuộn. Thao tác bị hủy không làm phòng thay đổi.

**Phạm vi:** từ lúc chạm vào một sticker trong khay đến lúc sticker nằm trong phòng hoặc thao tác bị hủy.

## 3. Hành vi

### 3.1. Thuật ngữ

| Từ | Nghĩa |
|---|---|
| Thời gian giữ | Thời gian nhấn yên trên sticker để nó bật lên (tham số ở mục 3.6) |
| Ngưỡng | Quãng di chuyển tối đa vẫn coi là đứng yên. Đúng bằng ngưỡng là chưa vượt |
| Sticker dùng được | Không khóa và ảnh đã tải xong |
| Bật lên | Sticker tách khỏi khay và nổi phía trên ngón tay, chưa được kéo |
| Kéo | Ngón tay vượt ngưỡng sau khi sticker đã bật lên |
| Tâm sticker | Tâm của sticker đang hiện, không phải vị trí ngón tay |
| Chân sticker | Điểm giữa mép dưới của sticker |
| Nằm trên hình sticker khác | Nằm trên phần nhìn thấy của hình, không tính phần trong suốt (P-09) |
| Gián đoạn | Chuyển app, cuộc gọi chiếm màn hình, khóa màn hình, phím hoặc cử chỉ Back, hệ thống hủy cảm ứng |

### 3.2. Phân biệt chạm, cuộn và kéo (Q-02)

| Người chơi làm gì trên sticker | Dùng được | Khóa, ảnh đã tải xong | Ảnh đang tải hoặc lỗi, kể cả sticker khóa (P-07) |
|---|---|---|---|
| Nhấc tay trước thời gian giữ, chưa vượt ngưỡng | Đặt vào giữa phần phòng đang nhìn thấy | Mở popup hỏi xem quảng cáo | Không đặt. Ảnh lỗi thì tải lại |
| Vượt ngưỡng trước thời gian giữ, hướng bất kỳ | Cuộn khay | Cuộn khay | Cuộn khay |
| Giữ đủ thời gian khi chưa vượt ngưỡng | Sticker bật lên | Không bật lên. Nhấc tay thì mở popup | Không bật lên. Nhấc tay thì xử lý như hàng đầu |

Đã thành cuộn thì không chuyển thành lấy sticker, và ngược lại, cho đến khi nhấc tay.

Bảng trên áp dụng khi khay đứng yên. Nếu khay còn đang trôi thì lần chạm đó chỉ dừng khay, muốn lấy sticker phải chạm lại (P-01).

### 3.3. Kéo và thả

- Tâm sticker quyết định kết quả thả. Trong khay thì hủy. Ở phòng, ở nền trời hoặc đúng ranh giới khay thì giữ.
- Sticker mờ đi khi thả sẽ hủy, nhưng chỉ sau khi tâm sticker đã rời khay ít nhất một lần.
- Sticker đã bật lên nhưng chưa kéo mà nhấc tay thì hủy, về khay.
- Đặt xong thì sticker mới được chọn. Hủy thì giữ lựa chọn cũ.
- Mỗi sticker dùng lại được không giới hạn (D-03).

### 3.4. Thứ tự trước/sau khi vừa đặt

Trong lúc kéo, sticker hiện trên mọi sticker khác. Khi thả mới tính thứ tự, theo độ ưu tiên từ cao xuống thấp:

1. **R-2:** chân sticker vừa thả nằm trên hình sticker khác thì sticker vừa thả nằm trước, kể cả thảm và tranh.
2. **R-3:** đồ treo tường và đồ nằm phẳng nằm sau đồ đứng.
3. **R-1:** mép dưới thấp hơn thì nằm trước. Bằng nhau thì sticker đặt sau nằm trước.

Đặt sticker mới chỉ chèn nó vào, thứ tự giữa các sticker cũ giữ nguyên (P-08).

Để dùng R-3, mỗi loại đồ (kind) cần được phân vào một nhóm: đồ đứng, đồ nằm phẳng hoặc đồ treo tường.

### 3.5. Ranh giới với tính năng khác

| Tính năng | Phần không thuộc spec này |
|---|---|
| `sticker-tray` | Cách khay cuộn, trôi và dừng. Cung cấp trạng thái của từng sticker |
| `rewarded-unlock` | Nội dung popup, chiếu quảng cáo, mở gói, thông báo lỗi. Trả về đã mở hoặc không mở |
| `select-move` | Di chuyển sticker đã đặt và thứ tự sau khi di chuyển, kéo xuống khay để xóa |
| `edit-sticker` | Nút đổi lớp |
| `undo` | Hoàn tác. Đặt sticker là một thay đổi của phòng, hủy thì không |
| `save-room` | Lưu phòng. Sticker đang kéo chưa thuộc về phòng |
| `zoom-pan` | Zoom và pan. Cung cấp phần phòng đang nhìn thấy |
| `hold-hint` | Hướng dẫn "nhấn giữ để kéo" cho người chơi lần đầu. Việc riêng, làm ngay sau tính năng này (P-02) |

### 3.6. Tham số chỉnh được

Mọi giá trị **chốt khi thử máy thật**. Cột gợi ý chỉ để dev có điểm bắt đầu, không phải yêu cầu và QA không dùng để đánh giá đạt hay không đạt.

| Tham số | Ý nghĩa | Giá trị | Gợi ý để thử |
|---|---|---|---|
| Thời gian giữ | Nhấn yên bao lâu thì sticker bật lên | Chốt khi thử máy thật | 250 ms |
| Ngưỡng di chuyển | Dùng cho cả trước và sau khi bật lên | Chốt khi thử máy thật | 10 dp |
| Khoảng nổi | Từ điểm chạm đến mép dưới sticker | Chốt khi thử máy thật | 24 dp |
| Độ lệch khi trùng chỗ | Khoảng dời của sticker chạm nhanh khi trùng khít | Chốt khi thử máy thật | 16 dp |
| Độ mờ khi sắp hủy | Độ đậm còn lại của sticker | Chốt khi thử máy thật | 50% |

## 4. Acceptance criteria

Các AC mặc định khay đang đứng yên, trừ AC-71 đến AC-73. Số AC từ AC-71 được thêm sau nên không liền mạch trong từng nhóm.

### Chạm, cuộn, giữ

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-01 | Chạm sticker dùng được rồi nhấc tay trước thời gian giữ và chưa vượt ngưỡng: phòng có thêm đúng một sticker đó | T-01, T-03, Q-02 |
| AC-02 | Vuốt ngang vượt ngưỡng trước thời gian giữ, bắt đầu từ sticker bất kỳ (dùng được, khóa, đang tải, lỗi): khay cuộn | T-06, Q-02, Q-08 |
| AC-03 | Vuốt lên, xuống hoặc chéo vượt ngưỡng trước thời gian giữ: không sticker nào bật lên | T-08, E-24, Q-02 |
| AC-04 | Đã thành cuộn, sau đó dừng tay lâu hơn thời gian giữ mà chưa nhấc: sticker không bật lên | T-12, Q-02 |
| AC-05 | Kết thúc cuộn do nhấc tay hoặc gián đoạn: phòng không đổi | T-13, Q-02 |
| AC-06 | Bắt đầu cuộn từ một sticker khóa rồi nhấc tay: không mở popup | T-13, Q-09 |
| AC-07 | Giữ sticker dùng được đủ thời gian giữ khi chưa vượt ngưỡng: sticker bật lên ngay, không cần nhấc tay | T-07, Q-02 |
| AC-08 | Sticker đã bật lên, kéo theo hướng bất kỳ kể cả ngang: khay không cuộn | T-27, Q-02 |
| AC-71 | Chạm vào sticker khi khay còn đang trôi: khay dừng | T-02, Q-15, P-01 |
| AC-72 | Nhấc tay sau lần chạm làm dừng khay: không tính là chạm sticker (không đặt sticker, không mở popup) | T-02, Q-15, P-01 |
| AC-73 | Giữ yên lần chạm làm dừng khay lâu hơn thời gian giữ: sticker không bật lên | T-02, Q-15, P-01 |
| AC-74 | Sau khi khay đã dừng và đã nhấc tay, chạm nhanh lại vào sticker dùng được: sticker được đặt vào phòng | T-02, T-03, P-01 |

### Chạm nhanh

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-09 | Phòng không zoom, chỗ giữa không có sticker trùng khít: sticker chạm nhanh có tâm ở giữa phòng | T-03, Q-06 |
| AC-10 | Phòng đang zoom, chỗ giữa không có sticker trùng khít: sticker chạm nhanh có tâm ở giữa phần phòng đang nhìn thấy | T-03, E-17, Q-06 |
| AC-11 | Vị trí đặt của chạm nhanh trùng khít một sticker bất kỳ đã có trong phòng: sticker mới lệch đi theo tham số độ lệch | E-07, Q-06, P-06 |
| AC-75 | Chạm nhanh từ ba lần trở lên vào cùng một sticker: không có hai sticker nào trùng khít nhau | E-07, P-06 |
| AC-12 | Chạm nhanh hoàn tất N lần liên tiếp vào sticker dùng được: phòng có thêm đúng N sticker | E-07, D-03 |
| AC-13 | Cùng một sticker, chạm nhanh ở hai mức zoom khác nhau: hai bản có kích thước bằng nhau so với phòng | Q-06 |

### Kéo và đặt

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-14 | Khi bật lên, sticker hiện phía trên ngón tay theo tham số khoảng nổi | T-07, GD mục 3 |
| AC-15 | Sau khi vượt ngưỡng kể từ lúc bật lên, sticker đi theo ngón tay đến khi nhấc tay | T-14, T-27 |
| AC-16 | Trong lúc kéo, sticker hiện trước mọi sticker khác trong phòng | Q-03 |
| AC-17 | Kéo ngón tay ra mép hoặc ngoài màn hình: tâm sticker vẫn nằm trong màn hình | E-12, Q-11 |
| AC-18 | Nhấc tay khi tâm sticker ở trong phòng: sticker nằm đúng chỗ đang hiện, không nhảy về dưới ngón tay | T-17, Q-01 |
| AC-19 | Nhấc tay khi tâm sticker ở nền trời: sticker được giữ ở đó | T-18, E-02, D-02 |
| AC-20 | Đã kéo, nhấc tay khi ngón tay còn trên khay nhưng tâm sticker ngoài khay: sticker được đặt | E-01, Q-01 |
| AC-21 | Đã kéo, nhấc tay khi tâm sticker đúng ranh giới khay: sticker được đặt | E-03, Q-01 |
| AC-22 | Nhấc tay khi sticker ở trên một nút trong vùng phòng: sticker được đặt | E-13, Q-12 |
| AC-23 | Sticker đặt ở chỗ có nút: sticker hiện dưới nút | E-13, Q-12 |
| AC-24 | Nhấc tay trên một nút khi đang kéo: nút không kích hoạt | E-13, Q-12 |
| AC-25 | Kéo thả khi phòng đang zoom: mức zoom và vị trí khung nhìn không đổi | E-16, Q-06 |

### Hủy

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-26 | Đã kéo, nhấc tay khi tâm sticker trong khay: phòng không có thêm sticker | T-19, T-23, D-02 |
| AC-27 | Tâm sticker đã rời khay rồi vào lại khay: sticker mờ đi | T-15, Q-10 |
| AC-28 | Sticker đang mờ, tâm ra khỏi khay: sticker hết mờ | T-16, Q-10 |
| AC-29 | Đang kéo nhưng tâm sticker chưa từng rời khay: sticker không mờ | T-27, Q-10 |
| AC-30 | Sticker đã bật lên, nhấc tay khi chưa vượt ngưỡng kể từ lúc bật lên: phòng không có thêm sticker | T-26, E-23, Q-14, P-03 |
| AC-31 | Như AC-30 nhưng tâm sticker nổi đã ở ngoài khay: phòng vẫn không có thêm sticker | T-26, E-23, Q-14, P-04 |
| AC-32 | Sticker đã bật lên nhưng chưa kéo: sticker không mờ | T-26, E-23, Q-10 |
| AC-33 | Sau khi hủy, sticker đang được chọn trước đó vẫn được chọn | T-23, Q-07 |
| AC-34 | Sau khi hủy, thứ tự trước/sau của các sticker trong phòng không đổi | T-23 |

### Sau khi đặt

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-35 | Đặt xong bằng chạm nhanh hoặc kéo: sticker vừa đặt là sticker duy nhất đang được chọn | T-22, Q-07 |
| AC-36 | Đặt xong: sticker đó vẫn còn trong khay và lấy tiếp được | T-22, D-03 |

### Thứ tự trước/sau

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-37 | Hai đồ đứng, chân sticker vừa thả không nằm trên hình sticker kia: sticker có mép dưới thấp hơn nằm trước | T-22, R-1, D-09 |
| AC-38 | Như AC-37 nhưng hai mép dưới bằng nhau: sticker đặt sau nằm trước | R-1 |
| AC-39 | Thả đồ đứng có chân nằm trên hình sticker khác và mép dưới cao hơn, như cốc trên sofa: sticker vừa thả nằm trước | E-18, E-20, R-2 |
| AC-40 | Thả thảm hoặc đồ treo tường có chân nằm trên hình một đồ đứng: vật vừa thả nằm trước | E-21, R-2, Q-13 |
| AC-41 | Một đồ treo tường hoặc nằm phẳng và một đồ đứng, chân sticker vừa thả không nằm trên hình sticker kia: đồ đứng nằm trước dù mép dưới cao hơn | R-3 |
| AC-42 | Thả cốc tạo thành vòng (cốc trước sofa theo R-2, sofa trước ghế và ghế trước cốc theo R-1): thứ tự từ trước ra sau là cốc, sofa, ghế | E-22, R-2, Q-13 |
| AC-43 | Thả sticker có chân trên hình sticker A và không tạo vòng: thứ tự của nó với các sticker còn lại vẫn theo R-3 rồi R-1, không bị ép nằm ngay trước A | Mục 2.1 của flow, P-05 |
| AC-77 | Đặt sticker mới: thứ tự trước/sau giữa các sticker đã có trong phòng không đổi | T-22, P-08 |
| AC-78 | Thả thảm có chân nằm trong khung chữ nhật của một đồ đứng nhưng trên phần trong suốt: đồ đứng nằm trước (R-2 không áp dụng) | R-2, R-3, P-09 |

### Sticker khóa

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-44 | Nhấn sticker khóa có ảnh đã tải xong, bao lâu cũng được, nhấc tay khi chưa vượt ngưỡng: mở popup hỏi xem quảng cáo | T-04, Q-09, P-07 |
| AC-45 | Giữ sticker khóa đủ thời gian giữ rồi kéo: sticker không bật lên | T-09, Q-02 |
| AC-46 | Giữ sticker khóa có ảnh đã tải xong đủ thời gian giữ, kéo, rồi nhấc tay: mở popup hỏi xem quảng cáo | T-09, Q-09, P-07 |
| AC-76 | Nhấc tay trên sticker khóa có ảnh đang tải: không mở popup | T-05, T-10, P-07 |
| AC-47 | Người chơi chưa đồng ý trong popup: quảng cáo không chiếu | T-04, Q-09, GD mục 5 |
| AC-48 | Chạm liên tục vào sticker khóa có ảnh đã tải xong: chỉ một popup được mở | E-08, Q-09 |
| AC-49 | Popup đã mở và `rewarded-unlock` chưa trả kết quả: chạm vào khay không có tác dụng | E-08, Q-09 |
| AC-50 | `rewarded-unlock` báo đã mở khóa: sticker vừa chạm được đặt vào phòng theo cách của chạm nhanh | T-24, Q-06, GD mục 5 |
| AC-51 | Người chơi từ chối trong popup: phòng không đổi | T-25, Q-09 |
| AC-52 | `rewarded-unlock` báo lỗi hoặc không được thưởng: phòng không đổi | T-25, GD mục 5 |

### Ảnh chưa dùng được

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-53 | Ảnh đang tải: ô sticker trong khay báo đang tải | Q-08 |
| AC-54 | Ảnh tải lỗi: ô sticker trong khay báo lỗi | Q-08 |
| AC-55 | Chạm rồi nhấc tay trên sticker có ảnh đang tải hoặc lỗi: phòng không có thêm sticker | T-05, E-14, E-15 |
| AC-56 | Giữ sticker có ảnh đang tải hoặc lỗi đủ thời gian giữ rồi kéo: sticker không bật lên | T-10, Q-08 |
| AC-57 | Nhấc tay trên sticker có ảnh lỗi, không phải cuộn: ảnh được tải lại | T-05, T-10, E-15 |
| AC-58 | Chạm sticker có ảnh lỗi: không mở popup | E-15, Q-08 |
| AC-59 | Ảnh tải xong trong lúc ngón tay đang nhấn: sticker không tự bật lên | E-14, Q-08 |
| AC-60 | Một sticker có ảnh lỗi: các sticker dùng được khác vẫn lấy được | E-15 |

### Nhiều ngón tay

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-61 | Ngón thứ hai chạm hoặc kéo khi đang kéo sticker: sticker vẫn đi theo ngón đầu | T-21, E-04, Q-04 |
| AC-62 | Ngón thứ hai tạo thành pinch khi đang thao tác từ khay: phòng không zoom và không sticker nào đổi kích thước | T-21, E-04, Q-04 |
| AC-63 | Nhấc ngón đầu khi ngón thứ hai còn trên màn hình: thao tác kết thúc ngay theo ngón đầu | E-05, Q-04 |
| AC-64 | Sau AC-63, di chuyển ngón thứ hai: không sticker nào đi theo | E-05, Q-04 |
| AC-65 | Chạm vào khay khi ngón khác đang thao tác trong phòng: chạm ở khay không có tác dụng | E-06, Q-04 |

### Gián đoạn

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-66 | Gián đoạn khi đang nhấn mà sticker chưa bật lên: không tính là chạm (không đặt sticker, không mở popup) | T-11, Q-05 |
| AC-67 | Gián đoạn khi sticker đã bật lên hoặc đang kéo: phòng không có thêm sticker | T-20, E-09, Q-05 |
| AC-68 | Quay lại game sau AC-67: không còn sticker lơ lửng trên màn hình | E-09, Q-05 |
| AC-69 | Thông báo hiện lên khi đang kéo nhưng game vẫn nhận cảm ứng: sticker tiếp tục đi theo tay | E-10, Q-05 |
| AC-70 | Gián đoạn ngay sau khi đã thả: khi quay lại game đang chạy, sticker vừa đặt vẫn trong phòng | E-11, Q-05 |

## 5. Edge case

| Mã flow | Tình huống | AC hoặc nơi xử lý |
|---|---|---|
| E-01 | Đang kéo, ngón tay trên khay nhưng tâm sticker ngoài khay | AC-20 |
| E-02 | Ngón tay trong phòng, sticker ở nền trời | AC-19 |
| E-03 | Tâm sticker đúng ranh giới khay | AC-21 |
| E-04 | Ngón thứ hai chạm, kéo hoặc pinch khi đang kéo | AC-61, AC-62 |
| E-05 | Nhấc ngón đầu khi ngón hai còn trên màn hình | AC-63, AC-64 |
| E-06 | Chạm khay khi ngón khác thao tác trong phòng | AC-65 |
| E-07 | Chạm liên tục vào sticker dùng được | AC-11, AC-12, AC-75 |
| E-08 | Chạm liên tục vào sticker khóa | AC-48, AC-49 |
| E-09 | Gián đoạn khi đang thao tác | AC-66, AC-67, AC-68 |
| E-10 | Thông báo hiện nhưng game vẫn nhận cảm ứng | AC-69 |
| E-11 | Gián đoạn ngay sau khi thả | AC-70. Còn sau khi app bị đóng hẳn thuộc `save-room` |
| E-12 | Kéo ra mép hoặc ngoài màn hình | AC-17. Nhấc tay thì xét theo tâm sticker: AC-18, AC-19, AC-26 |
| E-13 | Thả lên nút | AC-22, AC-23, AC-24 |
| E-14 | Ảnh chưa tải xong | AC-02, AC-55, AC-56, AC-59, AC-76 |
| E-15 | Ảnh tải lỗi | AC-55, AC-57, AC-58, AC-60 |
| E-16 | Kéo thả khi đang zoom | AC-18, AC-25 |
| E-17 | Chạm nhanh khi đang zoom | AC-10 |
| E-18 | Thả chồng lên sticker khác | Vẫn đặt, thứ tự theo AC-37 đến AC-43, AC-77, AC-78 |
| E-19 | Phòng có rất nhiều sticker | Không chặn, chờ D-04 (P-10) |
| E-20 | Cốc trên sofa | AC-39 |
| E-21 | Thảm hoặc tranh thả lên đồ đứng | AC-40. Chỉnh lại thuộc `edit-sticker` |
| E-22 | Ba sticker tạo thành vòng | AC-42 |
| E-23 | Bật lên rồi nhấc tay ngay | AC-30, AC-31, AC-32 |
| E-24 | Vuốt nhanh từ khay lên phòng | AC-03 |

**Bao phủ bảng chuyển trạng thái:** T-01 đến T-27 đều được dẫn trong cột Căn cứ ở mục 4. T-02 do AC-71 đến AC-74 bao phủ.

## 6. Điểm cần quyết định

### 6.1. Đã chốt (người dùng, 2026-12-28)

| ID | Quyết định | AC |
|---|---|---|
| P-01 (Q-15) | Chạm vào sticker khi khay còn đang trôi: chỉ dừng khay, không lấy sticker. Muốn lấy thì chạm lại | AC-71 đến AC-74 |
| P-02 | Có hướng dẫn "nhấn giữ để kéo" cho người chơi lần đầu, làm thành việc riêng `hold-hint` ngay sau tính năng này | Không có ở đây |
| P-03 | "Không kéo" ở Q-14 là chưa vượt ngưỡng kể từ lúc sticker bật lên | AC-30 |
| P-04 | Chưa kéo mà nhấc tay thì luôn hủy, dù tâm sticker nổi đã ở ngoài khay | AC-31 |
| P-05 | "Xếp ngay trước" chỉ dùng khi ba sticker tạo thành vòng | AC-43 |
| P-06 | Chạm nhanh trùng chỗ thì lệch tiếp đến khi không trùng khít sticker nào | AC-11, AC-75 |
| P-07 | Sticker vừa khóa vừa chưa có ảnh: chưa mở popup đến khi ảnh dùng được | AC-44, AC-46, AC-48, AC-58, AC-76 |
| P-08 | Đặt sticker mới chỉ chèn nó vào, giữ nguyên thứ tự giữa các sticker cũ | AC-77 |
| P-09 | "Nằm trên hình sticker khác" (R-2) tính theo phần nhìn thấy của hình | AC-39, AC-40, AC-78 |

### 6.2. Còn mở

P-11 đến P-13 phát sinh khi ghép các quyết định trên. Đề xuất chưa được chốt.

| ID | Câu hỏi | Đề xuất | Chặn gì |
|---|---|---|---|
| P-10 (D-04) | Tối đa bao nhiêu sticker mỗi phòng? | Chờ đo hiệu năng trên máy thật. Nếu có giới hạn thì flow cần thêm nhánh "phòng đã đầy" | Không chặn |
| P-11 | "Trùng khít" với sticker khác loại, khác kích thước nghĩa là gì? | Hai tâm trùng nhau, không xét loại hay kích thước | Phần lệch khi chạm nhanh |
| P-12 | Chạm nhanh nhiều lần thì sticker có thể lệch dần ra ngoài phần phòng đang nhìn thấy. Xử lý thế nào? | Tâm sticker luôn nằm trong phần phòng đang nhìn thấy, đến mép thì lệch theo hướng khác | Phần lệch khi chạm nhanh |
| P-13 | P-08 giữ thứ tự cũ, nên sticker mới có thể không có vị trí thỏa hết quy tắc. Ví dụ: cốc đã nằm trước sofa, nay thả ghế có mép dưới cao hơn sofa nhưng thấp hơn cốc. R-1 muốn ghế sau sofa và trước cốc. Flow chỉ nói vòng có R-2 của sticker vừa thả | Giữ thứ tự cũ. Thỏa R-2 của sticker mới trước, sau đó xếp nó sau mọi sticker cần nằm trước nó. Ví dụ trên ra cốc, sofa, ghế, giống AC-42 | Phần tính thứ tự trước/sau |

## BÀN GIAO
- Đã làm: Spec Approved gồm 78 AC, không bỏ số nào. Ghi các quyết định P-01 đến P-09, thêm AC-71 đến AC-78, sửa AC-09, AC-10, AC-11, AC-44, AC-46, AC-48, bỏ dấu chờ xác nhận ở AC-30, AC-31, AC-43.
- File: `docs/drag-sticker/spec.md`
- Role sau cần: `art-director` cần xác định nhóm của từng loại đồ (mục 3.4) và dấu hiệu đang tải, lỗi, khóa trên ô sticker. `unity-developer` cần để 5 tham số ở mục 3.6 chỉnh được mà không phải sửa code, và cần câu trả lời cho P-11 đến P-13 trước khi làm phần tương ứng. `game-flow` cần bổ sung P-13 vào flow khi đã chốt.
- Câu hỏi còn mở: P-10 (không chặn), P-11, P-12, P-13.
