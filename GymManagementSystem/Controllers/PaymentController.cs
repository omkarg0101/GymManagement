using GymManagementSystem.Entities;
using GymManagementSystem.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // GET api/payment
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _paymentService.GetAllAsync();
            return Ok(new { Success = true, Message = "Payments fetched", Data = result });
        }

        // GET api/payment/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _paymentService.GetByIdAsync(id);

            if (result is null)
                return NotFound(new { Success = false, Message = "Payment not found" });

            return Ok(new { Success = true, Message = "Payment fetched", Data = result });
        }

        // GET api/payment/member/5
        [HttpGet("member/{memberId:int}")]
        public async Task<IActionResult> GetByMember(int memberId)
        {
            var result = await _paymentService.GetByMemberIdAsync(memberId);
            return Ok(new { Success = true, Message = "Member payments fetched", Data = result });
        }

        // POST api/payment
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Payment payment)
        {
            try
            {
                var result = await _paymentService.AddAsync(payment);
                return Ok(new { Success = true, Message = "Payment added", Data = result });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        // PUT api/payment/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Payment payment)
        {
            try
            {
                var result = await _paymentService.UpdateAsync(id, payment);

                if (result is null)
                    return NotFound(new { Success = false, Message = "Payment not found" });

                return Ok(new { Success = true, Message = "Payment updated", Data = result });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        // DELETE api/payment/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _paymentService.DeleteAsync(id);

            return Ok(new
            {
                Success = deleted,
                Message = deleted ? "Deleted successfully" : "Payment not found",
                Data = deleted
            });
        }
    }
}
