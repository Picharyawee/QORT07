using Application.Interfaces;
using Domain.Entities.DB;
using Domain.Entities.QO; // [แก้ไข]: เพิ่ม namespace ให้รู้จักคลาสในกลุ่ม QO ตัวใหม่
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistense
{
    public partial class CleanDbContext : DbContext, ICleanDbContext
    {
        // 1. ตารางพื้นฐานระบบ
        public DbSet<Language> languages { get; set; }
        public DbSet<LanguageLang> languageLangs { get; set; }
        public DbSet<ListItemGroup> listItemGroups { get; set; }
        public DbSet<ListItem> listItemGroupLangs { get; set; }
        public DbSet<DbCurrency> dbCurrencys { get; set; }
        public DbSet<DbUnit> dbUnits { get; set; }

        // 2. ตารางหลักในกลุ่มงาน QO (ตรวจสอบและใช้ชื่อตัวแปรที่ตกลงกันในทีม เช่น ลงท้ายด้วย s)
        public DbSet<QoPriceMaster> qoPriceMasters { get; set; }
        public DbSet<QoPriceDetail> qoPriceDetails { get; set; }
        public DbSet<QoPriceAr> qoPriceArs { get; set; } // [แก้ไข]: เพิ่ม DbSet สำหรับตารางลูกค้าให้ครบชุด
        public DbSet<QoSetup> qoSetups { get; set; }
    }
}