using Microsoft.AspNetCore.Mvc.RazorPages;
using BookApp_Adam_Shehadeh.Models;

namespace BookApp_Adam_Shehadeh.Pages
{
    public class DeleteBookModel : PageModel
    {
        readonly IConfiguration _configuration;

        public string connectionString;

        public int bookId;

        public DeleteBookModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void OnGet()
        {
            bookId = Convert.ToInt16(Request.Query["bookid"]);

            connectionString = _configuration.GetConnectionString("ConnectionString");

            Book book = new Book();

            book.DeleteBook(connectionString, bookId);

            Response.Redirect("./Books");
        }
    }
}