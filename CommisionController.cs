using Microsoft.AspNetCore.Mvc;

namespace FCamara.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommisionController : ControllerBase
    {
        public class CommissionCalculationRequest
        {
            public int LocalSalesCount { get; set; }
            public int ForeignSalesCount { get; set; }
            public decimal AverageSaleAmount { get; set; }
        }

        public class CommissionCalculationResponse
        {
            public decimal FCamaraCommissionAmount { get; set; }
            public decimal CompetitorCommissionAmount { get; set; }
        }


        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        [HttpPost("calculate")]
        public IActionResult Calculate(CommissionCalculationRequest calculationRequest)
        {
            if (calculationRequest == null || calculationRequest.AverageSaleAmount < 0 || calculationRequest.LocalSalesCount < 0 || calculationRequest.ForeignSalesCount < 0)
            {
                return BadRequest("Invalid input data.");
            }
             // FCamara rates
            const decimal fcLocalRate = 0.20m;
            const decimal fcForeignRate = 0.35m;

            // Competitor rates
            const decimal compLocalRate = 0.02m;
            const decimal compForeignRate = 0.0755m;

            // FCamara calculation
            decimal fcLocalCommission = calculationRequest.LocalSalesCount * calculationRequest.AverageSaleAmount * fcLocalRate;
            decimal fcForeignCommission = calculationRequest.ForeignSalesCount * calculationRequest.AverageSaleAmount * fcForeignRate;
            decimal fcTotal = fcLocalCommission + fcForeignCommission;

            // Competitor calculation
            decimal compLocalCommission = calculationRequest.LocalSalesCount * calculationRequest.AverageSaleAmount * compLocalRate;
            decimal compForeignCommission = calculationRequest.ForeignSalesCount * calculationRequest.AverageSaleAmount * compForeignRate;
            decimal compTotal = compLocalCommission + compForeignCommission;
            
            return Ok(new CommissionCalculationResponse() { 
                FCamaraCommissionAmount = decimal.Round(fcTotal, 2),
                CompetitorCommissionAmount = decimal.Round(compTotal, 2)
            });
        }
    }

}
    
      

