using Assignment_1_EF_Core.Models;

namespace Assignment_1_EF_Core
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ApplicationDbContext context = new ApplicationDbContext();

            var book = new Book
            {
                Title = "Test Book",
                ISBN = "1234567890",
                Price = 19.99m,
                Pages = 300,
                PublishedYear = 2021,
                InStock = true
            };
            context.Books.Add(book);

            var author = new Author
            {
                FirstName= "Test",
                LastName = "Me",
                Email = "Test@gmail.com",
                Biography = "Test Biography",
                DateOfBirth = new DateTime(2000, 1, 1)
            };
            context.Authors.Add(author);

            var category = new Category
            {
                Name = "Test Category",
                Description = "Test Description",
                IsActive = true
            };
            context.Categories.Add(category);

            context.SaveChanges();
            Console.WriteLine("Data has been successfully saved to the database.");
        }
    }
}
