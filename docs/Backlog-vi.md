# Backlog TqkLibrary.Wpf.Interop.DirectX

Mục `[Cao]` xếp đầu. Xử lý xong mục nào thì xoá mục đó trong cùng commit với bản sửa.

### [Cao] Callback render ném lỗi một lần là UI thread treo vĩnh viễn ở frame sau

- **Vấn đề**: `QueueHelper` dequeue surface từ hàng AB (`QueueHelper_GetDXGISurface`). Nếu `RenderToDXGI` ném exception thì nhánh `catch` `return` ngay, bỏ qua `QueueHelper_GetSurface9` (bước enqueue surface sang hàng BA) và `QueueHelper_ABProducerEnqueueTexture9` (bước trả surface về hàng AB). Hàng đợi chỉ có `NumSurfaces = 1`, nên lần `RequestRender` sau gọi `m_ABConsumer->Dequeue(..., INFINITE)` và chờ mãi trên UI thread. Hai nhánh `return` khi `QueryInterface`/`GetDesc` lỗi sau lúc dequeue thành công cũng gặp lỗi này.
- **Vị trí**: `src/TqkLibrary.Wpf.Interop.DirectX/SurfaceQueueInteropHelper.cs:217-233`, `src/TqkLibrary.Wpf.Interop.DirectX.Native/Exports.cpp:165-177,197`, `desc.NumSurfaces = 1` ở `Exports.cpp:104`.
- **Vì sao**: doc của `OnRenderDelegate` (`D3D11Image.cs:22-26`) hứa là "bỏ qua frame đó và chạy tiếp", nhưng thực tế ứng dụng đứng hình. Sau khi dequeue, mọi đường thoát đều phải trả surface về hàng đợi.
- **Ngày ghi**: 2026-11-30.

### [Vừa] Đặt `OnRender = null` không gỡ được callback cũ

- **Vấn đề**: `RenderChanged` chỉ gán `_helper.RenderD2D` khi `NewValue is OnRenderDelegate`; với giá trị `null` thì helper vẫn giữ delegate cũ.
- **Vị trí**: `src/TqkLibrary.Wpf.Interop.DirectX/D3D11Image.cs:53-59`.
- **Vì sao**: muốn tắt render hoặc nhả object renderer (tránh giữ tham chiếu, chặn GC) bằng cách bỏ binding thì vẫn bị gọi tiếp.
- **Ngày ghi**: 2026-11-30.

### [Vừa] `InitSurfaces` lỗi giữa chừng làm rò queue/producer/consumer

- **Vấn đề**: `InitSurfaces` tạo lần lượt `m_ABQueue`, `m_BAQueue` và 4 producer/consumer; bước nào lỗi thì `goto Cleanup` mà không giải phóng những thứ đã tạo, và `m_areSurfacesInitialized` vẫn là `false`. Phía C#, `CleanupD3D` chỉ gọi `CleanupSurfaces` khi cờ đó là `true`, nên các con trỏ đã tạo bị bỏ qua, và lần `InitSurfaces` sau ghi đè lên chúng.
- **Vị trí**: `src/TqkLibrary.Wpf.Interop.DirectX.Native/Exports.cpp:118-144`, `src/TqkLibrary.Wpf.Interop.DirectX/SurfaceQueueInteropHelper.cs:122-133`.
- **Vì sao**: khi lỗi tạm (device lost, kích thước không hợp lệ) xảy ra lặp lại thì rò COM object D3D9/D3D10 và bộ nhớ GPU. Nên cho `CleanupD3D` luôn gọi `CleanupSurfaces` (hàm này đã an toàn với con trỏ null).
- **Ngày ghi**: 2026-11-30.

### [Thấp] `SetDllDirectory` (DEBUG) khai báo sai calling convention và ném lỗi trong static ctor

- **Vấn đề**: P/Invoke `Kernel32.SetDllDirectory` khai báo `CallingConvention.Cdecl`, trong khi hàm thật là `stdcall`; chạy x86 sẽ lệch stack. Ngoài ra static ctor ném `InvalidOperationException` nếu gọi thất bại, nên mọi lệnh gọi native đều ra `TypeInitializationException`.
- **Vị trí**: `src/TqkLibrary.Wpf.Interop.DirectX/NativeWrapper.cs:16-35`.
- **Vì sao**: chỉ ảnh hưởng bản DEBUG, nhưng gây khó khi debug x86.
- **Ngày ghi**: 2026-11-30.

### [Thấp] Field `m_shouldSkipRender` không bao giờ được bật

- **Vấn đề**: cờ được kiểm trong `QueueHelper` nhưng cả C# lẫn native đều không có chỗ nào gán `true`.
- **Vị trí**: `src/TqkLibrary.Wpf.Interop.DirectX/SurfaceQueueInterop.cs:35`, `src/TqkLibrary.Wpf.Interop.DirectX/SurfaceQueueInteropHelper.cs:210`.
- **Vì sao**: code chết, dễ khiến người đọc tưởng đã có cơ chế bỏ render khi front buffer không còn dùng được.
- **Ngày ghi**: 2026-11-30.

### [Thấp] Chưa có test tự động

- **Vấn đề**: repo chỉ có `samples/`, không có project test.
- **Vị trí**: `src/`.
- **Vì sao**: lỗi treo ở mục `[Cao]` tái hiện được bằng một test render offscreen với callback ném exception.
- **Ngày ghi**: 2026-11-30.
