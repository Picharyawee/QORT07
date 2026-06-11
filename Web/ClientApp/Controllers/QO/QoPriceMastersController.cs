using Application.Features.QORT07.Command;
using Application.Features.QORT07.Query;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WebApi.Controllers.QO
{
    [ApiController]
    [Route("api/v1/qo-price-masters")] // ตั้งชื่อสไตล์ RESTful API Guideline (เป็นพหูพจน์)
    public class QoPriceMastersController : ControllerBase
    {
        private readonly ISender _mediator;

        public QoPriceMastersController(ISender mediator)
        {
            _mediator = mediator;
        }

        // 1. ค้นหารายการแฟ้มราคา (แสดงผลบน Grid หน้าแรกของ QORT07)
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] GetPriceMasterList.Query query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // 2. ดึงรายละเอียดแฟ้มราคาเต็มรูปแบบตาม ID (ใช้เปิดหน้าจอหลักขึ้นมาดูข้อมูลเดิม)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDetail(long id)
        {
            var result = await _mediator.Send(new GetPriceMasterDetail.Query { PlId = id });
            if (result == null) return NotFound();
            return Ok(result);
        }

        // 3. ปุ่มบันทึก: สั่งรันคำสั่งแตกเลข Revision ใหม่ (+1 Rev) 
        [HttpPost("revision")]
        public async Task<IActionResult> CreateRevision([FromBody] CreatePriceChange.Command command)
        {
            var newPlId = await _mediator.Send(command);
            return Ok(new { success = true, plId = newPlId });
        }

        // 4. ปุ่มยืนยัน (W): สั่งปรับเปลี่ยนสถานะจาก N -> W ทั้ง Master และ Detail ที่เกี่ยวข้อง
        [HttpPost("confirm")]
        public async Task<IActionResult> Confirm([FromBody] ConfirmPriceChange.Command command)
        {
            var result = await _mediator.Send(command);
            return Ok(new { success = result });
        }

        // 5. ปุ่มยกเลิก (C): สั่งยกเลิกเอกสาร และดึงสิทธิ์ Max Revision คืนให้กับเอกสารตัวก่อนหน้า
        [HttpPost("cancel")]
        public async Task<IActionResult> Cancel([FromBody] CancelPriceChange.Command command)
        {
            var result = await _mediator.Send(command);
            return Ok(new { success = result });
        }
    }
}