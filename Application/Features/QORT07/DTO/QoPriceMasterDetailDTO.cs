using System;
using System.Collections.Generic;

namespace Application.Features.QORT07.DTO
{
    public class QoPriceMasterDetailDTO
    {
        // ส่วนหัวเอกสาร (Master)
        public long PlId { get; set; }
        public string PlCode { get; set; }
        public int RevNo { get; set; }
        public string PlNameTha { get; set; }
        public string PlNameEng { get; set; }
        public string CurrCode { get; set; }
        public string VatType { get; set; }
        public string CustomerCond { get; set; }   // 1 = ALL, 2 = SPECIFIC, 3 = EXCEPT
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; }
        public string Remark { get; set; }
        public bool IsMaxRev { get; set; }

        // รายการสินค้า (Details Grid)
        public List<PriceDetailItemDTO> DetailItems { get; set; } = new();

        // รายการลูกค้า (Customers Grid ถ้ามี)
        public List<PriceArItemDTO> CustomerItems { get; set; } = new();
    }

    public class PriceDetailItemDTO
    {
        public long PlDetailId { get; set; }
        public long ItemId { get; set; }
        public string ItemCode { get; set; }        // จอยมาจากตารางสินค้าเพื่อแสดงรหัสสินค้า
        public string ItemName { get; set; }        // จอยมาจากตารางสินค้าเพื่อแสดงชื่อสินค้า
        public decimal? UnitId { get; set; }
        public string ProductType { get; set; }
        public decimal ExfacPrice { get; set; }     // ราคาปัจจุบัน
        public string LineStatus { get; set; }
        public string RevisionFlag { get; set; }   // N, E, D, A
    }

    public class PriceArItemDTO
    {
        public string ArCode { get; set; }
        public string ArName { get; set; }         // จอยมาจากตารางลูกค้าเพื่อแสดงชื่อลูกค้า
        public string RevisionFlag { get; set; }   // N, A, D
        public string LineStatus { get; set; }
    }
}