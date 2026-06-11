using Application.Features.QORT07.DTO;
using Application.Interfaces;
using Domain.Entities.QO;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Features.QORT07.Query
{
    public class GetPriceMasterDetail
    {
        public class Query : IRequest<QoPriceMasterDetailDTO>
        {
            public long PlId { get; set; } // รับไอดีหลักเพื่อดึงข้อมูลขึ้นจอ
        }

        public class Handler : IRequestHandler<Query, QoPriceMasterDetailDTO>
        {
            private readonly ICleanDbContext _context;

            public Handler(ICleanDbContext context)
            {
                _context = context;
            }

            public async Task<QoPriceMasterDetailDTO> Handle(Query request, CancellationToken cancellationToken)
            {
                // 1. ดึงข้อมูลหัวเอกสาร (Master)
                var master = await _context.Set<QoPriceMaster>()
                    .AsNoTracking()
                    .Where(x => x.PlId == request.PlId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (master == null) throw new Exception("ไม่พบแฟ้มราคาที่ระบุ");

                // ดึงชื่อภาษาไทยและอังกฤษจาก Dictionary (jsonb) ที่ผูกไว้ในเอนทิตี้
                string nameTha = master.PriceListName != null && master.PriceListName.ContainsKey("TH") ? master.PriceListName["TH"] : string.Empty;
                string nameEng = master.PriceListName != null && master.PriceListName.ContainsKey("EN") ? master.PriceListName["EN"] : string.Empty;

                var dto = new QoPriceMasterDetailDTO
                {
                    PlId = master.PlId,
                    PlCode = master.PlCode,
                    RevNo = master.RevNo,
                    PlNameTha = nameTha,          // [แก้ไข]: ดึงจากตัวแปรที่แกะจาก Dictionary 
                    PlNameEng = nameEng,          // [แก้ไข]: ดึงจากตัวแปรที่แกะจาก Dictionary
                    CurrCode = master.CurrencyCode, // [แก้ไข]: เปลี่ยนจาก CurrCode เป็น CurrencyCode
                    VatType = master.VatType,
                    CustomerCond = master.CustomerCondition, // [แก้ไข]: เปลี่ยนจาก CustomerCond เป็น CustomerCondition
                    StartDate = master.StartDate,
                    EndDate = master.EndDate,
                    Status = master.Status,
                    Remark = master.Remarks,       // [แก้ไข]: เปลี่ยนจาก Remark เป็น Remarks (มี s)
                    IsMaxRev = master.IsMaxRev
                };

                // 2. ดึงข้อมูลรายการสินค้า (Detail) มาประกอบเข้าดีทีโอ 
                dto.DetailItems = await _context.Set<QoPriceDetail>()
                    .AsNoTracking()
                    .Where(x => x.PlId == master.PlId)
                    .Select(d => new PriceDetailItemDTO
                    {
                        PlDetailId = d.PlDetailId,
                        ItemId = d.ItemId,
                        ExfacPrice = d.ExfacPrice,
                        LineStatus = d.LineStatus,
                        RevisionFlag = d.RevisionFlag,
                        ItemCode = "PROD-" + d.ItemId, 
                        ItemName = "สินค้าไอเทมที่ " + d.ItemId 
                        // หมายเหตุ: ตัด UnitId และ ProductType ออกเนื่องจากในแอนทิตี้ QoPriceDetail ไม่มีฟิลด์นี้
                    }).ToListAsync(cancellationToken);

                // 3. ดึงรายการลูกค้า (ถ้าไม่ใช่แบบขายให้ทุกลูกค้า CustomerCondition != "ALL")
                if (master.CustomerCondition != "ALL") // [แก้ไข]: เช็คตามเงื่อนไขสายอักขระของโครงสร้างใหม่ (ALL)
                {
                    dto.CustomerItems = await _context.Set<QoPriceAr>()
                        .AsNoTracking()
                        .Where(x => x.PlId == master.PlId)
                        .Select(a => new PriceArItemDTO
                        {
                            ArCode = a.ArCode,
                            RevisionFlag = a.RevisionFlag,
                            LineStatus = a.LineStatus,
                            ArName = "ลูกค้าผู้ประกอบการรหัส " + a.ArCode 
                        }).ToListAsync(cancellationToken);
                }

                return dto;
            }
        }
    }
}