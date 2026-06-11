using System;

namespace Application.Features.QORT07.DTO
{
    public class QoPriceMasterListDTO
    {
        public long PlId { get; set; }
        public string PlCode { get; set; }
        public int RevNo { get; set; }
        public string PlName { get; set; } // นำ PlNameTha หรือ PlNameEng มาแสดงตามสิทธิ์ภาษา
        public string CurrCode { get; set; }
        public string VatType { get; set; }        // E = Exclude VAT, I = Include VAT
        public string PlType { get; set; }         // ประเภทชุดราคา (Standard / Specific)
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; }         // N = บันทึก, W = ยืนยัน, C = ยกเลิก
        public bool IsMaxRev { get; set; }
    }
}