# Spec: Chọn và di chuyển sticker trong phòng (`select-move`)

## 1. Trạng thái

**Approved.** Người dùng duyệt ngày 2026-12-30 (theo phiên chính báo lại). Bản cập nhật theo SP-01, SP-02, SP-03 và SM-11 được người dùng duyệt ngày 2026-12-31 (theo phiên chính báo lại). SP-02 thay SM-06 và SM-07. Còn mở, không chặn: SM-09, xem mục 6.2.

Nguồn: `docs/select-move/flow.md` (Approved 2026-12-30), `docs/game-design.md` (GD), `docs/drag-sticker/spec.md` và `flow.md` (Approved), `docs/drag-sticker/dev.md` (hiện trạng code).

Mã `T-`, `E-`, `N-`, `SM-`, `SP-` nằm trong flow của tính năng này. Mã `D-` nằm trong GD. Mã `Q-`, `P-`, `R-` là của `drag-sticker`. AC của `drag-sticker` luôn được ghi kèm tên tính năng.

## 2. Mục tiêu

Người chơi sắp xếp lại các sticker đã đặt trong phòng:

- **Chạm** để chọn. Chạm lại chỗ chồng nhau để chọn sticker bên dưới. Chạm chỗ trống để bỏ chọn.
- **Kéo** để di chuyển, không cần chọn trước hay giữ.
- **Kéo xuống khay** để xóa.

Thao tác bị gián đoạn không làm phòng thay đổi.

**Phạm vi:** chọn, bỏ chọn, di chuyển và kéo xuống khay để xóa sticker đã ở trong phòng.

## 3. Hành vi

### 3.1. Thuật ngữ

Các từ **ngưỡng, tâm sticker, ranh giới khay, gián đoạn** dùng đúng nghĩa ở mục 3.1 của `docs/drag-sticker/spec.md`. "Trong khay" nghĩa là tâm sticker thấp hơn ranh giới khay.

| Từ | Nghĩa |
|---|---|
| Phần nhìn thấy | Phần không trong suốt của hình, tính cả viền trắng, không tính bóng. Phần bị sticker khác che vẫn được tính |
| Trúng thẳng | Điểm chạm nằm trên phần nhìn thấy của sticker |
| Trượt sát bên | Không trúng thẳng, nhưng khoảng cách từ điểm chạm đến phần nhìn thấy của sticker không quá khoảng cho phép (tham số ở mục 3.7) |
| Sticker tại điểm chạm | Có sticker bị trúng thẳng: gồm mọi sticker bị trúng thẳng, xếp từ trước ra sau, bỏ qua mọi sticker trượt sát bên. Không có: chỉ gồm một sticker trượt sát bên gần ngón tay nhất. Nhiều sticker cùng gần nhất thì lấy cái nằm trước, kể cả khi cái kia đang được chọn (SM-08, SM-10, SM-11) |
| Nằm trên cùng | Ở trước mọi sticker khác trong phòng |
| Chỗ trống | Điểm trong phòng hoặc nền trời không có sticker nào tại điểm chạm. Khay và nút không phải chỗ trống |
| Chạm | Nhấn rồi nhấc tay khi chưa vượt ngưỡng, dù nhấn bao lâu (N-01) |
| Kéo | Ngón tay đã vượt ngưỡng theo hướng bất kỳ. Đã thành kéo thì không quay lại thành chạm |

Sticker tại điểm chạm được xác định theo điểm nhấn đầu tiên, không theo điểm nhấc tay (T-01).

### 3.2. Chọn và bỏ chọn

Mỗi lúc có tối đa một sticker được chọn. Lựa chọn đổi khi nhấc tay, không đổi lúc vừa nhấn (N-02).

| Người chơi chạm vào | Kết quả |
|---|---|
| Sticker, trong khi sticker đang chọn không nằm tại điểm chạm hoặc chưa chọn gì | Chọn sticker trên cùng tại điểm chạm |
| Chỗ có sticker đang chọn, bên dưới nó còn sticker khác | Chọn sticker ngay bên dưới |
| Chỗ có sticker đang chọn, nó ở dưới cùng và bên trên có sticker khác | Quay lại chọn sticker trên cùng |
| Chỗ chỉ có sticker đang chọn | Vẫn chọn sticker đó |
| Chỗ trống | Bỏ chọn |

- Chọn hoặc bỏ chọn không đổi vị trí và thứ tự của sticker nào. Sticker đang chọn bị che vẫn phải nhận ra được (N-07).
- Kéo từ chỗ trống không có tác dụng, dành cho pan ở `zoom-pan` (N-03).
- Dấu hiệu chọn thật thay cho khung cam tạm hiện có. Hình thức thuộc `art.md`.

### 3.3. Kéo và thả

- **Sticker nào đi theo tay:** sticker đang chọn nếu nó nằm tại điểm chạm, kể cả khi nằm dưới sticker khác (SM-03). Nếu không thì là sticker trên cùng tại điểm chạm, và nó được chọn ngay khi vượt ngưỡng (SM-01).
- Sticker đi tự do theo tay, không bám vào đâu và không nổi lên trên ngón tay (SM-04). Trong lúc kéo, nó hiện trên mọi sticker khác.
- **Ngón tay luôn ở đúng điểm đã nhấn đầu tiên so với sticker** (SP-01). Vì vậy lúc vừa vượt ngưỡng, sticker nhích một quãng nhỏ để bắt kịp ngón tay. Đưa tay về điểm nhấn thì sticker về đúng chỗ cũ.
- Thả tay mới tính là đặt vào phòng. Trong lúc kéo, vị trí và thứ tự chính thức vẫn như cũ (SP-01).
- Sticker nằm trên không đi theo khi kéo sticker bên dưới (GD mục 3).
- **Tâm sticker quyết định kết quả thả** (Q-01). Trong khay thì xóa. Ở phòng, nền trời hoặc đúng ranh giới khay thì giữ đúng chỗ đang hiện.
- Sticker mờ đi khi tâm ở trong khay để báo thả sẽ xóa (SM-05). Độ mờ dùng chung với lúc sắp hủy ở `drag-sticker` (SP-03).
- Di chuyển xong thì sticker đó được chọn và nằm trên cùng (mục 3.5). Xóa xong thì không còn sticker nào được chọn.

### 3.4. Nhiều ngón tay và gián đoạn

- Chỉ ngón đầu tiên có tác dụng, tính chung cho khay và phòng (N-06).
- Gián đoạn trước khi thả: vị trí, thứ tự và lựa chọn trở lại như trước thao tác (N-05).
- Gián đoạn sau khi thả: kết quả được giữ.

### 3.5. Thứ tự trước/sau sau khi di chuyển

Theo SP-02 và D-09:

- Thả vào phòng hoặc nền trời thì sticker vừa kéo luôn nằm trên cùng, không xét vị trí hay loại đồ. Thứ tự giữa các sticker còn lại giữ nguyên.
- Thả đúng vị trí cũ vẫn là một lần thả, nên sticker vẫn lên trên cùng (E-12).
- Bị gián đoạn thì chưa phải là thả, sticker về đúng thứ tự trước khi kéo (N-05).
- R-1, R-2, R-3 và P-13 của `drag-sticker` không dùng khi di chuyển, chỉ dùng khi đặt sticker từ khay.
- Đặt sticker mới từ khay sau đó thì theo mục 3.4 của `docs/drag-sticker/spec.md`. Sticker đã kéo lên trên cùng không được giữ chỗ trên cùng trước sticker mới (E-18).

Hệ quả đã được người dùng chấp nhận: kéo sofa thì sofa che cốc, kéo thảm thì thảm che đồ trên nó. Không tính là lỗi.

### 3.6. Ranh giới với tính năng khác

| Tính năng | Phần không thuộc spec này |
|---|---|
| `drag-sticker` | Lấy sticker từ khay và thứ tự khi vừa đặt (R-1 đến R-3, P-13), kể cả khi thứ tự trong phòng đã bị việc di chuyển làm đổi |
| `transform-sticker` | Resize, mirror. Cách ngón thứ hai trở thành pinch |
| `edit-sticker` | Nút đổi lớp, đổi mẫu, nút xóa. Di chuyển sticker đã đổi lớp bằng tay thì nó vẫn lên trên cùng (SP-02) |
| `undo` | Hoàn tác. Một lần di chuyển hoặc xóa là một thay đổi. Hoàn tác di chuyển phải trả lại cả vị trí lẫn thứ tự. Thả đúng vị trí cũ là một thay đổi nếu thứ tự đổi, không phải thay đổi nếu sticker vốn đã ở trên cùng. Chọn, bỏ chọn và hủy không phải thay đổi |
| `save-room` | Lưu phòng, gồm cả thứ tự. Trong lúc kéo, vị trí và thứ tự chính thức vẫn như cũ |
| `zoom-pan` | Zoom, pan, và câu hỏi SM-09 |
| `rewarded-unlock` | Popup |

### 3.7. Tham số chỉnh được

Mọi giá trị **chốt khi thử trên máy thật**. QA không dùng giá trị khởi đầu để đánh giá đạt hay không đạt.

| Tham số | Ý nghĩa | Ghi chú |
|---|---|---|
| Khoảng cho phép khi chạm trượt | Khoảng cách xa nhất từ điểm chạm đến phần nhìn thấy mà vẫn tính là chạm sticker | Tham số mới. Đo trên màn hình theo dp như các tham số của `drag-sticker`. Flow không có trị số gợi ý, `unity-developer` đề xuất giá trị khởi đầu trong kế hoạch code |
| Ngưỡng di chuyển | Ranh giới giữa chạm và kéo | Dùng chung một giá trị với khay (N-01), mục 3.6 của `docs/drag-sticker/spec.md`. Không tạo tham số thứ hai |
| Độ mờ khi sắp xóa | Độ đậm còn lại khi tâm sticker trong khay | Dùng chung tham số "Độ mờ khi sắp hủy" ở mục 3.6 của `docs/drag-sticker/spec.md` (SP-03). Không tạo tham số thứ hai |

## 4. Acceptance criteria

**Áp dụng lúc nào:**

| AC | Kiểm tra khi |
|---|---|
| Mọi AC không ghi ở các dòng dưới | Xong `select-move`, và vẫn đúng về sau |
| Các AC của `drag-sticker` dùng cho E-18 (mục 5) | Sau đợt 3 của `drag-sticker` |
| AC-69 | Sau đợt 5 của `drag-sticker`, khi khay và phòng dùng chung quy tắc ngón đầu tiên |
| AC-63 | Khi có popup của `rewarded-unlock` |
| AC-49, AC-50 | Giả lập zoom bằng cách đổi camera, thử lại khi có `zoom-pan` |

Các AC về trượt sát bên mặc định có đúng một sticker gần nhất, trừ AC-103 và AC-104.

Các số từ AC-98 được thêm sau nên không liền mạch trong từng nhóm. AC-88 đến AC-91 và AC-93 đến AC-97 đã bỏ theo SP-02, không dùng lại các số này.

### Chọn

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-01 | Chưa chọn gì, chạm một sticker không chồng với sticker khác: sticker đó được chọn | T-01, T-03 |
| AC-02 | Đang chọn sticker A, chạm sticker B ở chỗ không có A: B là sticker duy nhất được chọn | T-03 |
| AC-03 | Đang nhấn sticker, chưa vượt ngưỡng và chưa nhấc tay: lựa chọn chưa đổi | T-01, N-02 |
| AC-04 | Nhấn yên trên sticker lâu hơn thời gian giữ của khay rồi nhấc tay: kết quả chọn giống như khi chạm nhanh | N-01 |
| AC-05 | Chạm chỗ nhiều sticker chồng nhau, sticker đang chọn không nằm ở đó: chọn sticker trên cùng | T-03 |
| AC-06 | Chạm chỗ có sticker đang chọn và còn sticker bên dưới nó: chọn sticker ngay bên dưới | T-04, SM-02 |
| AC-07 | Chạm chỗ có sticker đang chọn nằm dưới cùng, bên trên có sticker khác: chọn sticker trên cùng | T-05, SM-02 |
| AC-08 | Chạm chỗ chỉ có sticker đang chọn: sticker đó vẫn được chọn | T-06, SM-02 |
| AC-09 | Chưa chọn gì, chạm bốn lần vào cùng một chỗ có ba sticker chồng nhau: lần lượt chọn trên cùng, giữa, dưới cùng, trên cùng | T-03, T-04, T-05 |
| AC-10 | Vừa đặt cốc chồng lên sofa, chạm lại cốc ở chỗ có sofa bên dưới: sofa được chọn | E-01, Q-07 |
| AC-11 | Hai sticker trùng khít nhau, một cái đang được chọn, chạm trúng thẳng cả hai: cái còn lại được chọn | E-15 |
| AC-12 | Chọn hoặc bỏ chọn: vị trí của mọi sticker không đổi | Flow mục 2 |
| AC-13 | Chọn hoặc bỏ chọn, kể cả chọn sticker bên dưới: thứ tự trước/sau không đổi | Flow mục 2, N-07 |
| AC-14 | Đang chọn một sticker: chỉ sticker đó có dấu hiệu chọn | Flow mục 2, 4.1 |
| AC-15 | Sticker đang chọn bị sticker khác che một phần: vẫn nhận ra được sticker nào đang chọn | E-02, N-07 |
| AC-16 | Sticker đang chọn bị sticker khác che toàn bộ: vẫn nhận ra được sticker nào đang chọn | E-02, N-07 |

### Chạm và kéo từ chỗ trống

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-17 | Đang chọn một sticker, chạm chỗ trống trong phòng: không còn sticker nào được chọn | T-02, T-10 |
| AC-18 | Đang chọn một sticker, chạm chỗ trống ở nền trời: không còn sticker nào được chọn | T-10, N-03 |
| AC-19 | Chưa chọn gì, chạm chỗ trống: vẫn không có sticker nào được chọn | T-10 |
| AC-20 | Nhấn chỗ trống, vượt ngưỡng rồi nhấc tay: lựa chọn không đổi | T-11, N-03 |
| AC-21 | Kéo từ chỗ trống đi ngang qua sticker: không sticker nào di chuyển | T-11 |

### Trúng thẳng và trượt sát bên

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-22 | Chưa chọn gì, chạm vào phần trong suốt trong khung ảnh của sticker trên, trúng thẳng sticker dưới: sticker dưới được chọn | SM-08 |
| AC-23 | Không trúng thẳng sticker nào, chỉ một sticker nằm trong khoảng cho phép: sticker đó được chọn | T-01, SM-08 |
| AC-24 | Đang chọn một sticker, chạm chỗ cách phần nhìn thấy của mọi sticker xa hơn khoảng cho phép: bỏ chọn | T-10, SM-08 |
| AC-25 | Chạm trúng thẳng ghế, trượt sát bên sofa đang chọn: ghế được chọn | T-03, SM-10 |
| AC-26 | Kéo từ chỗ trúng thẳng ghế, trượt sát bên sofa đang chọn: ghế đi theo tay | T-08, SM-10 |
| AC-27 | Không trúng thẳng, nhiều sticker trong khoảng cho phép với khoảng cách khác nhau, chạm: sticker gần ngón tay nhất được chọn | SM-10 |
| AC-28 | Như AC-27, sticker đang chọn không phải cái gần nhất, kéo: sticker gần nhất đi theo tay | T-08, SM-10 |
| AC-103 | Chỉ trượt sát bên, hai sticker cùng gần ngón tay nhất (ví dụ hai sticker cùng hình trùng khít nhau), cái nằm sau đang được chọn, chạm: cái nằm trước được chọn | T-03, E-15, SM-11 |
| AC-104 | Như AC-103 nhưng kéo: cái nằm trước đi theo tay | T-08, E-15, SM-11 |
| AC-29 | Đổi khoảng cho phép trong phần cài đặt, không sửa code: lần chạy sau dùng giá trị mới | SM-08 |

### Kéo và thả

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-30 | Nhấn một sticker chưa được chọn rồi kéo ngay, không giữ: sticker đi theo tay | T-08, SM-01 |
| AC-31 | Vừa vượt ngưỡng khi kéo sticker chưa được chọn: nó thành sticker duy nhất được chọn, không cần đợi nhấc tay | T-08, N-02 |
| AC-32 | Kéo từ chỗ chồng nhau, sticker đang chọn nằm tại đó nhưng ở dưới: sticker đang chọn đi theo tay | T-07, SM-03 |
| AC-33 | Kéo một sticker có sticker khác nằm trên nó: vị trí của mọi sticker khác không đổi | T-13, GD mục 3 |
| AC-34 | Kéo từ chỗ chồng nhau, sticker đang chọn không nằm tại đó: sticker trên cùng đi theo tay | T-08 |
| AC-35 | Ngón tay di chuyển đúng bằng ngưỡng hoặc ít hơn: sticker không di chuyển | T-01, N-01 |
| AC-36 | Đã kéo, đưa tay về điểm nhấn ban đầu ở chỗ chồng nhau rồi nhấc: sticker vừa kéo vẫn được chọn, không chuyển sang sticker bên dưới | Flow mục 2, T-20 |
| AC-98 | Vừa vượt ngưỡng: sticker bắt kịp ngón tay, ngón tay ở đúng điểm đã nhấn đầu tiên trên hình | T-07, T-08, T-13, SP-01 |
| AC-37 | Trong lúc kéo, khi tâm sticker chưa chạm mép màn hình: ngón tay luôn ở đúng điểm đã nhấn đầu tiên so với sticker | T-13, SM-04, SP-01 |
| AC-99 | Đang kéo, đưa tay về đúng điểm nhấn đầu tiên: sticker về đúng vị trí trước khi kéo | T-13, SP-01 |
| AC-38 | Khi bắt đầu kéo: sticker không được đẩy lên trên ngón tay theo khoảng nổi của `drag-sticker` | T-13, SM-04 |
| AC-39 | Trong lúc kéo: sticker hiện trước mọi sticker khác | Flow mục 2.1, Q-03 |
| AC-40 | Kéo ngón tay ra mép hoặc ngoài màn hình: tâm sticker vẫn nằm trong màn hình | E-03, Q-11 |
| AC-41 | Nhấc tay khi tâm sticker trong phòng: sticker nằm đúng chỗ đang hiện, không nhảy | T-16, N-04 |
| AC-42 | Nhấc tay khi tâm sticker ở nền trời: sticker được giữ ở đó | T-16, D-02 |
| AC-43 | Nhấc tay khi tâm sticker đúng ranh giới khay: sticker được giữ | T-16, Q-01 |
| AC-44 | Nhấc tay khi ngón tay trên khay nhưng tâm sticker ngoài khay: sticker được giữ | E-11, Q-01 |
| AC-45 | Di chuyển xong: sticker vừa kéo là sticker duy nhất được chọn | T-20, N-04 |
| AC-46 | Kéo một sticker đang nằm sau sticker khác rồi thả đúng vị trí cũ: sticker vừa kéo nằm trên cùng | E-12, SP-02 |
| AC-47 | Chạm một sticker ở nền trời: sticker đó được chọn | E-13, D-02 |
| AC-48 | Kéo một sticker ở nền trời: sticker đi theo tay | E-13, D-02 |
| AC-49 | Kéo khi phòng đang zoom: sticker đi cùng quãng trên màn hình với ngón tay | E-16 |
| AC-50 | Kéo thả khi phòng đang zoom: mức zoom và vị trí khung nhìn không đổi | E-16 |

### Kéo xuống khay để xóa

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-51 | Đang kéo, tâm sticker từ ngoài vào trong khay: người chơi thấy sticker mờ đi | T-14, SM-05 |
| AC-102 | Đổi tham số "Độ mờ khi sắp hủy" trong phần cài đặt, không sửa code: lần chạy sau, độ mờ khi sắp xóa ở đây và khi sắp hủy ở `drag-sticker` đều theo giá trị mới | T-14, SP-03 |
| AC-52 | Sticker đang mờ, tâm ra khỏi khay: sticker hết mờ | T-15 |
| AC-53 | Nhấc tay khi tâm sticker, đã từ ngoài vào, ở trong khay: phòng bớt đúng một sticker là sticker đang kéo | T-17, SM-05 |
| AC-54 | Xóa xong: không có sticker nào được chọn | T-21 |
| AC-55 | Xóa xong: loại sticker đó vẫn còn trong khay và lấy tiếp được | T-21, D-03 |

### Nút, khay và popup

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-56 | Nhấc tay khi sticker ở trên một nút trong vùng phòng: sticker được giữ ở đó | E-04, Q-12 |
| AC-57 | Sticker được thả ở chỗ có nút: sticker hiện dưới nút | E-04, Q-12 |
| AC-58 | Nhấc tay trên một nút khi đang kéo: nút không kích hoạt | E-04, Q-12 |
| AC-59 | Chạm vào nút đang che một sticker: nút nhận thao tác | E-05, N-08 |
| AC-60 | Như AC-59: lựa chọn không đổi | E-05, N-08 |
| AC-61 | Đang chọn một sticker, chạm khay mà không đặt sticker mới: lựa chọn không đổi | E-06, N-08 |
| AC-62 | Đang chọn một sticker, cuộn khay: lựa chọn không đổi | E-06, N-08 |
| AC-63 | Popup của `rewarded-unlock` đang mở: chạm hoặc kéo trong phòng không có tác dụng | E-14, N-08 |

### Nhiều ngón tay

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-64 | Ngón thứ hai chạm hoặc di chuyển khi đang kéo sticker: sticker vẫn theo ngón đầu | T-19, N-06 |
| AC-65 | Ngón thứ hai chạm khi ngón đầu đang nhấn mà chưa vượt ngưỡng, rồi nhấc ngón đầu: kết quả giống như chỉ có ngón đầu chạm | T-19, N-06 |
| AC-66 | Ngón thứ hai tạo thành pinch khi ngón đầu đang thao tác trong phòng: phòng không zoom và không sticker nào đổi kích thước | T-19, Q-04 |
| AC-67 | Nhấc ngón đầu khi ngón thứ hai còn trên màn hình: thao tác kết thúc ngay theo ngón đầu | E-08, Q-04 |
| AC-68 | Sau AC-67, di chuyển ngón thứ hai: không sticker nào đi theo | E-08, Q-04 |
| AC-69 | Chạm hoặc kéo trong phòng khi ngón khác đang thao tác ở khay: thao tác trong phòng không có tác dụng | E-07, N-06 |

Chiều ngược lại của AC-69 là AC-65 của `drag-sticker`.

### Gián đoạn

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-70 | Gián đoạn khi đang nhấn sticker, chưa vượt ngưỡng: lựa chọn không đổi | T-09, T-22 |
| AC-71 | Gián đoạn khi đang nhấn chỗ trống: lựa chọn không đổi | T-12 |
| AC-72 | Gián đoạn khi đang kéo: sticker về vị trí trước khi kéo | T-18, T-22, N-05 |
| AC-73 | Gián đoạn khi đang kéo: thứ tự trước/sau như trước khi kéo | T-22, N-05 |
| AC-74 | Gián đoạn khi đang kéo: lựa chọn như trước khi kéo, kể cả khi trước đó chưa chọn gì | T-22, N-05 |
| AC-75 | Gián đoạn khi đang kéo và tâm sticker trong khay: sticker không bị xóa | T-18, N-05 |
| AC-76 | Gián đoạn khi sticker đang mờ: sau đó sticker không còn mờ | T-22 |
| AC-77 | Gián đoạn ngay sau khi thả để di chuyển: quay lại game đang chạy, sticker giữ vị trí mới và thứ tự mới (nằm trên cùng) | E-09, Q-05, SP-02 |
| AC-78 | Gián đoạn ngay sau khi thả để xóa: quay lại game đang chạy, sticker không xuất hiện lại | E-09, Q-05 |
| AC-79 | Thông báo hiện lên khi đang kéo nhưng game vẫn nhận cảm ứng: sticker tiếp tục đi theo tay | E-10, Q-05 |

### Chuột trong Unity Editor

**Điều kiện thử:** Game view 1080 × 1920, thu nhỏ còn khoảng 0,20, dùng nút trái chuột. Theo `docs/drag-sticker/dev.md` mục 2, ngưỡng 10 dp ở đây là 30 px game, khoảng 6 px trên màn hình máy tính. Phải có người thử bằng chuột thật. Test giả lập đạt chưa đủ để kết luận nhóm này đạt.

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-80 | Bấm rồi nhả chuột trên một sticker chưa được chọn, tay rung nhẹ nhưng con trỏ không cách điểm nhấn quá ngưỡng: sticker được chọn | T-03, N-01 |
| AC-81 | Như AC-80: sticker không xê dịch | T-01, N-01 |
| AC-82 | Khi đang giữ nút, con trỏ rung tới lui với tổng quãng đường dài hơn ngưỡng nhưng không lúc nào cách điểm nhấn đầu tiên quá ngưỡng: vẫn là chạm | N-01 |
| AC-83 | Nhấn chuột trên sticker rồi kéo quá ngưỡng, không cần giữ yên trước: sticker đi theo con trỏ | T-07, T-08, SM-01 |
| AC-84 | Bấm chuột vào chỗ trống, tay rung không quá ngưỡng: bỏ chọn | T-10 |
| AC-85 | Kéo sticker bằng chuột đến khi tâm vào khay rồi nhả: sticker bị xóa | T-14, T-17 |
| AC-86 | Bấm chuột nhiều lần vào cùng một chỗ chồng nhau: mỗi lần bấm chỉ chuyển đúng một lớp | T-04, T-05 |

### Thứ tự sau khi di chuyển

Thả đúng vị trí cũ: AC-46. Gián đoạn: AC-73, AC-77.

| AC | Tiêu chí | Căn cứ |
|---|---|---|
| AC-87 | Kéo một sticker đang nằm sau sticker khác đến chỗ mới trong phòng rồi thả: sticker vừa kéo nằm trên cùng | T-20, SP-02 |
| AC-92 | Di chuyển một sticker: thứ tự giữa các sticker còn lại không đổi | T-20, SP-02 |
| AC-100 | Như AC-87 nhưng thả ở nền trời: sticker vừa kéo nằm trên cùng | T-16, T-20, SP-02 |
| AC-101 | Cốc nằm trên và ở trước sofa. Kéo sofa rồi thả ở chỗ hai hình còn chồng nhau: sofa che cốc ở phần chồng nhau | T-20, SP-02 |

## 5. Edge case

| Mã flow | Tình huống | AC hoặc nơi xử lý |
|---|---|---|
| E-01 | Chạm lại sticker vừa đặt | AC-10 |
| E-02 | Sticker đang chọn bị che | AC-13, AC-15, AC-16 |
| E-03 | Kéo ra mép hoặc ngoài màn hình | AC-40 |
| E-04 | Thả trên nút | AC-56, AC-57, AC-58 |
| E-05 | Chạm chỗ sticker bị nút che | AC-59, AC-60 |
| E-06 | Chạm hoặc cuộn khay khi đang chọn | AC-61, AC-62. Đặt được sticker mới: AC-35 của `drag-sticker` |
| E-07 | Thao tác phòng và khay cùng lúc | AC-69 và AC-65 của `drag-sticker` |
| E-08 | Nhấc ngón đầu khi ngón hai còn trên màn hình | AC-67, AC-68 |
| E-09 | Gián đoạn ngay sau khi thả | AC-77, AC-78. Sau khi app bị đóng hẳn thuộc `save-room` |
| E-10 | Thông báo hiện nhưng game vẫn nhận cảm ứng | AC-79 |
| E-11 | Ngón tay trên khay, tâm sticker ngoài khay | AC-44 |
| E-12 | Thả đúng vị trí cũ | AC-41, AC-45, AC-46. Sticker vốn đã ở trên cùng thì phòng không đổi: AC-41, AC-92 |
| E-13 | Sticker ở nền trời | AC-47, AC-48 |
| E-14 | Popup đang mở | AC-63 |
| E-15 | Hai sticker trùng khít | AC-11. Chỉ trượt sát bên: AC-103, AC-104 |
| E-16 | Kéo khi đang zoom | AC-49, AC-50 |
| E-17 | Bắt đầu kéo khi tâm sticker đã ở sau khay | Chưa có AC vì SM-09 còn mở |
| E-18 | Đặt sticker mới từ khay sau khi việc di chuyển đã làm đổi thứ tự | Không có AC riêng vì thuộc `drag-sticker`: AC-37 đến AC-43, AC-77, AC-78, AC-83 của `drag-sticker`, thử từ một phòng đã có sticker được kéo lên trên cùng |

**Bao phủ bảng chuyển trạng thái:** T-01 đến T-22 đều được dẫn trong cột Căn cứ ở mục 4.

## 6. Điểm cần quyết định

### 6.1. Đã chốt (người dùng, 2026-12-30)

Nội dung đầy đủ và hệ quả đã chấp nhận nằm ở mục 5 và 6.1 của flow.

| ID | Tóm tắt | AC |
|---|---|---|
| SM-01 | Kéo được ngay, không cần chọn trước hay giữ | AC-30, AC-31, AC-83 |
| SM-02 | Chạm lại thì xuống dần từng lớp rồi quay lại trên cùng | AC-06 đến AC-11, AC-86 |
| SM-03 | Kéo từ chỗ chồng nhau thì sticker đang chọn đi theo tay | AC-32 |
| SM-04 | Không nổi lên trên ngón tay | AC-37, AC-38 |
| SM-05 | Kéo xuống khay để xóa thuộc `select-move` | AC-51 đến AC-55, AC-85 |
| SM-06, SM-07 | Đã bị SP-02 thay, không còn hiệu lực | Không có |
| SM-08 | Trúng phần nhìn thấy là trúng, trượt sát bên vẫn tính | AC-22 đến AC-24, AC-29 |
| SM-10 | Trúng thẳng thì bỏ qua trượt sát bên. Chỉ trượt thì lấy cái gần nhất | AC-25 đến AC-28 |
| SM-11 | Chỉ trượt và nhiều sticker cùng gần nhất thì lấy cái nằm trước | AC-103, AC-104 |
| SP-01 | Ngón tay ở đúng điểm đã nhấn trên hình, sticker bắt kịp khi vượt ngưỡng, đưa tay về thì sticker về chỗ cũ | AC-37, AC-98, AC-99 |
| SP-02 | Sticker vừa kéo nằm trên cùng sau khi thả, thứ tự giữa các sticker còn lại giữ nguyên | AC-46, AC-77, AC-87, AC-92, AC-100, AC-101 |
| SP-03 | Độ mờ khi sắp xóa dùng chung tham số với `drag-sticker` | AC-102 |
| N-01 | Nhấn bao lâu cũng là chạm, ngưỡng dùng chung với khay | AC-04, AC-35, AC-80 đến AC-82 |
| N-02 | Lựa chọn đổi khi nhấc tay, riêng kéo thì đổi khi vượt ngưỡng | AC-03, AC-31 |
| N-03 | Chạm chỗ trống thì bỏ chọn, kéo thì không | AC-17 đến AC-21, AC-84 |
| N-04 | Thả xong nằm đúng chỗ và vẫn được chọn | AC-41, AC-42, AC-45 |
| N-05 | Gián đoạn thì về như trước | AC-70, AC-72 đến AC-76 |
| N-06 | Chỉ ngón đầu tiên có tác dụng | AC-64 đến AC-69 |
| N-07 | Chọn không đưa sticker lên trên, vẫn phải thấy nó được chọn | AC-13, AC-15, AC-16 |
| N-08 | Khay, nút, popup không làm đổi lựa chọn hay sticker phía sau | AC-59 đến AC-63 |

### 6.2. Còn mở

Đề xuất dưới đây chưa được người dùng chốt, không coi là yêu cầu và chưa có AC.

| ID | Câu hỏi | Lựa chọn | Đề xuất | Cần trả lời khi nào |
|---|---|---|---|---|
| SM-09 | Khi đã zoom hoặc pan, bắt đầu kéo sticker có tâm đã ở sau khay rồi thả ngay thì có xóa không? | A. Không, chỉ xóa khi tâm đã ra ngoài khay rồi vào lại. B. Xóa | A (theo flow) | Khi thiết kế `zoom-pan` |

## BÀN GIAO
- Đã làm: Cập nhật spec theo SP-01, SP-02, SP-03 và SM-11. Còn 95 AC. Sửa AC-37, AC-46, AC-77, AC-87, đổi căn cứ AC-92. Bỏ AC-88 đến AC-91 và AC-93 đến AC-97. Thêm AC-98 đến AC-104. Phủ T-01 đến T-22 và E-01 đến E-16. E-17 chưa có AC vì SM-09 còn mở, E-18 do AC của `drag-sticker` bao phủ. Đã ghi phần dùng chung vào mục 3.4 và 3.6 của `docs/drag-sticker/spec.md`, không đổi AC nào ở đó.
- File: `docs/select-move/spec.md`, `docs/drag-sticker/spec.md`
- Role sau cần:
  - `art-director`: thiết kế dấu hiệu chọn, nhận ra được cả khi sticker bị che một phần hoặc toàn bộ (AC-14 đến AC-16).
  - `unity-developer`: làm sớm phần dữ liệu về phần nhìn thấy của đợt 3 `drag-sticker`. Đề xuất giá trị khởi đầu cho khoảng cho phép. Đo ngưỡng từ điểm nhấn đầu tiên như khay đang làm. Ngưỡng và độ mờ dùng chung tham số với `drag-sticker`. Thứ tự sau khi di chuyển không cần R-1 đến R-3.
  - `qa-tester`: xem bảng "Áp dụng lúc nào" ở đầu mục 4. AC-80 đến AC-86 cần người thử bằng chuột thật. E-18 chỉ thử được sau đợt 3 của `drag-sticker`.
- Câu hỏi còn mở: chỉ SM-09, không chặn, trả lời khi thiết kế `zoom-pan`.
