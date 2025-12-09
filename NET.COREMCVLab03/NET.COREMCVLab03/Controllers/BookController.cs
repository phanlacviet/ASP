using Microsoft.AspNetCore.Mvc;
using NET.COREMCVLab03.Models;

namespace NET.COREMCVLab03.Controllers
{
    public class BookController : Controller
    {
        protected Book book = new Book();
        public IActionResult Index()
        {
            ViewBag.author = book.Authors;
            ViewBag.genre = book.Genres;
            var books = book.GetBookList();
            return View(books);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.authors = book.Authors;
            ViewBag.genres = book.Genres;
            Book model = new Book();
            return View(model);
        }
    }
}
