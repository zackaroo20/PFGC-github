using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Preparitve_focus_gradient_calculator_aspnet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalcController : ControllerBase
    {

        public class CalcRequest
        {
            public double ret_time { get; set; }
            public int LCMS_used { get; set; }

            // JSON VALUES USED HERE FOR CALCULATION
            //*********************************//
            // 1 is for LCMS 2,6 ; 2 is for LCMS 1,3,4,5

            [JsonPropertyName("slope1")]
            public double slope1 = 27.137;
            [JsonPropertyName("Yintercept1")]
            public double Yintercept1  = -31.741;
            [JsonPropertyName("slope2")]
            public double slope2  =  47.519;
            [JsonPropertyName("Yintercept2")]
            public double Yintercept2  = -37.901;

        }

            
        
        [HttpPost("process")] 
        [IgnoreAntiforgeryToken] 
        public IActionResult ProcessData([FromBody] CalcRequest input)
        {
            double result = 0;
          

            
            // Apply logic based on instrument ID
            if (input.LCMS_used == 2 || input.LCMS_used == 6)
            {
                result = (input.slope1 * input.ret_time)+ input.Yintercept1;
                
            }
            else
            {
                result = (input.slope2 * input.ret_time) + input.Yintercept2;
            }

            // Return the result as a JSON object { "answer": 12.3 }
            result = Math.Round(result, 1);
          
            return Ok(new { answer = result });
            
        }
    }
}
