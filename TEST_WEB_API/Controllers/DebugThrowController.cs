using Microsoft.AspNetCore.Mvc;

namespace TEST_WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DebugThrowController : ControllerBase
    {
        // GET: /api/DebugThrow/boom
        [HttpGet("boom")]
        public IActionResult Boom()
        {
            // Lỗi cố tình để test middleware
            throw new InvalidOperationException("Lỗi giả lập để kiểm thử 500");
        }
    }
}