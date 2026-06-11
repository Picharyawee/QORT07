#nullable enable

using Application.Features.QORT07.DTO;
using Application.Interfaces;
using Domain.Entities.QO;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Features.QORT07.Query
{
    public class GetPriceMasterList
    {
        // 1. Query Parameters รับค่าเงื่อนไขการค้นหาจาก Frontend
        public class Query : IRequest<List<QoPriceMasterListDTO>>
        {
            public string? SearchText { get; set; }     // รหัส, ชื่อแฟ้มราคา, สกุลเงิน
            public string? PlType { get; set; }         // ประเภทชุดราคา (Standard / Specific / ทั้งหมด) -> แมปเข้ากับ CustomerCondition
            public string? VatType { get; set; }        // ประเภทภาษี
        }

        // 2. Handler ทำหน้าที่ดึงข้อมูลอย่างเดียว
        public class Handler : IRequestHandler<Query, List<QoPriceMasterListDTO>>
        {
            private readonly ICleanDbContext _context;

            public Handler(ICleanDbContext context)
            {
                _context = context;
            }

            public async Task<List<QoPriceMasterListDTO>> Handle(Query request, CancellationToken cancellationToken)
            {
                var queryable = _context.Set<QoPriceMaster>().AsNoTracking();

                // [แก้ไข]: เปลี่ยนจาก PlType เป็นกรองตาม CustomerCondition ของเอนทิตีใหม่
                if (!string.IsNullOrEmpty(request.PlType) && request.PlType != "ALL")
                {
                    queryable = queryable.Where(x => x.CustomerCondition == request.PlType);
                }

                // กรองตามประเภทภาษี
                if (!string.IsNullOrEmpty(request.VatType) && request.VatType != "ALL")
                {
                    queryable = queryable.Where(x => x.VatType == request.VatType);
                }

                // กรองตามคำค้นหาอิสระ (รหัส, สกุลเงิน) 
                // หมายเหตุ: ชื่อแฟ้มราคาเก็บเป็น jsonb/Dictionary จึงใช้ Contains ตรงๆ บน DB Server ไม่ได้ 
                // แนะนำให้กรองด้วย PlCode และ CurrencyCode เป็นหลักในสเต็ปนี้
                if (!string.IsNullOrEmpty(request.SearchText))
                {
                    var text = request.SearchText.ToLower();
                    queryable = queryable.Where(x => x.PlCode.ToLower().Contains(text) || 
                                                     x.CurrencyCode.ToLower().Contains(text)); // [แก้ไข]: เปลี่ยนเป็น CurrencyCode
                }

                // จัดเรียงลำดับตามรหัสและ Revision ล่าสุด
                queryable = queryable.OrderByDescending(x => x.PlCode).ThenByDescending(x => x.RevNo);

                // ดึงข้อมูลออกมา Map ใส่ DTO
                var result = await queryable.Select(x => new QoPriceMasterListDTO
                {
                    PlId = x.PlId,
                    PlCode = x.PlCode,
                    RevNo = x.RevNo,
                    // [แก้ไข]: ดึง Value ของ Key "TH" จาก Dictionary jsonb ของ Postgres (ถ้าไม่มีให้เป็น Empty)
                    PlName = x.PriceListName != null && x.PriceListName.ContainsKey("TH") ? x.PriceListName["TH"] : string.Empty, 
                    CurrCode = x.CurrencyCode, // [แก้ไข]: เปลี่ยนเป็น CurrencyCode
                    VatType = x.VatType,
                    PlType = x.CustomerCondition, // [แก้ไข]: เปลี่ยนเป็น CustomerCondition
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    Status = x.Status,
                    IsMaxRev = x.IsMaxRev
                }).ToListAsync(cancellationToken);

                return result;
            }
        }
    }
}