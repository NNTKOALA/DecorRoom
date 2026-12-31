# Flow: Chọn và di chuyển sticker trong phòng (`select-move`)

**Trạng thái: Approved, người dùng duyệt ngày 2026-12-30** (theo phiên chính báo lại), gồm SM-01 đến SM-08, SM-10, SM-11, SP-01 đến SP-03 và N-01 đến N-08. Cùng ngày, SP-02 thay SM-06 và SM-07: sticker vừa kéo nằm trên cùng sau khi thả. Còn mở, không chặn: SM-09, xem mục 6.2.

Nguồn: `CLAUDE.md`, `docs/game-design.md` (GD, đã duyệt), `docs/drag-sticker/flow.md` và `spec.md` (đã duyệt), `docs/drag-sticker/dev.md` (hiện trạng code), câu trả lời của người dùng ngày 2026-12-30 (mục 6.1).

**Phạm vi:** chọn, bỏ chọn, di chuyển sticker đã đặt, chọn sticker nằm bên dưới, kéo xuống khay để xóa. Resize, mirror, đổi lớp, đổi mẫu, nút xóa, undo, lưu, zoom và pan chỉ ghi điểm tiếp giáp.

**Cách đọc cột Căn cứ:**

- `D-xx`, `GD mục x`: đã duyệt trong `docs/game-design.md`.
- `Q-xx`, `P-xx`, `R-x`: đã chốt trong `docs/drag-sticker/flow.md`.
- `Task`: có trong yêu cầu giao việc.
- `N-xx`: suy ra từ quyết định cũ, đã duyệt, xem mục 5.
- `SM-xx`, `SP-xx`: đã chốt, xem mục 6.1. `SP-xx` là câu hỏi nảy ra khi viết `spec.md`. Riêng `SM-06` và `SM-07` đã bị SP-02 thay, không còn hiệu lực.
- `SM-09`: còn mở, xem mục 6.2.

Mã `T-xx` và `E-xx` là của flow này, trừ khi ghi rõ là của `drag-sticker`.

**Thuật ngữ:** ngưỡng, tâm sticker, ranh giới khay, gián đoạn được hiểu như trong `drag-sticker`. Thêm hai khái niệm:

- **Sticker tại điểm chạm** (SM-08, SM-10, SM-11):
  - Có sticker bị trúng thẳng, tức ngón tay chạm vào phần nhìn thấy: gồm mọi sticker bị trúng thẳng, xếp từ trước ra sau. Bỏ qua mọi sticker trượt sát bên, kể cả sticker đang chọn.
  - Không trúng thẳng cái nào, chỉ trượt sát bên trong khoảng cho phép: chỉ gồm một sticker gần ngón tay nhất. Nhiều sticker cùng gần nhất thì lấy cái nằm trước, kể cả khi cái kia đang được chọn. Trị số của khoảng cho phép chốt khi thử trên máy thật.
- **Chỗ trống:** điểm trong phòng hoặc nền trời không có sticker nào tại điểm chạm. Khay và nút không phải chỗ trống.

## 1. Sơ đồ

```mermaid
stateDiagram-v2
    state "M0 Chờ" as M0
    state "M1 Đang nhấn sticker" as M1
    state "M2 Đang nhấn chỗ trống" as M2
    state "M3 Kéo, thả sẽ giữ" as M3
    state "M4 Kéo, thả sẽ xóa" as M4
    state "M5 Đã di chuyển" as M5
    state "M6 Đã xóa" as M6
    state "M7 Đã hủy" as M7

    [*] --> M0
    M0 --> M1 : Chạm vào sticker
    M0 --> M2 : Chạm vào chỗ trống
    M1 --> M0 : Nhấc tay khi chưa vượt ngưỡng, xét lại lựa chọn
    M1 --> M3 : Vượt ngưỡng
    M1 --> M7 : Gián đoạn
    M2 --> M0 : Nhấc tay hoặc gián đoạn
    M3 --> M4 : Tâm sticker vào khay
    M4 --> M3 : Tâm sticker ra khỏi khay
    M3 --> M5 : Nhấc tay
    M4 --> M6 : Nhấc tay
    M3 --> M7 : Gián đoạn
    M4 --> M7 : Gián đoạn
    M5 --> M0 : Sticker nằm trên cùng, đang chọn
    M6 --> M0 : Phòng bớt một sticker
    M7 --> M0 : Như trước thao tác
```

## 2. Bảng chuyển trạng thái

| State | Ý nghĩa |
|---|---|
| M0 Chờ | Không có ngón tay nào thao tác trong phòng. Có một sticker đang chọn hoặc không có |
| M1 Đang nhấn sticker | Đã chạm sticker, chưa vượt ngưỡng. Phòng và lựa chọn chưa đổi |
| M2 Đang nhấn chỗ trống | Đã chạm chỗ trống. Phòng và lựa chọn chưa đổi |
| M3 Kéo, thả sẽ giữ | Sticker đi theo tay, hiện trên mọi sticker khác. Tâm ở phòng, nền trời hoặc đúng ranh giới khay |
| M4 Kéo, thả sẽ xóa | Như M3 nhưng tâm ở trong khay, sticker mờ đi |
| M5 Đã di chuyển | Ghi vị trí đang hiện, đưa sticker lên trên cùng, rồi tự về M0 |
| M6 Đã xóa | Bỏ sticker khỏi phòng, rồi tự về M0 |
| M7 Đã hủy | Trả lại vị trí, thứ tự và lựa chọn trước thao tác, rồi tự về M0 |

| # | State | Input | State mới | Kết quả | Căn cứ |
|---|---|---|---|---|---|
| T-01 | M0 | Chạm vào sticker trong phòng, không cần chọn trước | M1 | Ghi nhận ngón tay, điểm chạm và các sticker tại điểm chạm | Task, SM-01, SM-08, SM-10, SM-11 |
| T-02 | M0 | Chạm vào chỗ trống | M2 | Chưa có gì thay đổi | Task |
| T-03 | M1 | Nhấc tay khi chưa vượt ngưỡng, sticker đang chọn không nằm tại điểm chạm hoặc chưa chọn gì | M0 | Chọn sticker trên cùng tại điểm chạm, thay lựa chọn cũ | Task, N-01, N-02 |
| T-04 | M1 | Nhấc tay khi chưa vượt ngưỡng, sticker đang chọn nằm tại điểm chạm và còn sticker bên dưới nó | M0 | Chọn sticker ngay bên dưới sticker đang chọn | Task, SM-02 |
| T-05 | M1 | Như T-04 nhưng sticker đang chọn là dưới cùng, bên trên có sticker khác | M0 | Quay lại chọn sticker trên cùng | SM-02 |
| T-06 | M1 | Như T-04 nhưng chỉ có sticker đang chọn tại điểm chạm | M0 | Vẫn chọn sticker đó | SM-02 |
| T-07 | M1 | Vượt ngưỡng theo bất kỳ hướng nào, sticker đang chọn nằm tại điểm chạm | M3 | Kéo sticker đang chọn, kể cả khi nó nằm dưới sticker khác. Sticker bắt kịp ngón tay như T-13 | SM-01, SM-03, SP-01 |
| T-08 | M1 | Vượt ngưỡng theo bất kỳ hướng nào, sticker đang chọn không nằm tại điểm chạm hoặc chưa chọn gì | M3 | Chọn và kéo luôn sticker trên cùng tại điểm chạm. Sticker bắt kịp ngón tay như T-13 | SM-01, SP-01, N-02 |
| T-09 | M1 | Gián đoạn | M7 | Không tính là chạm, lựa chọn không đổi | Q-05, N-05 |
| T-10 | M2 | Nhấc tay khi chưa vượt ngưỡng | M0 | Bỏ chọn. Chưa chọn gì thì không có gì thay đổi | Task, N-03 |
| T-11 | M2 | Vượt ngưỡng rồi nhấc tay, kể cả khi ngón tay đi qua sticker | M0 | Không chọn, không bỏ chọn, không kéo sticker nào. Sau này là pan (`zoom-pan`) | N-03 |
| T-12 | M2 | Gián đoạn | M0 | Lựa chọn không đổi | Q-05 |
| T-13 | M3 | Di chuyển tay, tâm vẫn ngoài khay | M3 | Sticker đi tự do theo tay, không bám vào đâu, không nổi lên trên ngón tay. Ngón tay luôn ở đúng điểm đã nhấn lúc đầu so với sticker, nên lúc vừa vượt ngưỡng sticker nhích một quãng nhỏ, và đưa tay về điểm nhấn thì sticker về đúng chỗ cũ | Task, SM-04, SP-01 |
| T-14 | M3 | Tâm sticker vào khay | M4 | Sticker mờ đi để báo thả sẽ xóa. Độ mờ dùng chung tham số với lúc sắp hủy ở `drag-sticker` | GD mục 3, Q-01, SM-05, SP-03 |
| T-15 | M4 | Tâm sticker ra khỏi khay | M3 | Hết mờ | Q-10, SM-05 |
| T-16 | M3 | Nhấc tay, tâm ở phòng, nền trời hoặc đúng ranh giới khay | M5 | Sticker nằm đúng chỗ đang hiện, không nhảy | Q-01, D-02, N-04 |
| T-17 | M4 | Nhấc tay | M6 | Xóa sticker khỏi phòng | GD mục 3, SM-05 |
| T-18 | M3, M4 | Gián đoạn | M7 | Sticker về chỗ cũ | Q-05, N-05 |
| T-19 | M1, M2, M3, M4 | Ngón tay khác chạm màn hình | Giữ nguyên | Bỏ qua ngón mới đến khi nó được nhấc lên. Pinch xem mục 4.2 | Q-04, N-06 |
| T-20 | M5 | Tự động | M0 | Sticker vừa kéo là sticker duy nhất được chọn và nằm trên cùng (mục 2.1) | N-04, SP-02 |
| T-21 | M6 | Tự động | M0 | Không còn sticker nào được chọn. Loại sticker đó vẫn còn trong khay | D-03, SM-05 |
| T-22 | M7 | Tự động | M0 | Vị trí, thứ tự và lựa chọn như trước thao tác | Q-05, Q-07, N-05 |

Luôn đúng:

- Tối đa một sticker được chọn, một sticker được kéo.
- Chọn hoặc bỏ chọn không đổi vị trí và thứ tự của sticker nào.
- Không dùng thao tác giữ: nhấn yên bao lâu rồi nhấc tay cũng là chạm (N-01).
- Đã thành kéo thì không quay lại thành chạm, kể cả khi đưa tay về chỗ cũ.

### 2.1. Thứ tự trước/sau sau khi di chuyển

Theo SP-02 và D-09:

- Lúc đang kéo, sticker hiện trên mọi sticker khác (Q-03).
- Thả vào phòng hoặc nền trời thì sticker vừa kéo luôn nằm trên cùng, trước mọi sticker khác, không xét vị trí hay loại đồ. Kéo sofa thì sofa che cốc, kéo thảm thì thảm che đồ trên nó.
- Thứ tự giữa các sticker còn lại giữ nguyên.
- Bị gián đoạn thì chưa phải là thả: sticker về đúng thứ tự trước khi kéo (N-05).

R-1, R-2, R-3 và P-13 của `drag-sticker` không dùng khi di chuyển, chỉ dùng khi đặt sticker từ khay.

Sticker nằm trên không đi theo khi kéo sticker bên dưới (GD mục 3, ngoài MVP).

## 3. Các trường hợp ngoại lệ

| # | Tình huống | Xử lý | Căn cứ |
|---|---|---|---|
| E-01 | Vừa đặt sticker xong, nó đang được chọn, rồi chạm lại vào nó | Theo T-04: nếu bên dưới có sticker khác thì chọn sticker đó | Q-07, SM-02 |
| E-02 | Sticker được chọn bị sticker khác che một phần hoặc toàn bộ | Vẫn phải nhận ra được sticker nào đang chọn. Thứ tự không đổi. Cách thể hiện thuộc art | N-07 |
| E-03 | Kéo ra mép hoặc ngoài màn hình | Tâm sticker luôn nằm trong màn hình | Q-11 |
| E-04 | Thả khi sticker ở trên một nút | Sticker ở lại, nằm dưới nút, nút không kích hoạt | Q-12 |
| E-05 | Chạm vào chỗ sticker bị nút che | Nút nhận thao tác, lựa chọn không đổi | N-08 |
| E-06 | Chạm hoặc cuộn khay khi đang chọn một sticker | Lựa chọn giữ nguyên, trừ khi đặt được sticker mới | Q-07, N-08 |
| E-07 | Chạm phòng khi ngón khác đang thao tác ở khay, hoặc ngược lại | Bỏ qua ngón đến sau | Q-04, N-06 |
| E-08 | Nhấc ngón đầu khi ngón hai còn trên màn hình | Kết thúc theo ngón đầu, ngón hai không tiếp quản | Q-04 |
| E-09 | Gián đoạn ngay sau khi đã thả | Vị trí và thứ tự mới, hoặc việc xóa, được giữ | Q-05, SP-02 |
| E-10 | Thông báo hiện lên nhưng game vẫn nhận cảm ứng | Tiếp tục kéo | Q-05 |
| E-11 | Ngón tay trên khay nhưng tâm sticker còn ngoài khay | Thả thì giữ, không xóa | Q-01 |
| E-12 | Kéo đi rồi thả đúng vị trí cũ | Vẫn là một lần thả: vị trí không đổi, sticker lên trên cùng và được chọn. Nếu trước đó nó đã ở trên cùng thì phòng không đổi | N-04, SP-01, SP-02 |
| E-13 | Sticker ở nền trời | Chọn và kéo như trong phòng | D-02 |
| E-14 | Popup của `rewarded-unlock` đang mở | Phòng không nhận chạm hoặc kéo | N-08 |
| E-15 | Hai sticker trùng khít nhau | Chạm trúng thẳng lần nữa để chuyển giữa hai sticker. Chỉ trượt sát bên thì luôn lấy cái nằm trước, kể cả khi cái nằm sau đang được chọn | SM-02, SM-10, SM-11 |
| E-16 | Kéo khi phòng đang zoom | Sticker theo tay đúng chỗ nhìn thấy. Phòng không tự zoom hoặc pan | Theo E-16 của `drag-sticker` |
| E-17 | Bắt đầu kéo khi tâm sticker đã ở sau khay, chỉ phần trên ló ra | Chỉ có thể xảy ra khi có zoom hoặc pan. Chưa chốt cách xử lý | SM-09 |
| E-18 | Đặt sticker mới từ khay sau khi việc di chuyển đã làm đổi thứ tự trong phòng | Theo mục 2.1 của `drag-sticker`: giữ nguyên thứ tự đang có, chèn sticker mới theo R-1 đến R-3, không thỏa hết được thì theo P-13. Sticker đã kéo lên trên cùng không được giữ chỗ trên cùng trước sticker mới | P-08, P-13, D-09 |

## 4. Điểm nối và phụ thuộc

### 4.1. Phần còn lại của `drag-sticker`

| Đợt | Chỗ phụ thuộc | Cách xử lý |
|---|---|---|
| 3. Thứ tự tự tính | Chỉ việc xét trúng theo phần nhìn thấy (SM-08). Theo `dev.md`, dữ liệu hiện mới có khung chữ nhật | Làm sớm phần dữ liệu về phần nhìn thấy, cùng `select-move`. Thứ tự sau khi di chuyển không phụ thuộc đợt này (SP-02). E-18 chỉ kiểm tra được sau đợt này |
| 4. Khóa, popup, tải và lỗi | Chỉ E-14 | Chưa có popup nên không ảnh hưởng |
| 5. Nhiều ngón, gián đoạn | T-19, T-09, T-12, T-18, T-22, E-07, E-08. Khay và phòng phải dùng chung quy tắc "chỉ ngón đầu tiên" | `select-move` tự lo phần trong phòng. E-07 chỉ kiểm tra đầy đủ được sau đợt 5 |

Nhận từ đợt 1 và 2 đã có code: sticker vừa đặt là sticker đang chọn (Q-07). Khung cam hiện tại là dấu hiệu tạm, được thay bằng dấu hiệu chọn thật của tính năng này.

### 4.2. Tính năng khác

| Tính năng | Điểm nối |
|---|---|
| `transform-sticker` | Dùng sticker đang chọn. D-01 cho pinch resize sticker đang chọn, còn T-19 bỏ qua ngón hai. Khi làm tính năng này cần xác định ngón hai đến lúc nào thì thành pinch. Đang kéo (M3, M4) thì vẫn bỏ qua theo Q-04 |
| `edit-sticker` | Dùng sticker đang chọn cho nút đổi lớp, đổi mẫu, xóa. Kéo xuống khay để xóa thuộc `select-move`, `edit-sticker` chỉ làm nút xóa (SM-05). Di chuyển một sticker sau khi đã đổi lớp bằng tay thì nó vẫn lên trên cùng (SP-02). Trước khi có nút đổi lớp, muốn vật bị che hiện lại thì chạm chọn rồi kéo nó, vì vật vừa kéo lên trên cùng |
| `undo` | Một lần di chuyển (M5) hoặc xóa (M6) là một thay đổi. Hoàn tác di chuyển phải trả lại cả vị trí lẫn thứ tự (SP-02). Thả đúng vị trí cũ (E-12) là một thay đổi nếu thứ tự đổi, không phải thay đổi nếu sticker vốn đã ở trên cùng. Chọn, bỏ chọn và hủy không phải thay đổi. Trước khi có `undo`, lỡ xóa thì phải đặt lại (SM-05) |
| `save-room` | Trong lúc kéo, vị trí và thứ tự chính thức vẫn như cũ, thả tay mới tính (SP-01). Chỉ M5 và M6 làm phòng thay đổi. Cần lưu cả thứ tự |
| `zoom-pan` | T-11 là chỗ dành cho pan. Khi phòng đông, khó tìm chỗ trống để pan. SM-09 cần trả lời ở đó |
| `hold-hint` | Chỉ dạy giữ ở khay. Trong phòng không cần giữ (SM-01) |

## 5. Suy ra từ quyết định cũ (người dùng duyệt 2026-12-30)

| ID | Nội dung | Suy từ |
|---|---|---|
| N-01 | Trong phòng, nhấn yên bao lâu rồi nhấc tay cũng là chạm. Ngưỡng di chuyển dùng chung với khay | Q-02 |
| N-02 | Lựa chọn đổi khi nhấc tay, không đổi ngay lúc chạm. Riêng khi kéo thì đổi lúc vượt ngưỡng | Q-02 |
| N-03 | Chạm chỗ trống, kể cả nền trời, thì bỏ chọn. Kéo từ chỗ trống thì không | GD mục 4, chừa chỗ cho `zoom-pan` |
| N-04 | Thả xong sticker nằm đúng chỗ đang hiện và vẫn được chọn. Thả ở nền trời thì giữ | Q-01, Q-07, D-02 |
| N-05 | Bị gián đoạn khi đang kéo thì sticker về chỗ cũ, thứ tự và lựa chọn trở lại như trước | Q-05, Q-07 |
| N-06 | Chỉ ngón đầu tiên có tác dụng, tính chung cho khay và phòng | Q-04 |
| N-07 | Chọn sticker bên dưới không đưa nó lên trên, nhưng phải thấy được nó đang được chọn | D-09 |
| N-08 | Chạm vào khay, nút hoặc popup không bỏ chọn và không tác động đến sticker phía sau | Q-07, Q-12 |

## 6. Câu hỏi

### 6.1. Đã chốt (người dùng, 2026-12-30)

SM-01 đến SM-08, SM-10, SM-11, SP-01 và SP-03 theo phương án A của câu hỏi. SP-02 là câu trả lời riêng của người dùng, thay SM-06 và SM-07.

| ID | Quyết định | Nhược điểm hoặc hệ quả đã chấp nhận |
|---|---|---|
| SM-01 | Chạm và kéo được ngay sticker đã đặt, không cần chọn trước hay giữ | Dễ kéo nhầm hơn so với phải chọn trước |
| SM-02 | Chạm lại chỗ đang chọn thì xuống dần từng lớp, hết thì quay lại trên cùng | Vừa đặt cốc lên sofa mà chạm lại cốc thì sofa được chọn |
| SM-03 | Kéo từ chỗ chồng nhau thì sticker đang chọn đi theo tay, kể cả khi nằm dưới | Đang chọn thảm mà kéo cốc trên thảm thì thảm đi, phải chạm chọn cốc trước. Theo SP-02, thả ra thì thảm nằm trên cùng |
| SM-04 | Kéo sticker đã đặt thì không nổi lên trên ngón tay, giữ nguyên chỗ ngón tay đang nắm. Đây là ngoại lệ của GD mục 3 | Ngón tay che sticker nhỏ như cốc |
| SM-05 | Kéo xuống khay để xóa làm ở `select-move`. `edit-sticker` chỉ làm nút xóa | Chưa có `undo` nên lỡ xóa thì phải đặt lại |
| SM-06 | **Đã bị SP-02 thay, không còn hiệu lực.** Trước đây: vật vốn đang nằm trên sticker được kéo vẫn ở trước nó | Không còn |
| SM-07 | **Đã bị SP-02 thay, không còn hiệu lực.** Trước đây: tạm giữ thứ tự cũ khi di chuyển, chờ đợt 3 của `drag-sticker` | Không còn |
| SM-08 | Trúng phần nhìn thấy là trúng sticker, chạm trượt sát bên vẫn tính. Trúng thẳng luôn được ưu tiên hơn trượt sát bên. Khoảng cho phép chốt trên máy thật | Cần làm sớm một phần dữ liệu của đợt 3 |
| SM-10 | Đã trúng thẳng thì bỏ qua mọi sticker trượt sát bên. Chỉ trượt sát bên thì lấy một cái gần ngón tay nhất. Ví dụ: sofa đang chọn, ghế đứng sát cạnh, kéo đúng vào ghế thì ghế đi | Đang chọn đồ rất nhỏ nằm sát đồ khác thì phải chạm trúng thẳng mới kéo được nó |
| SM-11 | Chỉ trượt sát bên và nhiều sticker cùng gần ngón tay nhất thì luôn lấy cái nằm trước, kể cả khi cái kia đang được chọn | Định kéo cái đang chọn ở phía sau thì phải chạm trúng thẳng |
| SP-01 | Lúc kéo, sticker đi tự do theo tay, không bám vào đâu, thả tay mới tính là đặt vào phòng. Vừa vượt ngưỡng thì sticker bắt kịp ngón tay, để ngón tay ở đúng điểm đã nhấn trên hình. Đưa tay về chỗ cũ thì sticker về đúng chỗ cũ | Sticker nhích một quãng nhỏ lúc bắt đầu kéo |
| SP-02 | Sticker vừa kéo luôn nằm trên mọi sticker khác sau khi thả vào phòng hoặc nền trời. Thứ tự giữa các sticker còn lại giữ nguyên. Thay SM-06, SM-07 và quy tắc tự xếp của D-09 khi di chuyển | Kéo sofa thì sofa che cốc, kéo thảm thì thảm che đồ trên nó |
| SP-03 | Độ mờ khi sắp xóa dùng chung tham số "Độ mờ khi sắp hủy" của `drag-sticker` | Không chỉnh riêng được |

### 6.2. Còn mở

Đề xuất dưới đây chưa được người dùng chốt, không coi là yêu cầu.

| ID | Câu hỏi | Lựa chọn | Đề xuất | Chặn gì |
|---|---|---|---|---|
| SM-09 | Khi đã zoom hoặc pan, bắt đầu kéo một sticker có tâm đã nằm sau khay rồi thả ngay thì có xóa không? | A. Không xóa, chỉ xóa khi tâm đã ra ngoài khay rồi vào lại. B. Xóa | A, để tránh xóa nhầm khi sticker chưa mờ | Không chặn, trả lời khi thiết kế `zoom-pan` |
## BÀN GIAO
- Đã làm: cập nhật flow theo câu trả lời của người dùng ngày 2026-12-30, trạng thái Approved. Lần này ghi SM-11 và SP-01 đến SP-03, trong đó SP-02 thay SM-06 và SM-07: di chuyển xong thì sticker nằm trên cùng, không còn cách tạm và cách chính thức. Flow gồm sơ đồ, 22 dòng chuyển trạng thái, 18 ngoại lệ, phụ thuộc vào đợt 3 đến 5 của `drag-sticker`, điểm nối với 6 tính năng khác.
- File: `docs/select-move/flow.md`
- Role sau cần:
  - `docs-writer`: sửa `docs/select-move/spec.md` theo mục 2.1, E-12, E-15, E-18, SM-11 và SP-01 đến SP-03. Ở mục 3.6 của `docs/drag-sticker/spec.md`, ghi ngưỡng di chuyển và độ mờ khi sắp hủy dùng chung với `select-move`. Ở mục 3.4 của file đó, ghi thứ tự đang có trong phòng có thể đã bị việc di chuyển làm đổi, cách chèn không đổi (E-18).
  - `unity-developer`: khi lập kế hoạch code, đưa phần dữ liệu về phần nhìn thấy của đợt 3 `drag-sticker` lên làm cùng `select-move`. Quy tắc thứ tự R-1 đến R-3 không cần cho tính năng này.
  - Phiên chính: SM-07 hết hiệu lực nên không còn quyết định nào buộc làm đợt 3 của `drag-sticker` ngay sau `select-move`. Hỏi người dùng khi xếp lịch.
- Câu hỏi còn mở: chỉ SM-09, không chặn, trả lời khi thiết kế `zoom-pan`.
