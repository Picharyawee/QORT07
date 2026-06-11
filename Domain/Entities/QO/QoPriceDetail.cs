using Domain.Entities;
using System;

namespace Domain.Entities.QO;

public class QoPriceDetail : EntityBase
{
    // 1. เพิ่ม Primary Key ประจำตาราง
    public long PlDetailId { get; private set; }

    // 2. ปรับชนิดข้อมูลและชื่อฟิลด์ให้สอดคล้องกับ Postgres DB จริง
    public long PlId { get; private set; }
    public long ItemId { get; private set; }
    public string RevisionFlag { get; private set; } // N (คงเดิม), E (ปรับราคา), D (ยกเลิก), A (เพิ่ม)
    public decimal ExfacPrice { get; private set; } // สะกดตาม f ตัวเล็กของฐานข้อมูล
    public decimal? NewPrice { get; private set; }
    public string LineStatus { get; private set; }  // N, W, C

    // Constructor สำหรับ EF Core
    private QoPriceDetail() { }

    // Factory สำหรับสร้างไลน์สินค้าตามเงื่อนไขทางธุรกิจ
    public static QoPriceDetail Create(long plId, long itemId, string flag, decimal originalPrice, decimal? newPrice, string masterStatus)
    {
        var detail = new QoPriceDetail
        {
            PlId = plId,
            ItemId = itemId,
            RevisionFlag = flag,
            ExfacPrice = originalPrice
        };

        // ทำการ Mapping พฤติกรรมตามเงื่อนไขสเปกหน้าจอ QORT07
        switch (flag)
        {
            case "N": // คงเดิม -> คอลัมน์ตามของเดิมทั้งหมด, line_status ตาม master 
                detail.NewPrice = originalPrice;
                detail.LineStatus = masterStatus; 
                break;

            case "E": // ปรับราคา -> แก้ไขช่องปรับราคาขายได้, สถานะเป็น บันทึก (N) 
                detail.NewPrice = newPrice ?? throw new ArgumentException("กรุณาระบุราคาขายใหม่สำหรับการปรับราคา");
                detail.LineStatus = "N"; 
                break;

            case "D": // ยกเลิก -> สถานะเปลี่ยนเป็น ยกเลิก (C) 
                detail.NewPrice = null;
                detail.LineStatus = "C"; 
                break;

            case "A": // เพิ่ม -> บรรทัดใหม่เพิ่มขึ้นมา, สถานะเป็น บันทึก (N) 
                detail.NewPrice = newPrice ?? 0;
                detail.LineStatus = "N";
                break;
        }

        return detail;
    }

    // ยืนยันเอกสาร (เปลี่ยนสถานะสินค้าไลน์ที่ค้างส่งจาก N เป็น W)
    public void ConfirmDetail()
    {
        if (this.LineStatus == "N")
        {
            this.LineStatus = "W"; 
        }
    }

    // [จุดแก้ไขสำคัญ]: เพิ่มฟังก์ชันรองรับคำสั่งยกเลิกเพื่อเชื่อมโยงกับ CancelPriceChange.cs
    public void CancelDetail()
    {
        this.LineStatus = "C";
    }
}