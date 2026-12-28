# RoomDecor2D

Game sticker cozy: chọn phòng, kéo sticker vào, di chuyển / resize / mirror / đổi lớp / đổi mẫu. Không timer, không điểm. Xoay tự do không nằm trong MVP (D-08 trong `docs/game-design.md`).

**Tech:** Unity 6000.7.1f1, URP 2D, uGUI, Input System, Addressables. Android, màn hình dọc.

**Người chơi:** từ 8 tuổi trở lên, thích nghệ thuật và trang trí. Có trẻ em nên phải theo chính sách Families của Google Play.

## Tài liệu chung (mọi role đọc trước khi làm)

- `docs/game-design.md`: phạm vi, thứ tự tính năng, quy tắc mở khóa bằng quảng cáo, các quyết định D-xx đã duyệt.
- `docs/reference-cornerlet.md`: ghi chú game tham khảo. Chỉ để tham khảo, không phải spec.
- `docs/ai-art-tools.md`: công cụ và quy trình làm art bằng AI (role Art).

## Quy tắc chung (mọi role)

- Chỉ làm phần việc của role mình.
- Spec trong `docs/` là nguồn đúng duy nhất. Thiếu hoặc mâu thuẫn thì hỏi, không tự đoán.
- Mỗi lần chỉ làm một tính năng.
- Muốn đổi hành vi: sửa spec trước, rồi mới sửa code.
- Trả lời và viết tài liệu bằng tiếng Việt. Tên trong code, folder, GameObject, asset bằng tiếng Anh.

## Coding convention

BẮT BUỘC đọc `docs/CodingConvention.md` trước khi tạo hoặc sửa C#, scene, prefab. Áp dụng riêng cho dự án này:

- Root namespace: `RoomDecor2D` (thay cho `Project_Name`).
- Nội dung game nằm trong `Assets/_Project/` (`Scripts`, `Prefabs`, `Scenes`, `Art`...). Đường dẫn `Assets/Prefabs/...` trong convention hiểu là `Assets/_Project/Prefabs/...`.
- KHÔNG dùng toán tử ternary. Quy tắc này thay cho dòng "Prefer ternary" ở mục 2 của convention.
- Mirror sticker không dùng scale âm (mục 4.1): dùng `SpriteRenderer.flipX`, hoặc xoay trục Y nếu là uGUI `Image` vì `Image` không có `flipX`.
- Tên file art: sticker `stk_<theme>_<kind>_<variant>.png`, background `bg_<theme>_<name>_<variant>.png`, UI `ui_<area>_<name>.png`, atlas `atl_<group>`. `<variant>` là hai chữ số, ví dụ `01`.

## Luồng làm việc

Game Flow → Docs (spec) → **[duyệt]** → Art + Code → QA → **[duyệt]** → cập nhật Docs

Các role không nhớ việc của nhau nên giao tiếp qua file trong `docs/<feature>/` (tên feature viết kebab-case, ví dụ `drag-sticker`):

| Role | Subagent | Đọc | Ghi |
|---|---|---|---|
| Game Flow | `game-flow` | yêu cầu của người dùng | `flow.md` |
| Docs | `docs-writer` | `flow.md`, sau QA thêm `dev.md`, `test.md` | `spec.md` |
| Art | `art-director` | `spec.md` | `art.md` |
| Code Logic | `unity-developer` | `spec.md`, `art.md` | code trong `Assets/_Project/`, `dev.md` |
| QA | `qa-tester` | `spec.md`, `dev.md` | `test.md` |

Mỗi role chỉ ghi file của mình. Cần đổi file của role khác thì nêu trong BÀN GIAO.

### Chốt duyệt

Dừng lại và chờ người dùng duyệt tại:

1. Sau spec, trước khi làm Art và Code.
2. Trước khi viết code: `unity-developer` trả về danh sách class sẽ tạo/sửa rồi dừng.
3. Sau test, trước khi cập nhật Docs.

Subagent không hỏi trực tiếp người dùng được. Phiên chính chuyển câu hỏi và kế hoạch của subagent cho người dùng, rồi truyền nguyên văn câu trả lời lại cho subagent. Không tự duyệt thay người dùng.

### BÀN GIAO

Mọi role kết thúc cả file của mình lẫn câu trả lời bằng:

```
## BÀN GIAO
- Đã làm:
- File:
- Role sau cần:
- Câu hỏi còn mở:
```

## Mẫu giao task

```
ROLE: Code Logic
TASK: Kéo sticker từ khay vào phòng
INPUT: docs/drag-sticker/spec.md, docs/drag-sticker/art.md
DONE KHI: đạt AC-01 đến AC-05
```

Nhận task theo mẫu này thì giao cho subagent tương ứng trong bảng trên. Nếu thiếu file INPUT hoặc spec chưa được duyệt thì báo người dùng, không làm tiếp.
