using Microsoft.AspNetCore.Mvc;
using TEST_WEB_API.Data;
using TEST_WEB_API.Models;

namespace TEST_WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HangHoaController : ControllerBase
    {
        private readonly MyDbContext _context;

        public HangHoaController(MyDbContext context)
        {
            _context = context;
        }

        // GET: api/HangHoa
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var dsHangHoa = _context.HangHoas.ToList();
                return Ok(dsHangHoa);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ErrorResponse
                {
                    ErrorCode = ErrorCodes.SERVER_ERROR,
                    Message = "Lỗi hệ thống khi lấy danh sách hàng hóa",
                    Details = ex.Message
                });
            }
        }

        // GET: api/HangHoa/5
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var hh = _context.HangHoas.SingleOrDefault(x => x.MaHh == id);
                if (hh == null)
                {
                    return NotFound(new ErrorResponse
                    {
                        ErrorCode = ErrorCodes.NOT_FOUND,
                        Message = $"Không tìm thấy hàng hóa có mã {id}"
                    });
                }
                return Ok(hh);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ErrorResponse
                {
                    ErrorCode = ErrorCodes.SERVER_ERROR,
                    Message = "Lỗi hệ thống khi lấy hàng hóa theo mã",
                    Details = ex.Message
                });
            }
        }

        // POST: api/HangHoa cấu truc tao moi 1 hang hoa
        [HttpPost]
        public IActionResult Create([FromBody] HangHoaModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ErrorResponse
                {
                    ErrorCode = ErrorCodes.INVALID_DATA,
                    Message = "Dữ liệu đầu vào không hợp lệ",
                    Details = ModelState
                });
            }

            try
            {
                var hh = new HangHoa
                {
                    TenHh = model.TenHh,
                    MoTa = model.MoTa,
                    DonGia = model.DonGia
                };

                _context.HangHoas.Add(hh);
                _context.SaveChanges();

                return CreatedAtAction(nameof(GetById), new { id = hh.MaHh }, hh);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ErrorResponse
                {
                    ErrorCode = ErrorCodes.SERVER_ERROR,
                    Message = "Có lỗi xảy ra khi tạo hàng hóa",
                    Details = ex.Message
                });
            }
        }

        // PUT: api/HangHoa/5
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] HangHoaModel model)
        {
            var hh = _context.HangHoas.SingleOrDefault(x => x.MaHh == id);
            if (hh == null)
            {
                return NotFound(new ErrorResponse
                {
                    ErrorCode = ErrorCodes.NOT_FOUND,
                    Message = $"Không tìm thấy hàng hóa có mã {id}"
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new ErrorResponse
                {
                    ErrorCode = ErrorCodes.INVALID_DATA,
                    Message = "Dữ liệu đầu vào không hợp lệ",
                    Details = ModelState
                });
            }

            try
            {
                hh.TenHh = model.TenHh;
                hh.MoTa = model.MoTa;
                hh.DonGia = model.DonGia;
                _context.SaveChanges();
                return Ok(hh);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ErrorResponse
                {
                    ErrorCode = ErrorCodes.SERVER_ERROR,
                    Message = "Có lỗi xảy ra khi cập nhật hàng hóa",
                    Details = ex.Message
                });
            }
        }

        // DELETE: api/HangHoa/5
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var hh = _context.HangHoas.SingleOrDefault(x => x.MaHh == id);
            if (hh == null)
            {
                return NotFound(new ErrorResponse
                {
                    ErrorCode = ErrorCodes.NOT_FOUND,
                    Message = $"Không tìm thấy hàng hóa có mã {id}"
                });
            }

            
                _context.HangHoas.Remove(hh);
                _context.SaveChanges();
                return Ok(new
                {
                    Success = true,
                    Message = $"Đã xóa hàng hóa có mã {id}"
                });
            }
           
        
    }
}
