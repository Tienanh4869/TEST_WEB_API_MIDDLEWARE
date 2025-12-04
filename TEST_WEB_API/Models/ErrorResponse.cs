namespace TEST_WEB_API.Models
{
    public class ErrorResponse
    {
        public bool Success { get; set; } = false;    // để đánh dấu lỗi
        public string ErrorCode { get; set; } = "";    // NOT_FOUND, INVALID_DATA, ...
        public string Message { get; set; } = "";      // thông báo lỗi
        public object? Details { get; set; }           // chi tiết nếu cần
    }
}
