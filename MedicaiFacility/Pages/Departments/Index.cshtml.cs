using Azure;
using MedicaiFacility.BusinessObject;
using MedicaiFacility.BusinessObject.Pagination;
using MedicaiFacility.Service.IService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace MedicaiFacility.RazorPage.Pages.Departments
{
    public class IndexModel : PageModel
    {
        public List<Department> Departments { get; set; }
        public Pager Pager { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public string FilterBy { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public bool? IsActive { get; set; }

        private readonly IDepartmentService _departmentService;
        public IndexModel(IDepartmentService departmentService)
        {
            _departmentService = departmentService;

        }
        public IActionResult OnGet(int pg = 1)
        {
            if (User.FindFirstValue(ClaimTypes.Role) != "Admin")
            {
                return RedirectToPage("/Index");
            }
            int pageSize = 5;
            
            // Use search and filter if parameters are provided
            if (!string.IsNullOrEmpty(SearchTerm) || !string.IsNullOrEmpty(FilterBy) || IsActive.HasValue)
            {
                var (departmentsAll, totalItem) = _departmentService.SearchAndFilter(SearchTerm, FilterBy, IsActive, pg, pageSize);
                Pager = new Pager(totalItem, pg, pageSize);
                Departments = departmentsAll;
            }
            else
            {
                var (departmentsAll, totalItem) = _departmentService.FindAllWithPagination(pg, pageSize);
                Pager = new Pager(totalItem, pg, pageSize);
                Departments = departmentsAll;
            }
            
            return Page();
        }
    }
}



