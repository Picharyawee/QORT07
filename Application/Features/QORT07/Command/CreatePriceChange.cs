using Application.Interfaces;
using Domain.Entities.QO; // เรียกใช้โมเดลตัวใหม่ในชั้น Domain
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Features.QORT07.Command
{
    public class CreatePriceChange
    {
        public class Command : IRequest<long> // ปรับเป็น long ตาม Primary Key (bigint) ของ Postgres
        {
            public long SourcePlId { get; set; }      // ID แฟ้มราคาต้นทางที่จะเอามาแตก Rev
            public string OuCode { get; set; }        // รหัสหน่วยงาน
            public DateTime NewEndDate { get; set; }  // วันที่สิ้นสุดใหม่
            public string CustomerCondition { get; set; } // ALL, SPECIFIC, EXCEPT
            public List<PriceDetailItemDTO> DetailItems { get; set; } = new();
        }

        public class PriceDetailItemDTO
        {
            public long ItemId { get; set; }         // ปรับเป็น long ตามฟิลด์ ItemId ในโมเดลใหม่
            public string RevisionFlag { get; set; }  // N, E, D, A
            public decimal OriginalPrice { get; set; }
            public decimal? NewPrice { get; set; }
        }

        public class Handler : IRequestHandler<Command, long>
        {
            private readonly ICleanDbContext _context;

            public Handler(ICleanDbContext context)
            {
                _context = context;
            }

            public async Task<long> Handle(Command request, CancellationToken cancellationToken)
            {
                // 1. ดึงข้อมูล Master ตัวเดิมขึ้นมาตรวจสอบ
                var oldMaster = await _context.Set<QoPriceMaster>()
                    .Where(x => x.PlId == request.SourcePlId && x.OuCode == request.OuCode)
                    .FirstOrDefaultAsync(cancellationToken);

                if (oldMaster == null) 
                    throw new Exception("ไม่พบแฟ้มราคาต้นทางที่ระบุ");

                if (oldMaster.IsMaxRev == false)
                    throw new Exception("สามารถแตก Revision ใหม่จากเอกสารที่เป็น Max Revision ล่าสุดเท่านั้น");

                var currentDateTime = DateTime.Now;

                // 2. เรียกใช้ Static Factory Method จาก Domain เพื่อสร้างตัวใหม่ (แก้ปัญหา private set)
                var newMaster = QoPriceMaster.CreateNewRevision(oldMaster, currentDateTime);
                
                // 3. เรียกใช้ Business Method ภายใน Domain เพื่ออัปเดตข้อมูลตามกฎธุรกิจ
                newMaster.UpdateEndDate(request.NewEndDate, currentDateTime);
                newMaster.UpdateCustomerCondition(request.CustomerCondition);

                // 4. วนลูปแอดสินค้าเข้าตารางลูกโดยใช้เมธอด AddDetail ที่คุณสร้างไว้ใน QoPriceMaster
                foreach (var item in request.DetailItems)
                {
                    newMaster.AddDetail(
                        itemId: item.ItemId,
                        revisionFlag: item.RevisionFlag,
                        originalPrice: item.OriginalPrice,
                        newPrice: item.NewPrice
                    );
                }

                // 5. บันทึก Master ตัวใหม่ลงฐานข้อมูล (ตารางรายละเอียดจะถูกบันทึกตามไปด้วยอัตโนมัติ)
                await _context.Set<QoPriceMaster>().AddAsync(newMaster, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken); 

                // ส่ง ID ตัวใหม่กลับไปให้หน้าจอรับทราบ
                return newMaster.PlId; 
            }
        }
    }
}