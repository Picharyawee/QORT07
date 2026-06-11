using Application.Interfaces;
using Domain.Entities.QO;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Features.QORT07.Command
{
    public class CancelPriceChange
    {
        public class Command : IRequest<bool>
        {
            public long PlId { get; set; }           // ID ของแฟ้มราคาที่ต้องการยกเลิก
            public string OuCode { get; set; }       // รหัสหน่วยงาน
            public string CancelRemark { get; set; } // เหตุผลการยกเลิก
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
                // [จุดแก้ไขที่ 1]: ต้องใช้ .Include(x => x.Details) เพื่อดึงข้อมูลไลน์สินค้าขึ้นมาพร้อมกันตามความสัมพันธ์ (Navigation Property)
                // เพื่อให้ Business Method ใน Domain สามารถจัดการสถานะของตารางลูกได้
                var currentMaster = await _context.Set<QoPriceMaster>()
                    .Include(x => x.Details) 
                    .Where(x => x.PlId == request.PlId && x.OuCode == request.OuCode)
                    .FirstOrDefaultAsync(cancellationToken);

                if (currentMaster == null) 
                    throw new Exception("ไม่พบข้อมูลแฟ้มราคาที่ต้องการยกเลิก");

                // [จุดแก้ไขที่ 2]: เปลี่ยนจากการเซ็ตค่าสถานะตรงๆ (บรรทัดที่เคยติด Error CS0272)
                // มาเป็นการเรียกใช้ผ่าน Business Method ใน Domain Model ที่ชื่อ CancelDocument
                currentMaster.CancelDocument(request.CancelRemark);

                // ไม่จำเป็นต้องสั่ง _context.Set<QoPriceMaster>().Update(currentMaster); และ UpdateRange(details) 
                // เนื่องจาก EF Core Tracking ทำงานร่วมกับ Domain Method คอยดักจับและอัปเดตให้อัตโนมัติเมื่อสั่ง Save

                // [จุดแก้ไขที่ 3]: ตรวจสอบการคืนค่า IsMaxRev ให้กับ Revision ก่อนหน้า
                if (currentMaster.RevNo > 1)
                {
                    var previousRevNo = currentMaster.RevNo - 1;
                    var previousMaster = await _context.Set<QoPriceMaster>()
                        .Where(x => x.PlCode == currentMaster.PlCode && 
                                    x.OuCode == currentMaster.OuCode && 
                                    x.RevNo == previousRevNo && 
                                    x.Status != "C") 
                        .FirstOrDefaultAsync(cancellationToken);

                    if (previousMaster != null)
                    {
                        // [จุดแก้ไขที่ 4]: หาก IsMaxRev ของตัวเดิมเป็น private set เช่นกัน 
                        // ให้เปลี่ยนมาเรียกเมธอดเปิดสิทธิ์ตัวล่าสุดแทนการสั่ง previousMaster.IsMaxRev = true;
                        previousMaster.SetAsMaxRevision(); 
                    }
                }

                // เซฟการเปลี่ยนแปลงทั้งหมดลงฐานข้อมูล
                await _context.SaveChangesAsync(cancellationToken);

                return true;
            }
        }
    }
}