# Backlog TqkLibrary.Wpf.Interop.DirectX

Mục `[Cao]` xếp đầu. Xử lý xong mục nào thì xoá mục đó trong cùng commit với bản sửa.

### [Thấp] `Dequeue(..., INFINITE)` và `Flush` bỏ qua kết quả có thể chờ mãi

- **Vấn đề**: `QueueHelper_GetDXGISurface` dequeue với `INFINITE`; nhánh phục hồi `pUnkDXGISurface == 0` chỉ chạy khi Dequeue trả lỗi, nếu consumer chờ semaphore thì UI treo. Kết quả `Flush` (Exports.cpp ~200, ~236) cũng bị bỏ qua. Nên dùng timeout hữu hạn và trả hr của Flush.
- **Vị trí**: `src/TqkLibrary.Wpf.Interop.DirectX.Native/Exports.cpp` (`QueueHelper_GetDXGISurface`, ~200, ~236).
- **Vì sao**: phòng treo UI nếu hàng AB cạn vì lý do khác.
- **Ngày ghi**: 2026-12-06.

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
- **Vì sao**: các lỗi ở đường render (vd callback ném exception làm surface kẹt ngoài hàng đợi, đã sửa 2026-12-06) chỉ kiểm được bằng tay; nên có test render offscreen (cần GPU + WPF) để chặn hồi quy.
- **Ngày ghi**: 2026-11-30.
