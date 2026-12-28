# Art: Kéo sticker từ khay vào phòng (`drag-sticker`)

Nguồn: `docs/drag-sticker/spec.md` (Approved), `docs/game-design.md` (Approved, viết tắt GD), `docs/ai-art-tools.md`.

Mục 1 là style guide **dùng chung cho cả game**. Các `art.md` sau chỉ dẫn lại, không viết lại. Chưa có ảnh nào được tạo, nên số đo và màu dưới đây là quy chuẩn ban đầu, chốt sau khi người dùng chọn style từ 10 sticker thử.

## 1. Style guide

### 1.1. Tinh thần

Ấm, mềm, gọn, như tranh màu bột trong sách thiếu nhi. Trẻ 8 tuổi nhận ra ngay từng món khi sticker còn nhỏ trong khay, người lớn không thấy quá trẻ con.

- Hình khối to, góc bo tròn, ít chi tiết vụn. Đồ nhỏ (cốc, bánh) được phóng to hơn đời thật để dễ nhìn.
- Tối đa 3 màu chính mỗi sticker, mỗi màu 3 sắc độ: sáng, vừa, tối.
- Nét trong hình là màu đậm hơn của chính vùng đó, dày 3-4 px ở kích thước cuối. Không dùng nét đen.
- Vân cọ rất nhẹ. Không gradient bóng, không ảnh thật, không render 3D nhựa.
- Không chữ, số, logo. Đồng hồ dùng vạch thay số.
- Kính và nước vẽ đục, không để bán trong suốt (lý do ở mục 1.5).

### 1.2. Góc nhìn

| Mục | Quy chuẩn |
|---|---|
| Phép chiếu | Isometric 2:1, trực giao, không điểm tụ |
| Camera | Nhìn xuống 30°, xoay 45° so với tường |
| Cạnh nằm ngang của đồ | Nghiêng **26,57°** so với phương ngang của ảnh (đi ngang 2 px thì lên hoặc xuống 1 px) |
| Cạnh đứng | Luôn thẳng đứng |
| Hình tròn nằm ngang (miệng cốc, chậu) | Elip rộng gấp 2 lần cao, trục dài nằm ngang |
| Dung sai khi kiểm tra | ±2° |

**Hướng mặc định: mặt trước quay về phía dưới bên trái**, tức là đồ dựa lưng vào **tường phải**.

- Cạnh dài của sofa chạy từ trên trái xuống dưới phải, song song với chân tường phải.
- Thấy ba mặt: mặt trên, mặt trước (bên trái ảnh), mặt hông (bên phải ảnh).
- Đồ treo tường nằm trên tường phải: cạnh ngang dốc xuống về bên phải 26,57°, cạnh dọc thẳng đứng.
- Đồ nằm phẳng: là hình bình hành trên mặt sàn, không có bề dày đáng kể.
- Hướng còn lại (dựa tường trái) có nhờ mirror. Không vẽ riêng.

### 1.3. Ánh sáng

- Nguồn sáng từ trên cao, cao 60°, **lệch nhẹ về bên trái**. Mặt trên sáng nhất, rồi mặt trước bên trái, mặt hông bên phải tối nhất.
- **Mirror sẽ lật cả hướng sáng.** Vì vậy hai mặt đứng chỉ chênh khoảng 10% độ sáng, không có vệt nắng, bóng đổ dài hay đốm sáng lệch hẳn một bên.
- Đèn trong phòng không chiếu quầng sáng ra ngoài hình.

### 1.4. Bảng màu

| Vai trò | Màu |
|---|---|
| Kem | `#FFF4E2` |
| Đào | `#F7C7A3` |
| Đất nung | `#D98A6A` |
| Hồng khô | `#E8A5A5` |
| Bơ | `#F6D98B` |
| Xanh xô thơm | `#A9C3A0` |
| Xanh lá đậm | `#6F9A78` |
| Xanh phấn | `#A9C9D9` |
| Gỗ caramel | `#C58F5F` |
| Ca cao (màu tối nhất, thay cho đen) | `#6B4A3A` |
| Tường phải / tường trái | `#EBD0B8` / `#E0C2A8` |
| Sàn | `#D9B48C` |
| Nền trời | `#CFE3EA` |

Tường và sàn đậm hơn màu kem để viền trắng của sticker vẫn nổi.

### 1.5. Viền, bóng và vùng trong suốt

| Mục | Quy chuẩn | Lý do |
|---|---|---|
| Viền trắng | `#FFFFFF`, dày 8 px, thêm bằng xử lý hàng loạt sau khi đưa về đúng kích thước. Nằm trong PNG | Mọi sticker có viền đều nhau |
| Bóng | **Không nằm trong PNG sticker.** Làm trong Unity: đổ thẳng xuống, màu ca cao, đậm khoảng 20% | Bóng trong PNG sẽ bị tính là phần nhìn thấy (P-09) và làm sai mép dưới. Đổ thẳng xuống thì mirror không bị lệch |
| Phần nhìn thấy | Gồm cả viền trắng, không gồm bóng. Đề xuất ngưỡng: alpha từ 50% trở lên | Người chơi thấy viền là một phần sticker |
| Độ đục | Trong hình alpha 100%, chỉ mép ngoài 1-2 px được khử răng cưa | Kiểm tra P-09 không mơ hồ |
| Khe hở bên trong | Khe dưới 16 px tự kín do viền. Khe lớn hơn giữ trong suốt | Khớp với những gì người chơi thấy |
| Mảnh rời | Không có. Mỗi sticker là một khối liền | Dễ chạm, viền sạch |

### 1.6. Pivot và khung ảnh

Áp dụng cho **mọi sticker, cả ba nhóm**, để pivot trùng với chân sticker trong spec:

- Pivot ở `(W/2, 4 px tính từ đáy)`.
- Pixel nhìn thấy thấp nhất, đã tính viền, cách đáy khung đúng **4 px**. Phần này mà sai thì R-1 sai.
- Phần nhìn thấy canh giữa theo chiều ngang, để mirror không làm sticker nhảy chỗ.
- Hai bên và phía trên chừa ít nhất 4 px.
- Mọi mẫu cùng loại dùng chung kích thước khung và pivot. Mẫu nhỏ hơn thì chừa trống phía trên và hai bên, không cắt khung theo từng mẫu.
- Mỗi mẫu nên lấp ít nhất 85% chiều cao và chiều rộng khung.

Với đồ dài như sofa, chân sticker nằm ở giữa mép dưới của khung nên có thể rơi vào phần trong suốt của chính nó. Điều này đúng với định nghĩa trong spec.

### 1.7. Tỉ lệ

Sticker và background dùng chung một tỉ lệ. Đề xuất Pixels Per Unit 100 cho cả hai.

| Kích thước thật | Trong ảnh |
|---|---|
| 1 m theo cạnh sàn | 240 px ngang, 120 px dọc |
| 1 m chiều cao | 294 px |
| Phòng 4 × 4 m, tường cao 2,4 m | Rộng 1920 px, cao 1665 px |

Ảnh được vẽ gấp khoảng 2 lần kích thước hiện trên màn hình rộng 1080 px để còn nét khi zoom.

## 2. Bảng asset

### 2.1. Sticker đợt 1 (10 ảnh)

Pivot của tất cả: `(W/2, 4 px)`. Atlas của tất cả: `atl_cozy_base`.

| Tên | Kích thước (px) | Nhóm R-3 | Dùng để thử |
|---|---|---|---|
| `stk_cozy_sofa_01.png` | 656 × 576 | Đồ đứng | AC-39, AC-42 |
| `stk_cozy_armchair_01.png` | 448 × 512 | Đồ đứng | AC-37, AC-42 |
| `stk_cozy_mug_01.png` | 192 × 192 | Đồ đứng | AC-39, AC-42 |
| `stk_cozy_lamp_01.png` | 256 × 592 | Đồ đứng | AC-78: hai bên thân đèn có nhiều vùng trong suốt |
| `stk_cozy_plant_01.png` | 288 × 400 | Đồ đứng | Hình có mép phức tạp |
| `stk_cozy_cat_01.png` | 224 × 256 | Đồ đứng | Style con vật |
| `stk_cozy_cake_01.png` | 192 × 192 | Đồ đứng | Đồ nhỏ, dễ nhận ra trong khay |
| `stk_cozy_rug_01.png` | 768 × 384 | Đồ nằm phẳng | AC-40, AC-41, AC-78 |
| `stk_cozy_painting_01.png` | 256 × 352 | Đồ treo tường | AC-40, AC-41 |
| `stk_cozy_clock_01.png` | 208 × 256 | Đồ treo tường | Hình tròn trên mặt tường |

Khay dùng lại chính ảnh này, không có thumbnail riêng.

### 2.2. Background và dấu hiệu trên khay (4 ảnh)

| Tên (theo A-01) | Kích thước (px) | Pivot | Atlas |
|---|---|---|---|
| `bg_cozy_room_01.png` | 2048 × 2048 | Giữa ảnh | Không, để riêng |
| `ui_tray_badge_video.png` | 96 × 96 | Giữa ảnh | `atl_ui_common` |
| `ui_tray_state_loading.png` | 144 × 144 | Giữa ảnh, để xoay tại chỗ | `atl_ui_common` |
| `ui_tray_state_error.png` | 144 × 144 | Giữa ảnh | `atl_ui_common` |

Nhóm R-3 không áp dụng cho bảng này.

**Khung dựng background** (gốc tọa độ ở góc trên trái ảnh):

| Điểm | Tọa độ (px) |
|---|---|
| Đỉnh góc tường phía sau | (1024, 192) |
| Chân góc tường phía sau | (1024, 897) |
| Đỉnh tường trái / phải ở mép ngoài | (64, 672) / (1984, 672) |
| Góc sàn trái / phải | (64, 1377) / (1984, 1377) |
| Góc sàn phía trước | (1024, 1857) |

- Background không trong suốt. Tâm ảnh trùng tâm phòng.
- Phòng trống: không cửa sổ, đồ đạc hay đèn, vì đó là phần của sticker.
- Nền trời là màu phẳng `#CFE3EA`, để màu nền camera nối liền khi zoom hoặc pan ra ngoài ảnh.

### 2.3. Cách hiện dấu hiệu trên ô khay

| Trạng thái | Hiển thị |
|---|---|
| Dùng được | Sticker, không có dấu hiệu |
| Khóa, ảnh đã tải xong | Sticker **giữ nguyên độ đậm**, huy hiệu video ở góc trên phải ô. Không làm mờ để khỏi nhầm với "sắp hủy" |
| Đang tải (AC-53) | Vòng tải ở giữa ô, xoay chậm, không có hình sticker |
| Lỗi (AC-54) | Biểu tượng tải lại ở giữa ô, đứng yên. Gợi ý rằng chạm vào sẽ tải lại (AC-57) |

Ba dấu hiệu khác nhau cả về hình lẫn màu, không chỉ dựa vào màu. Không dùng đỏ gắt hay hình gây lo lắng.

Sticker vừa khóa vừa đang tải hoặc lỗi chỉ hiện đang tải hoặc lỗi. Ảnh tải xong mới hiện huy hiệu video (A-02).

### 2.4. Atlas và import

- `atl_cozy_base`: tối đa 2048 × 2048, khoảng cách giữa các ảnh 8 px. 10 sticker đợt 1 chiếm khoảng 1/3 diện tích.
- Đề xuất cho bản đầy đủ: sticker miễn phí ở `atl_cozy_base` (có thể thành nhiều trang), mỗi gói khóa một atlas riêng.
- Các ảnh chung một atlas sẽ tải xong hoặc lỗi cùng nhau. Dev cần tính điều này khi làm và thử AC-60.
- Sticker hiện trong khay nhỏ hơn nhiều so với ảnh gốc: nên bật mipmap để không bị răng cưa.

## 3. Prompt

### 3.1. Cách ghép

**Sticker:** `STYLE` + `VIEW` theo nhóm + mô tả riêng + `OUTPUT`. Background và dấu hiệu khay có prompt đầy đủ riêng.

`NEGATIVE` dùng cho công cụ có ô negative prompt. Công cụ không có thì thêm vào cuối dưới dạng `Avoid: ...`.

Giữ nguyên các khối chung giữa các lần tạo. Chỉ dùng ảnh tham chiếu do chính dự án tạo ra.

**STYLE**
```
Cozy storybook illustration of a single object for a decorating game. Hand-painted gouache look with very subtle brush texture, chunky simplified shapes, soft rounded corners, clean readable silhouette, few details. Flat cel-like shading with three tones per color. Thin interior lines in a darker shade of the local color, never black. Warm muted palette: cream #FFF4E2, peach #F7C7A3, terracotta #D98A6A, dusty rose #E8A5A5, butter yellow #F6D98B, sage green #A9C3A0, leaf green #6F9A78, powder blue #A9C9D9, caramel wood #C58F5F, darkest tone cocoa brown #6B4A3A. Soft diffuse light from high above, slightly from the left: top surfaces lightest, left-facing side medium, right-facing side only slightly darker.
```

**VIEW-STANDING** (đồ đứng)
```
Strict 2:1 isometric game-asset view, orthographic projection, no vanishing point, camera looking down at 30 degrees. Horizontal edges run at 26.6 degrees from the image horizontal, vertical edges stay perfectly vertical. The front of the object faces the lower left of the image. The top, the front (on the left) and one side (on the right) are visible. Horizontal circles appear as ellipses twice as wide as tall.
```

**VIEW-FLAT** (đồ nằm phẳng)
```
The object lies completely flat on an invisible floor, seen in strict 2:1 isometric view, orthographic projection, no vanishing point, camera looking down at 30 degrees. Its four edges run at 26.6 degrees from the image horizontal, forming a parallelogram. The longer edges run from upper left to lower right. Almost no thickness.
```

**VIEW-WALL** (đồ treo tường)
```
The object hangs flat on an invisible wall on the right side of an isometric room, seen in strict 2:1 isometric view, orthographic projection, no vanishing point. Its face is turned toward the lower left. Its horizontal edges slope downward to the right at 26.6 degrees, its vertical edges stay perfectly vertical. The wall itself is not drawn.
```

**OUTPUT**
```
One object only, centered, fully visible, not cropped, with generous empty margin. Fully opaque object on a transparent background. No outline around the object, no cast shadow, no ground, no text.
```
Công cụ không hỗ trợ nền trong suốt: thay `on a transparent background` bằng `on a plain flat neutral grey background`, rồi xóa nền.

**NEGATIVE**
```
perspective distortion, vanishing point, front view, side view, top-down view, white sticker border, black outline, drop shadow, cast shadow, floor, wall, room, multiple objects, cropped, text, letters, numbers, logo, watermark, brand, famous character, photorealistic, glossy 3D render, neon colors, glow, transparent glass, floating particles
```

### 3.2. Mô tả riêng từng sticker

| Asset | VIEW | Mô tả riêng |
|---|---|---|
| `stk_cozy_sofa_01` | STANDING | `A plump two-seat sofa in sage green fabric with rounded armrests, a low backrest, two seat cushions and short caramel wood legs. Its long side runs from upper left to lower right, the backrest is at the upper right. The seat is empty.` |
| `stk_cozy_armchair_01` | STANDING | `A round snug armchair in dusty rose fabric with a curved backrest, one thick seat cushion and short caramel wood legs. The backrest is at the upper right. The seat is empty.` |
| `stk_cozy_mug_01` | STANDING | `A chunky cream ceramic mug with one terracotta stripe, filled with hot cocoa and two small marshmallows. The handle points to the lower right. No steam.` |
| `stk_cozy_lamp_01` | STANDING | `A tall slim floor lamp with a butter yellow fabric shade, one straight caramel wood pole and a small round base. The shade is softly warm, with no light rays or halo.` |
| `stk_cozy_plant_01` | STANDING | `A leafy houseplant with a few large rounded leaf-green leaves in a simple terracotta pot. All leaves are connected to the plant.` |
| `stk_cozy_cat_01` | STANDING | `A chubby cream and caramel cat sitting upright with its tail wrapped around its paws, calm happy face, small simple eyes. Its body and face are turned toward the lower left. An ordinary original house cat, no clothes, no collar.` |
| `stk_cozy_cake_01` | STANDING | `A thick slice of strawberry sponge cake with cream layers and one strawberry on top, on a small powder blue plate. The tip of the slice points to the lower left. No fork.` |
| `stk_cozy_rug_01` | FLAT | `A soft rectangular woven rug in cream with a wide terracotta border and a few simple peach diamond shapes. Straight clean edges without fringe.` |
| `stk_cozy_painting_01` | WALL | `A small framed painting with a chunky caramel wood frame. The picture shows a very simple landscape: two rolling sage hills and a pale round sun. No signature.` |
| `stk_cozy_clock_01` | WALL | `A round wall clock with a thick caramel wood rim, cream face, two cocoa brown hands and twelve simple dots instead of numbers. The circle is foreshortened to follow the slope of the wall.` |

### 3.3. Background `bg_cozy_room_01`

Tạo ảnh vuông, sau đó chỉnh hình khối theo khung dựng ở mục 2.2. AI hiếm khi vẽ đúng tọa độ, nên coi kết quả là chất liệu cho tường và sàn.

```
Cozy storybook illustration of an empty isometric room, cutaway diorama view. Hand-painted gouache look with very subtle brush texture, flat simple shading. Strict 2:1 isometric, orthographic projection, no vanishing point, camera looking down at 30 degrees. Exactly two plain walls meeting at a vertical back corner in the center of the image, and one diamond-shaped floor twice as wide as tall. Left wall warm beige #E0C2A8, right wall slightly lighter beige #EBD0B8, a thin cream baseboard along both walls. Light wooden plank floor #D9B48C with low-contrast plank lines parallel to the right wall. Even soft light, no light patches, no shadows. The room is completely empty and centered, surrounded on all sides by a plain flat pale blue background #CFE3EA. Square image.
```

Negative:
```
furniture, window, door, curtains, lamp, plants, people, animals, rug, picture frames, ceiling, third wall, perspective distortion, vanishing point, sun rays, strong shadows, busy wallpaper, high-contrast wood grain, clouds, text, logo, watermark, photorealistic, glossy 3D render
```

### 3.4. Dấu hiệu trên khay

Ba hình này đơn giản, nên ưu tiên vẽ vector để mép sắc và vòng tải xoay đúng tâm. Prompt dưới đây để lấy ý tưởng hoặc làm bản tạm.

`ui_tray_badge_video`
```
Simple flat mobile game icon, front view: a rounded square badge in leaf green #6F9A78 with a thick cream #FFF4E2 border and one bold cream video play triangle in the center. Soft rounded corners, no gradient, no shadow, readable at very small size. Centered on a transparent background. No text.
```

`ui_tray_state_loading`
```
Simple flat mobile game loading icon, front view: eight round dots arranged evenly in a perfect circle, fading in steps from caramel #C58F5F to pale peach #F7C7A3. Perfectly centered, no gradient inside dots, no shadow, transparent background. No text.
```

`ui_tray_state_error`
```
Simple flat mobile game retry icon, front view: one thick circular arrow with rounded ends in cocoa brown #6B4A3A on a round butter yellow #F6D98B disc. Friendly and calm, no gradient, no shadow, readable at small size. Centered on a transparent background. No text.
```

Negative chung:
```
isometric, perspective, 3D render, glossy, text, letters, logo, watermark, brand, red warning sign, skull, sad face, coins, exclamation mark, extra elements
```

### 3.5. Xử lý sau khi tạo

1. Tạo ảnh cạnh dài ít nhất 1024 px. Loại ảnh sai góc trước tiên, đừng cố sửa.
2. Xóa nền, bỏ bóng và mảnh rời.
3. Thu nhỏ cho vừa khung ở mục 2.1, trừ 12 px mỗi cạnh cho viền và lề.
4. Thêm viền trắng 8 px hàng loạt.
5. Canh theo mục 1.6, xuất PNG RGBA.

**Kiểm tra:**
- [ ] Đặt lên background: cạnh đồ song song với chân tường phải (±2°).
- [ ] Mirror rồi đặt sát tường trái: vẫn khớp, ánh sáng không lạ mắt.
- [ ] Pixel nhìn thấy thấp nhất cách đáy khung đúng 4 px, hình canh giữa.
- [ ] Viền đều, không có quầng màu nền cũ.
- [ ] Nhận ra được khi thu còn 96 px.
- [ ] Không chữ lạ, không giống thương hiệu hay nhân vật có bản quyền.
- [ ] Đặt cả 10 sticker cạnh nhau trông như cùng một bộ.

## 4. Đề xuất nội dung MVP (cần người dùng duyệt)

20 loại × 3 mẫu = 60 sticker. Mẫu đánh số `01`, `02`, `03`. Chỉ mẫu `03` có thể bị khóa, nên loại nào cũng có ít nhất 2 mẫu miễn phí. Phần ngoài đợt 1 chưa có prompt và kích thước.

| # | Kind | Đồ | Nhóm R-3 | Miễn phí | Mẫu `03` |
|---|---|---|---|---|---|
| 1 | `sofa` | Sofa | Đồ đứng | 3 | Miễn phí |
| 2 | `armchair` | Ghế bành | Đồ đứng | 2 | Gói A |
| 3 | `bed` | Giường | Đồ đứng | 2 | Gói B |
| 4 | `table` | Bàn thấp | Đồ đứng | 2 | Gói A |
| 5 | `bookshelf` | Kệ sách | Đồ đứng | 3 | Miễn phí |
| 6 | `lamp` | Đèn đứng | Đồ đứng | 2 | Gói B |
| 7 | `plant` | Cây chậu | Đồ đứng | 3 | Miễn phí |
| 8 | `cat` | Mèo | Đồ đứng | 2 | Gói C |
| 9 | `dog` | Chó | Đồ đứng | 2 | Gói C |
| 10 | `mug` | Cốc | Đồ đứng | 2 | Gói A |
| 11 | `cake` | Bánh | Đồ đứng | 2 | Gói A |
| 12 | `books` | Chồng sách | Đồ đứng | 3 | Miễn phí |
| 13 | `cushion` | Gối tựa | Đồ đứng | 2 | Gói B |
| 14 | `plush` | Thú bông | Đồ đứng | 2 | Gói B |
| 15 | `basket` | Giỏ mây | Đồ đứng | 2 | Gói C |
| 16 | `rug` | Thảm | Đồ nằm phẳng | 2 | Gói C |
| 17 | `slippers` | Dép đi trong nhà | Đồ nằm phẳng | 3 | Miễn phí |
| 18 | `painting` | Tranh | Đồ treo tường | 3 | Miễn phí |
| 19 | `clock` | Đồng hồ | Đồ treo tường | 3 | Miễn phí |
| 20 | `window` | Cửa sổ | Đồ treo tường | 3 | Miễn phí |

Tổng: 48 miễn phí, 12 khóa.

| Gói | Tên tạm | 4 sticker |
|---|---|---|
| A | Góc trà chiều | `armchair_03`, `table_03`, `mug_03`, `cake_03` |
| B | Giờ đi ngủ | `bed_03`, `lamp_03`, `cushion_03`, `plush_03` |
| C | Bạn nhỏ trong nhà | `cat_03`, `dog_03`, `basket_03`, `rug_03` |

## 5. Quyết định và câu hỏi mở

### 5.1. Đã chốt (người dùng, 2026-12-28)

| ID | Vấn đề | Quyết định |
|---|---|---|
| A-01 | Quy tắc tên cho asset không phải sticker, và cách đánh số mẫu | `bg_<theme>_<name>_<variant>.png`, `ui_<area>_<name>.png`, `atl_<group>`. Mẫu dùng hai chữ số |
| A-02 | Sticker vừa khóa vừa đang tải hoặc lỗi thì hiện gì | Chỉ hiện đang tải hoặc lỗi. Ảnh tải xong mới hiện huy hiệu video, vì trước đó chạm vào không mở popup (P-07) |
| A-04 | R-1 so mép dưới nên có thể sai với đồ dài. Ví dụ: cốc đặt dưới sàn, ngay trước **đầu trái** của sofa. Chân cốc không nằm trên hình sofa, mép dưới cốc lại cao hơn mép dưới sofa tới khoảng 200 px, nên sofa che mất phần cốc chồng lên nó | Giữ spec, thử trên máy với art đợt 1 rồi quyết định sau. Giữ đồ dài không quá 1,8 m để giảm lỗi. Nếu thử thấy khó chịu, hướng sửa có thể xét là cho đồ dài so theo đường chân trước. Dev nên tách phần so thứ tự để dễ đổi |

### 5.2. Còn mở

| ID | Câu hỏi | Đề xuất | Chặn gì |
|---|---|---|---|
| A-03 | Duyệt danh sách 20 loại và 3 gói ở mục 4? | Duyệt như mục 4 | Làm art sau đợt 1, không chặn đợt 1 |

## BÀN GIAO
- Đã làm: Style guide dùng chung cho cả game; quy chuẩn và prompt cho 14 asset đợt 1 (10 sticker, 1 background, 3 dấu hiệu khay); đề xuất 20 loại đồ và 3 gói khóa cho MVP. Ghi quyết định A-01, A-02, A-04 người dùng chốt ngày 2026-12-28. Chưa tạo ảnh.
- File: `docs/drag-sticker/art.md`
- Role sau cần:
  - **Người dùng hoặc artist:** kiểm tra license thương mại của công cụ tạo ảnh **trước khi** tạo ảnh dùng trong game, gồm gói đang dùng, quyền dùng ảnh trong game có quảng cáo và quyền dùng ảnh để train style. Không dùng ảnh từ gói free của Scenario hoặc Recraft. Lưu công cụ, gói, ngày tạo và prompt của từng ảnh. Tạo 10 sticker, chọn style rồi mới làm tiếp.
  - **`unity-developer`:** pivot `(W/2, 4 px)` là chân sticker. Nhóm R-3 gán theo kind (mục 2.1). Bóng tách khỏi ảnh, phải mờ cùng sticker và không tính vào phần nhìn thấy. uGUI `Image` không tự canh theo pivot của sprite. Trong lúc chờ art, dùng hình tạm đúng tên, kích thước và pivot. Hình báo sticker đang được chọn (AC-35) chưa có ở đây, thuộc `select-move`; tạm dùng dấu hiệu đơn giản.
    Ô khay hiện dấu hiệu theo A-02. Tách phần so thứ tự của R-1 để dễ đổi sau khi thử A-04.
  - **`qa-tester`:** art đợt 1 đủ ba nhóm R-3 để thử AC-37 đến AC-43, AC-77, AC-78. Thử thêm tình huống ở A-04 trên máy và ghi lại kết quả để người dùng quyết định.
  - **`docs-writer`:** thêm A-02 vào spec vì spec chưa nói tới trường hợp này. A-04 giữ nguyên spec, chỉ sửa nếu người dùng quyết định đổi sau khi thử trên máy.
  - **Phiên chính hoặc người dùng:** thêm quy tắc tên A-01 vào `CLAUDE.md`. Role Art không sửa file đó.
- Câu hỏi còn mở: A-03 (20 loại đồ và 3 gói).
