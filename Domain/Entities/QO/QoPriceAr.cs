using Domain.Entities;
using System;

namespace Domain.Entities.QO;

public class QoPriceAr : EntityBase
{
    // 1. เพิ่ม Primary Key ประจำตารางลูกค้า
    public long PlArId { get; private set; }

    // 2. เปลี่ยนจาก Guid QoPriceMasterId เป็น long PlId ให้ตรงกับตารางหลัก (แก้ Error 🚨)
    public long PlId { get; private set; }
    
    public string ArCode { get; private set; }
    public string RevisionFlag { get; private set; } // N, A, D 
    public string LineStatus { get; private set; }

    // Constructor สำหรับ EF Core
    private QoPriceAr() { }

    // Business Method สำหรับอัปเดตสถานะเมื่อ Master มีการเปลี่ยนแปลงเงื่อนไข
    public void MarkAsCancelled()
    {
        this.RevisionFlag = "D"; // เปลี่ยนการแก้ไขเป็น ยกเลิก (D) 
        this.LineStatus = "C";   // สถานะกลายเป็นยกเลิก (C)
    }
}