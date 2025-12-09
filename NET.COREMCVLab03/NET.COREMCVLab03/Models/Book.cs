using Microsoft.AspNetCore.Mvc.Rendering;

namespace NET.COREMCVLab03.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public int GenreId { get; set; }
        public string Image { get; set; }
        public float Price { get; set; }
        public int TotalPage { get; set; }
        public string Sumary { get; set; }
        public List<Book> GetBookList()
        {
            List<Book> books = new List<Book>()
            {
                new Book()
                {
                    Id=1,
                    Title="Book 1",
                    AuthorId=1,
                    GenreId=1,
                    Image="/images/book1.PNG",
                    Price=9.99f,
                    TotalPage=200,
                    Sumary="This is the summary of Book 1."
                },
                new Book()
                {
                    Id=2,
                    Title="Book 2",
                    AuthorId=2,
                    GenreId=2,
                    Image="/images/book2.PNG",
                    Price=14.99f,
                    TotalPage=300,
                    Sumary="This is the summary of Book 2."
                },
                new Book()
                {
                    Id=3,
                    Title="Book 3",
                    AuthorId=1,
                    GenreId=3,
                    Image="/images/book3.png",
                    Price=19.99f,
                    TotalPage=250,
                    Sumary="This is the summary of Book 3."
                }
            };
            return books;
        }
        public Book GetBookByID(int id)
        {
            Book book = GetBookList().FirstOrDefault(b => b.Id == id);
            return book;
        }
        public List<SelectListItem> Authors { get; } = new List<SelectListItem>()
        {
            new SelectListItem { Value = "1", Text = "Nam Cao" },
            new SelectListItem { Value = "2", Text = "Ngô Tất Tố" },
            new SelectListItem { Value = "3", Text = "Tô Hoài" },
            new SelectListItem { Value = "4", Text = "Thiền sư Thích Nhất Hạnh" }
        };

        public List<SelectListItem> Genres { get; } = new List<SelectListItem>()
        {
            new SelectListItem { Value = "1", Text = "Truyện tranh" },
            new SelectListItem { Value = "2", Text = "Văn học đương đại" },
            new SelectListItem { Value = "3", Text = "Phật học phổ thông" },
            new SelectListItem { Value = "4", Text = "Truyện cười" }
        };
    }
}
