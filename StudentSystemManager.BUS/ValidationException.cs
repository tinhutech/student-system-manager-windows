namespace StudentSystemManager.BUS;

/// <summary>
/// Lỗi dữ liệu nhập vào (thiếu trường bắt buộc, sai định dạng, trùng mã...).
/// Giao diện bắt ngoại lệ này và hiện Message cho người dùng.
/// </summary>
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message)
    {
    }
}
