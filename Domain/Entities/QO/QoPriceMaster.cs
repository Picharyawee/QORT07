using Domain.Entities;
using System;
using System.Collections.Generic;

namespace Domain.Entities.QO;

public class QoPriceMaster : EntityBase
{
    // กำหนดรูปแบบ Property ตามสไตล์เดิม แต่ใช้ private set เพื่อ enforce rule ตามไกด์ไลน์
    public long PlId { get; private set; }
    public string OuCode { get; private set; }
    public string PlCode { get; private set; }
    public int RevNo { get; private set; }
    public DateTime RevDate { get; private set; }
    
    // Multi-Language ใช้ Dictionary แมปเป็น jsonb ใน Postgres (คีย์ TH, EN)
    public Dictionary<string, string> PriceListName { get; private set; } 
    public string CurrencyCode { get; private set; }
    public string VatType { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public bool IsMaxRev { get; private set; }
    public string Status { get; private set; } // N, W, C
    public string CustomerCondition { get; private set; } // ALL, SPECIFIC, EXCEPT
    public string Remarks { get; private set; }
    public string CancelRemarks { get; private set; }

    // [แก้ไขจุดที่ 2]: เพิ่ม Property สำหรับบันทึกข้อมูลการอนุมัติ/ยืนยันให้ตรงกับที่จะเรียกใช้งานด้านล่าง
    public string ConfirmBy { get; private set; }
    public DateTime? ConfirmDate { get; private set; }

    // Navigation Properties
    private readonly List<QoPriceDetail> _details = new();
    public virtual IReadOnlyCollection<QoPriceDetail> Details => _details.AsReadOnly();

    private readonly List<QoPriceAr> _customers = new();
    public virtual IReadOnlyCollection<QoPriceAr> Customers => _customers.AsReadOnly();

    // Constructor สำหรับ EF Core
    private QoPriceMaster() { }

    // Static Factory สำหรับสร้างเอกสาร Revision ใหม่ (+1)
    public static QoPriceMaster CreateNewRevision(QoPriceMaster oldMaster, DateTime currentDateTime)
    {
        return new QoPriceMaster
        {
            OuCode = oldMaster.OuCode,
            PlCode = oldMaster.PlCode,
            RevNo = oldMaster.RevNo + 1, // เพิ่มขึ้นทีละ 1 จาก rev_no เดิม
            RevDate = currentDateTime, // ใช้เวลาปัจจุบัน
            PriceListName = oldMaster.PriceListName,
            CurrencyCode = oldMaster.CurrencyCode,
            VatType = oldMaster.VatType,
            StartDate = oldMaster.StartDate, // ห้ามแก้ไข Start Date
            IsMaxRev = false, // เอกสารใหม่ยังไม่เป็น True จนกว่าจะอนุมัติ/เสร็จสมบูรณ์
            Status = "N", // เริ่มต้นด้วยสถานะ บันทึก (N)
            CustomerCondition = oldMaster.CustomerCondition
        };
    }

    // Business Method สำหรับแก้ไขวันที่สิ้นสุด (ห้ามย้อนหลัง)
    public void UpdateEndDate(DateTime newEndDate, DateTime currentDateTime)
    {
        if (newEndDate < currentDateTime)
            throw new ArgumentException("วันที่สิ้นสุดแก้ไขได้ แต่ห้ามย้อนหลังจากเวลาปัจจุบัน");

        this.EndDate = newEndDate;
    }

    // Business Method: เมื่อเปลี่ยนเงื่อนไขลูกค้าเป็น "ทุกลูกค้า" ให้เปลี่ยนสถานะลูกค้าเดิมเป็น "ยกเลิก"
    public void UpdateCustomerCondition(string newCondition)
    {
        this.CustomerCondition = newCondition;
        
        if (newCondition == "ALL") // "ทุกลูกค้า"
        {
            foreach (var customer in _customers)
            {
                customer.MarkAsCancelled(); // เปลี่ยน flag การแก้ไขของลูกค้าเป็น ยกเลิก
            }
        }
    }

    // [แก้ไขจุดที่ 1]: ปรับ Parameter จาก Guid เป็น long เพื่อให้ตรงกับคอนเซปต์ตารางใหม่ และใช้ พาสค่า PlId 
    public void AddDetail(long itemId, string revisionFlag, decimal originalPrice, decimal? newPrice)
    {
        var detail = QoPriceDetail.Create(this.PlId, itemId, revisionFlag, originalPrice, newPrice, this.Status);
        _details.Add(detail);
    }

    // ยืนยันเอกสาร (W)
    public void ConfirmDocument(string userBy, DateTime currentDateTime)
    {
        if (this.Status != "N")
            throw new InvalidOperationException("อนุญาตให้ยืนยันเฉพาะเอกสารที่อยู่ในสถานะ 'บันทึก (N)' เท่านั้น");

        this.Status = "W";
        this.ConfirmBy = userBy;
        this.ConfirmDate = currentDateTime;

        // สั่งตารางลูกเปลี่ยนสถานะผ่าน Navigation Property ภายในตัวมันเอง
        foreach (var detail in _details)
        {
            detail.ConfirmDetail(); // เมธอดนี้มีอยู่แล้วใน QoPriceDetail ของคุณ
        }
    }

    public void CancelDocument(string? cancelRemark)
    {
        if (this.Status == "C")
            throw new InvalidOperationException("เอกสารนี้ถูกยกเลิกไปแล้ว");

        this.Status = "C";
        this.IsMaxRev = false;
        
        // [แก้ไขจุดที่ 3]: ตัวสะกดฟิลด์เติม s ให้ตรงกับด้านบนสุด
        this.CancelRemarks = cancelRemark ?? string.Empty; 

        // สั่งตารางลูกเปลี่ยนสถานะเป็น C ทั้งหมดผ่าน Navigation Property ภายใน
        foreach (var detail in _details)
        {
            detail.CancelDetail(); // ต้องสร้างเมธอด CancelDetail ไว้ในคลาส QoPriceDetail ด้วย
        }
    }

    public void SetAsMaxRevision()
    {
        this.IsMaxRev = true;
    }
}