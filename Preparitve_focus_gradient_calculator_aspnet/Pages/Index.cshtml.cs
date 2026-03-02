
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Preparitve_focus_gradient_calculator_aspnet.Controllers;
using System.Net.Http.Json;
using static Preparitve_focus_gradient_calculator_aspnet.Controllers.CalcController;

namespace Preparitve_focus_gradient_calculator_aspnet.Pages
{
    public class IndexModel : PageModel
    {
        public CalcRequest config { get; private set; } = null!;

        public async Task OnGetAsync()
        {
            using var http = new HttpClient();
            try
            {
                config = await http.GetFromJsonAsync<CalcRequest>("https://rgpfgc.blob.core.windows.net/config/PFGCdata.json")
                         ?? new CalcRequest();
                         
            }
            catch       
            {
                config = new CalcRequest
                {
                    slope1 = 27.137,
                    Yintercept1 = -31.741,
                    slope2 = 47.519,
                    Yintercept2 = -37.901
                };
            }
        }
    }
}
