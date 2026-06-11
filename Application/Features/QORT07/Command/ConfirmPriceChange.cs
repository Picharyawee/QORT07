using Application.Interfaces;
using Domain.Entities.DB;
ีusing Domain.Entities.QO;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Features.QORT07.Command
{
    public class ConfirmPriceChange
    {
        public class Command : IRequest<bool>
        {
            public long PlId { get; set; }        // ID ของแฟ้มราคาที่ต้องการยืนยัน
            public string OuCode { get; set; }    // รหัสหน่วยงาน
            public string UserBy { get; set; }    // ผู้ทำรายการยืนยัน
        }

        public class Handler : IRequestHandler<Command, bool>
        {
            private readonly ICleanDbContext _context;

            public Handler(ICleanDbContext context)
            {
                _context = context;
            }

            public async Task<bool> Handle(Command request, CancellationToken cancellationToken)
            {
                // 1. ดึงข้อมูล Master พร้อมรายการ Detail ออกมาทั้งหมด
                var master = await _context.Set<QoPriceMaster>()
                    .Where(x => x.PlId == request.PlId && x.OuCode == request.OuCode)
                    .FirstOrDefaultAsync(cancellationToken);

                if (master == null) 
                    throw new Exception("ไม่พบข้อมูลแฟ้มราคาที่ต้องการยืนยัน");

                if (master.Status != "N") 
                    throw new Exception("อนุญาตให้ยืนยันเฉพาะเอกสารที่อยู่ในสถานะ 'บันทึก (N)' เท่านั้น");

                // 2. ดึงรายการสินค้าทั้งหมดของแฟ้มราคานี้
                var details = await _context.Set<QoPriceDetail>()
                    .Where(x => x.PlId == master.PlId && x.OuCode == master.OuCode)
                    .ToListAsync(cancellationToken);

                // 3. ปรับสถานะ Master เป็น W (รออนุมัติ / ยืนยัน)
                master.Status = "W";
                master.ConfirmBy = request.UserBy;
                master.ConfirmDate = DateTime.Now;

                _context.Set<QoPriceMaster>().Update(master);

                // 4. เงื่อนไขตามสเปก QORT07: "line_status เฉพาะที่สถานะเป็น N เปลี่ยนเป็น W"
                foreach (var detail in details)
                {
                    if (detail.LineStatus == "N")
                    {
                        detail.LineStatus = "W";
                    }
                }

                if (details.Any())
                {
                    _context.Set<QoPriceDetail>().UpdateRange(details);
                }

                // 5. บันทึกการเปลี่ยนแปลงทั้งหมด
                await _context.SaveChangesAsync(cancellationToken);

                return true;
            }
        }
    }
}