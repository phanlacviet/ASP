using Microsoft.AspNetCore.Mvc;
using NET.COREMCVLab03.Models;
namespace NET.COREMCVLab03.ViewComponents
{
    public class BookViewComponent : ViewComponent
    {
        protected Book book = new Book();
        public IViewComponentResult Invoke()
        {
            var books = book.GetBookList();
            return View(books);
        }
    }
}
