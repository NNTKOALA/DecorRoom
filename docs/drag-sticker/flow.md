# Flow: Kéo sticker từ khay vào phòng (`drag-sticker`)

**Trạng thái: Approved, người dùng duyệt ngày 2026-12-28.** Nguồn: `CLAUDE.md`, `docs/game-design.md` (đã duyệt 2026-12-28), câu trả lời của người dùng ngày 2026-12-28 (mục 5).

**Phạm vi:** từ lúc chạm vào một sticker trong khay đến lúc sticker nằm trong phòng hoặc thao tác bị hủy.

**Cách đọc cột Căn cứ:**

- `D-xx`, `GD mục x`: đã duyệt trong `docs/game-design.md`.
- `Task`: có trong yêu cầu giao việc.
- `Q-xx`, `P-xx`, `A-xx`: người dùng đã chốt, xem mục 5.1.

**Hai khái niệm dùng trong tài liệu (Q-02):**

- **Thời gian giữ:** thời gian nhấn yên trên sticker để nó bật lên. Đây là cách nhận biết thao tác, không phải timer của trò chơi.
- **Ngưỡng:** quãng di chuyển nhỏ, dưới mức này coi như ngón tay đứng yên.

Trị số của cả hai chốt khi thử trên máy thật.

## 1. Sơ đồ

```mermaid
stateDiagram-v2
    state "S0 Chờ" as S0
    state "S1 Đang nhấn" as S1
    state "S2 Cuộn khay" as S2
    state "S7 Sticker đã bật lên" as S7
    state "S3 Kéo, thả sẽ giữ" as S3
    state "S4 Kéo, thả sẽ hủy" as S4
    state "S5 Đã đặt" as S5
    state "S6 Đã hủy" as S6
    state "X1 Popup hỏi xem quảng cáo (rewarded-unlock)" as X1

    [*] --> S0
    S0 --> S1 : Chạm vào sticker
    S0 --> S2 : Chạm khi khay còn trôi, khay dừng
    S1 --> S5 : Nhấc tay trước thời gian giữ
    S1 --> S2 : Vượt ngưỡng trước thời gian giữ
    S1 --> S7 : Đủ thời gian giữ, sticker dùng được
    S1 --> X1 : Nhấc tay, sticker khóa, ảnh dùng được
    S1 --> S0 : Nhấc tay, ảnh chưa dùng được
    S1 --> S6 : Bị gián đoạn
    S2 --> S0 : Nhấc tay hoặc gián đoạn
    S7 --> S6 : Nhấc tay khi chưa kéo, hoặc gián đoạn
    S7 --> S3 : Kéo, tâm sticker ngoài khay
    S7 --> S4 : Kéo, tâm sticker trên khay
    S3 --> S4 : Tâm sticker vào vùng khay
    S4 --> S3 : Tâm sticker ra khỏi vùng khay
    S3 --> S5 : Nhấc tay
    S4 --> S6 : Nhấc tay
    S3 --> S6 : Bị gián đoạn
    S4 --> S6 : Bị gián đoạn
    S5 --> S0 : Đã thêm một sticker
    S6 --> S0 : Phòng không đổi
    X1 --> S5 : Đồng ý và mở khóa xong
    X1 --> S0 : Từ chối hoặc không mở khóa
```

## 2. Bảng chuyển trạng thái

| State | Ý nghĩa |
|---|---|
| S0 Chờ | Không có thao tác lấy sticker nào |
| S1 Đang nhấn | Ngón tay đã chạm sticker nhưng sticker chưa bật lên. Gồm cả lúc giữ hoặc kéo sticker chưa lấy được (khóa, ảnh chưa dùng được). Phòng chưa đổi |
| S2 Cuộn khay | Thao tác thuộc về `sticker-tray` cho đến khi nhấc tay |
| S7 Sticker đã bật lên | Đã giữ đủ thời gian, sticker nổi phía trên ngón tay nhưng chưa được kéo. Khay không cuộn nữa |
| S3 Kéo, thả sẽ giữ | Sticker đi theo và nổi phía trên ngón tay, hiện trên mọi sticker khác. Tâm sticker ở phòng hoặc nền trời |
| S4 Kéo, thả sẽ hủy | Như S3 nhưng tâm sticker ở vùng khay |
| S5 Đã đặt | Thêm đúng một sticker vào phòng, rồi tự về S0 |
| S6 Đã hủy | Bỏ sticker đang kéo, phòng giữ nguyên, rồi tự về S0 |
| X1 | Popup hỏi người chơi có đồng ý xem quảng cáo không. Nội dung và chi tiết thuộc `rewarded-unlock` |

Các khái niệm vị trí dùng trong cả tài liệu:

- **Vị trí quyết định:** tâm của sticker đang hiện (Q-01).
- **Tâm sticker:** tâm phần nhìn thấy của sticker, tính cả viền trắng (P-14).
- **Ranh giới khay:** chỉ là mép trên của khay (P-15). Tâm sticker thấp hơn mép này là trong khay, đúng trên mép hoặc cao hơn là ngoài khay.
- **Phần phòng đang nhìn thấy:** không gồm nền trời (P-16) và không gồm phần phòng bị khay che (P-19).
- **Giữa phần phòng đang nhìn thấy:** tâm khung chữ nhật bao quanh phần phòng đang nhìn thấy. Nếu điểm đó rơi vào nền trời thì lấy điểm gần nhất thuộc phần phòng đang nhìn thấy (P-18, P-12).
- **Vị trí ngẫu nhiên:** vị trí của tâm sticker chạm nhanh khi giữa phần phòng đang nhìn thấy đã có sticker trùng khít (P-20). Luôn nằm trong phần phòng đang nhìn thấy và cách tâm mọi sticker khác ít nhất một khoảng tối thiểu. Không tìm được chỗ đủ khoảng cách thì chọn chỗ thoáng nhất trong các vị trí đã thử. Cả phần nhìn thấy của sticker, tính cả viền trắng, cũng phải nằm trong phần phòng đang nhìn thấy; sticker quá lớn hoặc không tìm được chỗ như vậy thì chỉ cần giữ tâm trong phần này (P-21). Khi không chỗ nào đủ khoảng cách, ưu tiên nằm trọn: chọn chỗ thoáng nhất trong các vị trí chứa được cả hình, chỉ quay về giữ tâm khi không vị trí nào chứa được cả hình (P-22). "Cả hình nằm trong phòng" xét bằng khung chữ nhật bao quanh phần nhìn thấy, tính cả viền trắng (P-24). P-21 và P-22 không áp dụng cho lần đặt vào giữa (P-18) và kéo thả (D-02).
- **Chỗ thoáng nhất:** vị trí có khoảng cách tới tâm sticker gần nhất là lớn nhất (cách hiểu P-20 đang dùng).
- **Khoảng tối thiểu:** tham số chỉnh được, đề xuất 48 dp (P-20). Đo trên màn hình ở mức zoom hiện tại (cách hiểu P-20 đang dùng, xem lại khi làm `zoom-pan`).
- **Đã rời khay:** tâm sticker đã từng ở ngoài khay kể từ lúc bật lên, gồm cả khi vừa bật lên mà tâm đã ở ngoài khay (P-17).

| # | State | Input | State mới | Kết quả | Căn cứ |
|---|---|---|---|---|---|
| T-01 | S0 | Chạm vào một sticker trong khay | S1 | Ghi nhận ngón tay và sticker này | Task |
| T-02 | S0 | Chạm khi khay còn đang trôi sau lần cuộn trước | S2 | Chỉ dừng khay, không lấy sticker, dù giữ bao lâu. Thao tác thuộc cuộn khay đến khi nhấc tay. Muốn lấy thì chạm lại | Q-15 (P-01) |
| T-03 | S1 | Nhấc tay trước thời gian giữ, chưa vượt ngưỡng, sticker dùng được | S5 | Chạm nhanh: sticker vào giữa phòng, hoặc giữa phần phòng đang nhìn thấy nếu đang zoom. Chỗ đó đã có sticker trùng khít thì vào vị trí ngẫu nhiên theo E-07 | Task, Q-02, Q-06, P-11, P-12, P-14, P-16, P-18, P-19, P-20, P-21 |
| T-04 | S1 | Nhấc tay khi chưa vượt ngưỡng, sticker khóa và ảnh dùng được, dù giữ bao lâu | X1 | Mở popup hỏi, chưa chiếu quảng cáo, không thêm gì vào phòng | GD mục 5, Q-09, P-07 |
| T-05 | S1 | Nhấc tay khi chưa vượt ngưỡng, ảnh chưa tải xong hoặc lỗi, kể cả sticker khóa, dù giữ bao lâu | S0 | Không thêm gì, không mở popup. Nếu lỗi thì tải lại | Q-08, P-07 |
| T-06 | S1 | Vượt ngưỡng theo chiều ngang trước thời gian giữ, mọi loại sticker | S2 | Khay cuộn, không lấy sticker | Q-02 |
| T-07 | S1 | Đủ thời gian giữ khi chưa vượt ngưỡng, sticker dùng được | S7 | Sticker bật lên, nổi phía trên ngón tay, đổi từ cỡ hình trong khay sang đúng kích thước trong phòng | GD mục 3, Q-02, P-23 |
| T-08 | S1 | Vượt ngưỡng theo hướng khác, kể cả hướng lên, trước thời gian giữ, mọi loại sticker | S2 | Như T-06, không lấy sticker | Q-02 |
| T-09 | S1 | Đủ thời gian giữ rồi kéo, sticker khóa và ảnh dùng được | S1 | Sticker không bật lên, không đi theo tay. Nhấc tay thì vào X1, mở popup như T-04 | Q-02, Q-09, P-07 |
| T-10 | S1 | Đủ thời gian giữ rồi kéo, ảnh chưa tải xong hoặc lỗi, kể cả sticker khóa | S1 | Sticker không bật lên. Nhấc tay thì xử lý như T-05 | Q-02, Q-08, P-07 |
| T-11 | S1 | Gián đoạn | S6 | Không tính là chạm | Q-05 |
| T-12 | S2 | Đổi hướng, dừng tay hoặc giữ yên khi chưa nhấc tay | S2 | Vẫn là cuộn, sticker không bật lên | Q-02 |
| T-13 | S2 | Nhấc tay hoặc gián đoạn | S0 | Phòng không đổi. Cuộn qua sticker khóa không mở popup | Q-02, Q-09 |
| T-14 | S3 | Di chuyển tay, sticker vẫn ngoài khay | S3 | Sticker đi theo tay | Task |
| T-15 | S3 | Vị trí quyết định vào vùng khay | S4 | Sticker mờ đi để báo thả sẽ hủy | D-02, Q-01, Q-10, P-15, P-17 |
| T-16 | S4 | Vị trí quyết định ra khỏi vùng khay | S3 | Bỏ báo hủy nếu đang mờ | D-02, Q-01, Q-10 |
| T-17 | S3 | Nhấc tay khi sticker ở trong phòng | S5 | Đặt đúng chỗ sticker đang hiện, không nhảy về dưới ngón tay | Task, Q-01 |
| T-18 | S3 | Nhấc tay khi sticker ở nền trời | S5 | Giữ sticker ở đó | D-02 |
| T-19 | S4 | Nhấc tay | S6 | Bỏ sticker đang kéo | D-02 |
| T-20 | S3, S4, S7 | Gián đoạn | S6 | Bỏ sticker đang kéo | Q-05 |
| T-21 | S1, S2, S3, S4, S7 | Thêm ngón tay khác chạm màn hình | Giữ nguyên | Bỏ qua ngón mới đến khi nó được nhấc lên | Q-04 |
| T-22 | S5 | Tự động | S0 | Tính thứ tự trước/sau (mục 2.1), chọn sticker vừa đặt thay cho lựa chọn cũ. Sticker vẫn còn trong khay để lấy tiếp | D-03, D-09, Q-03, Q-07 |
| T-23 | S6 | Tự động | S0 | Phòng, thứ tự và lựa chọn trước đó giữ nguyên | D-02, Q-07 |
| T-24 | X1 | Người chơi đồng ý và `rewarded-unlock` báo đã mở khóa | S5 | Đặt sticker vừa chạm, cùng cách với chạm nhanh | GD mục 5, Q-06, Q-09 |
| T-25 | X1 | Người chơi từ chối, hoặc `rewarded-unlock` báo lỗi hay không được thưởng | S0 | Đóng popup, phòng không đổi. Từ chối thì không chiếu quảng cáo | GD mục 5, Q-09 |
| T-26 | S7 | Nhấc tay khi chưa vượt ngưỡng kể từ lúc bật lên | S6 | Sticker về khay, không mờ. Áp dụng cả khi tâm sticker nổi đã ở ngoài khay | Q-14 |
| T-27 | S7 | Vượt ngưỡng theo bất kỳ hướng nào | S3 hoặc S4 | Sticker đi theo tay, khay không cuộn. Chọn S3 hay S4 theo vị trí quyết định. Nếu vào S4 thì chỉ mờ khi sticker đã rời khay, gồm cả trường hợp vừa bật lên mà tâm đã ở ngoài khay | Q-01, Q-02, Q-10, P-17 |

Luôn đúng:

- Một lần chạm hoặc kéo thêm tối đa một sticker.
- Sticker đã bật lên thì không còn là chạm nhanh. Đưa về và thả trên khay là hủy.
- Đã cuộn thì không thành lấy sticker, đã lấy thì không thành cuộn, cho đến khi nhấc tay.
- Không có thao tác nào làm sticker trong khay hết hoặc biến mất (D-03).

### 2.1. Thứ tự trước/sau khi vừa đặt (D-09, Q-03, Q-13)

- **R-1:** Sticker có mép dưới thấp hơn thì nằm trước. Bằng nhau thì sticker đặt sau nằm trước.
- **R-2:** Nếu chân (điểm giữa mép dưới) của sticker vừa thả nằm trên hình một sticker khác thì nó luôn nằm trước sticker đó, kể cả khi vật vừa thả là thảm hoặc tranh. Ví dụ: cốc đặt trên sofa.
- **R-3:** Đồ treo tường và đồ nằm phẳng như thảm nằm sau đồ đứng, khi chân sticker vừa thả không nằm trên hình sticker kia.

"Nằm trên hình" ở R-2 và R-3 tính theo phần nhìn thấy của sticker kia, bỏ vùng trong suốt (P-09).

Đặt sticker mới chỉ chèn nó vào, thứ tự giữa các sticker cũ giữ nguyên (P-08).

Khi các quy tắc cho kết quả khác nhau, ưu tiên R-2, rồi R-3, rồi R-1.

Trường hợp vòng ba sticker: R-2 thắng, sticker có chân nằm trên sticker khác được xếp ngay trước sticker đó. Ví dụ: cốc trước sofa (R-2), sofa trước ghế và ghế trước cốc (R-1). Kết quả từ trước ra sau là cốc, sofa, ghế. Chỉ khi có vòng mới cần xếp "ngay trước". Bình thường, sticker vẫn so với các sticker còn lại theo R-1 và R-3.

Vì giữ thứ tự cũ, có khi sticker mới không có vị trí nào thỏa hết quy tắc. Khi đó (P-13):

1. Giữ nguyên thứ tự giữa các sticker cũ.
2. Thỏa R-2 của sticker mới trước.
3. Sau đó xếp sticker mới sau mọi sticker cần nằm trước nó theo R-3 và R-1, miễn là không trái bước 2.

Ví dụ: cốc đã nằm trước sofa, nay thả ghế có mép dưới cao hơn sofa nhưng thấp hơn cốc, chân ghế không nằm trên hình sticker nào. R-1 muốn ghế sau sofa và trước cốc, không thể thỏa cả hai. Ghế xếp sau sofa, nên thứ tự từ trước ra sau là cốc, sofa, ghế.

## 3. Các trường hợp ngoại lệ

| # | Tình huống | Xử lý | Căn cứ |
|---|---|---|---|
| E-01 | Đang kéo, ngón tay trên khay nhưng tâm sticker đã ở trong phòng | Giữ, vì xét theo sticker. Chưa kéo thì theo E-23 | Q-01 |
| E-02 | Ngón tay trong phòng nhưng sticker ở nền trời | Giữ | D-02 |
| E-03 | Tâm sticker nằm đúng ranh giới khay (mép trên của khay) | Giữ | Q-01, P-15 |
| E-04 | Ngón thứ hai chạm, kéo hoặc pinch khi đang kéo sticker | Bỏ qua, sticker tiếp tục theo ngón đầu | Q-04 |
| E-05 | Nhấc ngón đầu khi ngón hai còn trên màn hình | Kết thúc theo ngón đầu. Ngón hai không tiếp quản | Q-04 |
| E-06 | Chạm khay khi ngón khác đang thao tác trong phòng | Bỏ qua chạm ở khay | Q-04 |
| E-07 | Chạm liên tục vào một hoặc nhiều sticker | Mỗi lần chạm hoàn tất thêm đúng một sticker. Giữa phần phòng đang nhìn thấy chưa có sticker trùng khít (hai tâm trùng nhau, không xét loại hay kích thước) thì đặt vào đó. Đã có thì đặt vào vị trí ngẫu nhiên, cách tâm mọi sticker khác ít nhất khoảng tối thiểu. Không tìm được chỗ đủ khoảng cách thì chọn chỗ thoáng nhất trong các vị trí đã thử, ưu tiên vị trí chứa được cả hình sticker. Tâm sticker luôn nằm trong phần phòng đang nhìn thấy, không ra nền trời, không sau khay | D-03, Q-06, P-11, P-12, P-14, P-16, P-19, P-20, P-21, P-22 |
| E-08 | Chạm liên tục vào sticker khóa | Chỉ mở một popup, bỏ qua chạm tiếp theo ở khay đến khi `rewarded-unlock` trả kết quả | Q-09 |
| E-09 | Chuyển app, cuộc gọi chiếm màn hình, khóa màn hình, phím/cử chỉ Back hoặc hệ thống hủy cảm ứng | Hủy. Quay lại thì ở S0, không còn sticker lơ lửng | Q-05 |
| E-10 | Thông báo hiện lên nhưng game vẫn nhận cảm ứng | Tiếp tục kéo bình thường | Q-05 |
| E-11 | Gián đoạn ngay sau khi đã thả | Sticker đã đặt được giữ. Lưu thuộc `save-room` | Q-05 |
| E-12 | Kéo ra mép hoặc ngoài màn hình | Tâm sticker luôn nằm trong màn hình. Nhấc tay thì xét theo tâm sticker | Q-01, Q-11 |
| E-13 | Thả lên nút giao diện trong vùng phòng | Đặt sticker nằm dưới nút, không kích hoạt nút | Q-12 |
| E-14 | Ảnh chưa tải xong | Chưa lấy được, khay vẫn cuộn được. Tải xong giữa lúc đang nhấn thì không tự bật lên, phải chạm lại. Sticker khóa cũng chỉ báo đang tải, tải xong mới hiện huy hiệu video | Q-08, A-02 |
| E-15 | Ảnh tải lỗi | Không đặt sticker trống, không popup. Chạm để tải lại, các sticker khác vẫn dùng được. Sticker khóa cũng chỉ báo lỗi, tải xong mới hiện huy hiệu video | Q-08, A-02 |
| E-16 | Phòng đang zoom, dùng kéo thả | Sticker nằm đúng chỗ nhìn thấy lúc thả. Phòng không tự zoom hoặc pan | Q-06 |
| E-17 | Phòng đang zoom, dùng chạm nhanh | Vào giữa phần phòng đang nhìn thấy, không tính nền trời. Chỗ đó đã có sticker trùng khít thì vào vị trí ngẫu nhiên theo E-07, tâm vẫn nằm trong phần này | Q-06, P-12, P-16, P-18, P-19, P-20, P-21 |
| E-18 | Thả chồng lên sticker khác | Vẫn đặt, thứ tự theo mục 2.1 | D-09, Q-03 |
| E-19 | Phòng có rất nhiều sticker | Hiện không chặn. Có giới hạn hay không chờ D-04 | D-04 |
| E-20 | Thả sticker có chân nằm trên hình sticker khác, như cốc trên sofa | Nằm trước sticker đó, dù mép dưới cao hơn | Q-03 |
| E-21 | Thả thảm hoặc đồ treo tường có chân nằm trên hình một đồ đứng | Vật vừa thả nằm trước, có thể che đồ đứng. Người chơi chỉnh lại bằng nút đổi lớp | Q-13 |
| E-22 | Ba sticker có thứ tự tạo thành vòng, hoặc sticker mới không có vị trí thỏa hết quy tắc | Giữ thứ tự cũ, R-2 của sticker mới thắng, xem mục 2.1 | Q-13, P-08, P-13 |
| E-23 | Giữ đến khi sticker bật lên rồi nhấc tay ngay | Hủy, về khay, không mờ, dù tâm sticker nổi đang ở đâu | Q-14 |
| E-24 | Vuốt nhanh từ khay lên phòng, không giữ | Là cuộn, không lấy sticker | Q-02 |

## 4. Điểm nối với tính năng khác

| Tính năng | Điểm nối |
|---|---|
| `select-move` | Nhận sticker vừa đặt ở trạng thái đang chọn (Q-07). Thứ tự trước/sau sau khi di chuyển sticker thuộc tính năng này. Nên dùng chung quy tắc vùng khay (Q-01) cho thao tác kéo xuống khay để xóa |
| `edit-sticker` | Chỉnh thêm thứ tự sau khi hệ thống tự tính (D-09). Sau khi người chơi đổi lớp bằng tay, có thể không còn chỗ chèn sticker mới thỏa cả R-1 và R-3 mà vẫn giữ thứ tự cũ (P-08). Khi đó chèn theo P-13 |
| `undo` | S5 là một thay đổi của phòng. S6 không phải thay đổi |
| `save-room` | Chỉ S5 làm phòng thay đổi. Sticker đang kéo chưa thuộc về phòng |
| `zoom-pan` | Cung cấp phần phòng đang nhìn thấy, không gồm nền trời (P-16) và phần phòng bị khay che (P-19) |
| `sticker-tray` | Nhận thao tác cuộn (S2). Cung cấp sticker cùng trạng thái dùng được, khóa, đang tải hoặc lỗi. Hình trong ô khay được phóng to cho dễ nhìn, cỡ hình xem lại khi làm tính năng này (P-23) |
| `rewarded-unlock` | Nhận sticker khóa vừa chạm hoặc kéo, hiện popup hỏi, chỉ chiếu quảng cáo khi người chơi đồng ý, trả về đã mở hoặc không mở |
| `hold-hint` | Hướng dẫn "nhấn giữ để kéo" cho lần chơi đầu, dựa trên thao tác giữ ở T-07 |

Ngoài MVP: cốc trên sofa đi theo khi kéo sofa.

**Lưu ý cho spec:** trẻ em có thể không biết cần nhấn giữ để kéo sticker. Người dùng đã chốt có hướng dẫn cho lần chơi đầu, làm riêng ở `hold-hint` ngay sau tính năng này (P-02). Flow này không gồm phần đó.

## 5. Câu hỏi

### 5.1. Đã chốt (người dùng, 2026-12-28)

| ID | Quyết định |
|---|---|
| Q-01 | Khi đang kéo, tâm của sticker đang hiện quyết định giữ hay hủy. Tâm trong khay thì hủy, còn lại hoặc đúng ranh giới thì giữ |
| Q-02 | Giữ để lấy, vuốt để cuộn. Nhấc tay trước thời gian giữ và chưa vượt ngưỡng: chạm nhanh. Vượt ngưỡng trước thời gian giữ, theo bất kỳ hướng nào: cuộn khay đến khi nhấc tay. Đủ thời gian giữ khi chưa vượt ngưỡng: sticker bật lên, kéo hướng nào cũng được. Trị số chốt khi thử trên máy thật |
| Q-03 | Thứ tự trước/sau theo R-1, R-2, R-3 ở mục 2.1. Đang kéo thì hiện trên mọi sticker, thả ra mới tính |
| Q-04 | Chỉ ngón đầu tiên có tác dụng, kể cả khi ngón thứ hai tạo thành pinch |
| Q-05 | Bị gián đoạn khi đang kéo thì hủy |
| Q-06 | Chạm nhanh đặt vào giữa phần phòng đang nhìn thấy, lệch nhẹ nếu trùng khít sticker khác (phần lệch nhẹ đã thay bằng P-20). Kích thước mặc định theo phòng, hiển thị theo mức zoom hiện tại |
| Q-07 | Đặt xong thì tự chọn sticker, cho cả chạm và kéo, thay lựa chọn cũ. Hủy thì giữ lựa chọn cũ. Theo D-01, pinch ngay sau đó sẽ resize sticker |
| Q-08 | Ô sticker báo đang tải hoặc lỗi. Chưa lấy được nhưng vẫn cuộn được. Lỗi thì chạm để tải lại, không popup |
| Q-09 | Chạm hoặc kéo sticker khóa rồi nhấc tay thì mở popup hỏi có đồng ý xem quảng cáo không. Đồng ý mới chiếu. Từ chối thì đóng popup, phòng không đổi. Cuộn qua thì không mở gì |
| Q-10 | Báo trước bằng cách làm mờ sticker khi thả sẽ hủy, nhưng chỉ sau khi sticker đã rời khay ít nhất một lần |
| Q-11 | Tâm sticker luôn nằm trong màn hình |
| Q-12 | Thả lên nút thì vẫn đặt, sticker nằm dưới nút, nút không kích hoạt |
| Q-13 | Vật vừa thả lên hình đồ khác thì nằm trước, kể cả thảm và tranh. R-2 thắng R-3, và thắng trong trường hợp vòng ba sticker |
| Q-14 | Giữ đến khi sticker bật lên rồi nhấc tay ngay mà không kéo: hủy, về khay |
| Q-15 (P-01) | Chạm khi khay còn trôi chỉ dừng khay, không lấy sticker. Đây là ngoại lệ của chạm nhanh ở Q-02 |
| P-02 | Có hướng dẫn "nhấn giữ để kéo" cho lần chơi đầu, làm riêng ở `hold-hint` |
| P-03 | "Không kéo" ở Q-14 nghĩa là chưa vượt ngưỡng kể từ lúc sticker bật lên |
| P-04 | Sticker bật lên mà chưa kéo thì nhấc tay là hủy, dù tâm sticker đã ở ngoài khay (Q-14 thắng Q-01) |
| P-05 | "Xếp ngay trước" ở Q-13 chỉ áp dụng khi có vòng |
| P-06 | Đã thay bằng P-20. Trước đây: chạm nhanh trùng khít bất kỳ sticker nào thì lệch tiếp đến khi không trùng khít sticker nào |
| P-07 | Sticker vừa khóa vừa chưa dùng được ảnh thì xử lý theo T-05. Chưa mở popup đến khi ảnh dùng được |
| P-08 | Đặt sticker mới chỉ chèn nó vào, giữ nguyên thứ tự giữa các sticker cũ |
| P-09 | "Nằm trên hình" ở R-2 tính theo phần nhìn thấy, bỏ vùng trong suốt |
| P-11 | "Trùng khít" là hai tâm trùng nhau, không xét loại hay kích thước |
| P-12 | Tâm sticker chạm nhanh luôn nằm trong phần phòng đang nhìn thấy. Phần "đến mép thì lệch theo hướng khác" đã thay bằng P-20 |
| P-13 | Sticker mới không có vị trí thỏa hết quy tắc: giữ thứ tự cũ, thỏa R-2 của sticker mới trước, sau đó xếp nó sau mọi sticker cần nằm trước nó. Ví dụ ở mục 2.1 ra cốc, sofa, ghế |
| P-14 | Tâm sticker là tâm phần nhìn thấy, tính cả viền trắng |
| P-15 | Ranh giới khay chỉ là mép trên của khay |
| P-16 | "Phần phòng đang nhìn thấy" không gồm nền trời |
| P-17 | Sticker vừa bật lên mà tâm đã ngoài khay thì coi như đã rời khay. Kéo tâm vào khay sau đó thì sticker mờ đi |
| P-18 | "Giữa phần phòng đang nhìn thấy" là tâm khung chữ nhật bao quanh phần phòng đang nhìn thấy. Nếu điểm đó rơi vào nền trời thì lấy điểm gần nhất trong phòng |
| P-19 | Phần phòng bị khay che không tính là "đang nhìn thấy" |
| P-20 | Thay cách lệch ở Q-06, P-06 và P-12. Giữa phần phòng đang nhìn thấy (P-18) chưa có sticker trùng khít thì chạm nhanh đặt vào đó. Đã có (P-11) thì đặt vào vị trí ngẫu nhiên trong phần phòng đang nhìn thấy, không ra nền trời, không sau khay, cách tâm mọi sticker khác ít nhất một khoảng tối thiểu (tham số, đề xuất 48 dp). Không tìm được chỗ đủ khoảng cách thì chọn chỗ thoáng nhất trong các vị trí đã thử |
| P-21 | Bổ sung P-20: khi chọn vị trí ngẫu nhiên cho chạm nhanh, cả phần nhìn thấy của sticker (tính cả viền trắng) phải nằm trong phần phòng đang nhìn thấy. Sticker quá lớn hoặc không tìm được chỗ như vậy thì quay về quy tắc giữ tâm của P-20. Không áp dụng cho lần đặt vào giữa (P-18) và kéo thả (D-02) |
| P-22 | Phòng đông thì ưu tiên cả hình nằm trong phòng (P-21) hơn khoảng tối thiểu (P-20): chọn chỗ thoáng nhất trong các vị trí chứa được cả hình. Chỉ quay về giữ tâm khi không vị trí nào chứa được cả hình |
| P-23 | Hình trong ô khay được phóng to cho dễ nhìn. Sticker đổi sang đúng kích thước trong phòng khi bật lên khỏi khay. Cỡ hình trong khay xem lại khi làm `sticker-tray` |
| P-24 | Khi chọn vị trí ngẫu nhiên, "cả hình nằm trong phòng" (P-21, P-22) được xét bằng khung chữ nhật bao quanh phần nhìn thấy, tính cả viền trắng |
| A-02 | Sticker vừa khóa vừa đang tải hoặc lỗi chỉ hiện đang tải hoặc lỗi. Tải xong mới hiện huy hiệu video |
| A-04 | Giữ R-1 như hiện tại. Thử trên máy với art đợt 1 rồi quyết định sau |

### 5.2. Còn mở

| ID | Câu hỏi | Chặn gì |
|---|---|---|
| D-04 (P-10) | Giới hạn số sticker mỗi phòng, chờ số đo hiệu năng. Nếu có giới hạn thì cần bổ sung nhánh "phòng đã đầy" vào flow này | Không chặn |
| A-04 | Sau khi thử art đợt 1, R-1 có cần đổi cho đồ dài như sofa không? | Không chặn |
| F-01 | Nếu pan đến mức không còn thấy phần nào của phòng thì chạm nhanh đặt sticker ở đâu? Q-06 và P-12 đều cần có phần phòng đang nhìn thấy | Không chặn, cần trả lời khi thiết kế `zoom-pan` |

## BÀN GIAO
- Đã làm: Thiết kế luồng chạm nhanh và giữ để kéo sticker từ khay vào phòng: sơ đồ, 27 dòng chuyển trạng thái, 24 ngoại lệ, điểm nối với 8 tính năng khác. Đã chốt Q-01 đến Q-15, P-01 đến P-09, P-11 đến P-24, A-02, A-04. Lần cập nhật mới nhất thêm P-24 (cách xét "cả hình nằm trong phòng") vào đầu mục 2 và mục 5.1. Bố cục đã đo cho thấy khi chưa zoom khay không che phòng, nên T-03 giữ nguyên cách đặt vào giữa phòng.
- File: `docs/drag-sticker/flow.md`
- Role sau cần: `docs-writer` giữ `spec.md` khớp với flow này, gồm P-11 đến P-24 và A-02; tham số độ lệch cũ thay bằng khoảng tối thiểu. Khi làm `zoom-pan`, xem lại cách đo 48 dp. Khi làm `sticker-tray`, xem lại cỡ hình trong khay. `qa-tester` thử tình huống ở A-04 (`art.md` mục 5) với art đợt 1. Thời gian giữ và ngưỡng di chuyển là trị số chỉnh được, chốt khi thử trên máy thật. `hold-hint` làm ngay sau tính năng này.
- Câu hỏi còn mở: D-04 (chờ số đo hiệu năng), A-04 (chờ thử trên máy), F-01 (chờ `zoom-pan`). Không câu nào chặn tính năng này.
