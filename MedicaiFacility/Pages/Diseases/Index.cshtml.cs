using MedicaiFacility.BusinessObject.Pagination;
using MedicaiFacility.BusinessObject;
using MedicaiFacility.Service.IService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MedicaiFacility.Service;
using System.Security.Claims;

namespace MedicaiFacility.RazorPage.Pages.Diseases
{
    public class IndexModel : PageModel
    {
        public List<Disease> Diseases { get; set; } 
        public Pager Pager { get; set; } 
        
        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public string FilterBy { get; set; }

        private readonly IDiseaseService _diseaseService;
        public IndexModel(IDiseaseService diseaseService)
        {
            _diseaseService = diseaseService ?? throw new ArgumentNullException(nameof(diseaseService));
        }
        public IActionResult OnGet(int pg = 1)
        {
            if (User.FindFirstValue(ClaimTypes.Role) != "Admin")
            {
                return RedirectToPage("/Index");
            }
            int pageSize = 5;
            
            // Use search and filter if parameters are provided
            if (!string.IsNullOrEmpty(SearchTerm) || !string.IsNullOrEmpty(FilterBy))
            {
                var (diseasesAll, totalItem) = _diseaseService.SearchAndFilter(SearchTerm, FilterBy, pg, pageSize);
                Pager = new Pager(totalItem, pg, pageSize);
                Diseases = diseasesAll;
            }
            else
            {
                var (diseasesAll, totalItem) = _diseaseService.FindAllWithPagination(pg, pageSize);
                Pager = new Pager(totalItem, pg, pageSize);
                Diseases = diseasesAll;
            }
            
            return Page();
        }
    }
}
