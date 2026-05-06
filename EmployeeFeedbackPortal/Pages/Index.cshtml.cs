using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace EmployeeFeedbackPortal.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        //Here i will create properties for Employee feedbaack portal

        //one-way data binding ( Displaying only)
        public string EmployeeName { get; set; }

        //two way databinding 
        [BindProperty] //this helps us in  implementing 2 way data binding
        [Required(ErrorMessage = "feedback is required...!!!")]
        public string Feedback { get; set; }
        public string Message { get; set; }
        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {

        }

        public void OnPost()
        {
            //Checking if model is valid 
            if (!ModelState.IsValid)
            {
                return;
            }
            Message = "Thank you for your feedback ..!!";
        }
    }
}
