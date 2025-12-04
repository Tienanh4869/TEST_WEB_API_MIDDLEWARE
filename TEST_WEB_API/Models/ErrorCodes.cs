namespace TEST_WEB_API.Models
{
    public class ErrorCodes
    {
        // 400 Bad Request
        public const string INVALID_DATA = "INVALID_DATA";       // Dữ liệu đầu vào không hợp lệ
        public const string MISSING_FIELDS = "MISSING_FIELDS";   // Thiếu trường bắt buộc
        public const string INVALID_FORMAT = "INVALID_FORMAT";   // Định dạng không hợp lệ

        // 404 Not Found
        public const string NOT_FOUND = "NOT_FOUND";             // Không tìm thấy tài nguyên

        // 500 Internal Server Error
        public const string SERVER_ERROR = "SERVER_ERROR";       // Lỗi server
        public const string DB_ERROR = "DB_ERROR";               // Lỗi cơ sở dữ liệu
        public const string UNKNOWN_ERROR = "UNKNOWN_ERROR";     // Lỗi không xác định
    }
}
