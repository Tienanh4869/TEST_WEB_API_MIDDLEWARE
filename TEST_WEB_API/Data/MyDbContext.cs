using Microsoft.EntityFrameworkCore;
using System;

namespace TEST_WEB_API.Data
{
    public class MyDbContext: DbContext
    {
  
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {
        }
        public DbSet<HangHoa> HangHoas { get; set; }
        //prop for fast code generation // Lưu trữ vào database
        //kiểu dữ liệu là DbSet<Tên lớp>    
    }

}
