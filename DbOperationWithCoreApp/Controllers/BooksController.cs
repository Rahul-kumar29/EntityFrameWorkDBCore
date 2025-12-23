using DbOperationWithCoreApp.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DbOperationWithCoreApp.Controllers
{
    [Route("api/InsertBooks")]
    [ApiController]
    public class BooksController(AppDbContext appDbContext) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> AddNewBook([FromBody] Book model) {
            //this method is for adding author as well as mapping that
            //authorId to book Table. with single query.


            //var authorData = new Author()
            //{
            //    Name = "Test Author 1",
            //    Email = "testauthor1@gmail.com"
            //};
            //model.author = authorData;


            appDbContext.Books.Add(model);
            await appDbContext.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPost("BulkInsert")]
        public async Task<IActionResult> AddBulkBook([FromBody] List<Book> model)
        {
            appDbContext.Books.AddRange(model);
            await appDbContext.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut("{bookId}")]
        public async Task<IActionResult> UpdateBook([FromRoute] int bookId, [FromBody] Book model)
        {
            var bookData = appDbContext.Books.FirstOrDefault(x => x.Id == bookId);
            if (bookData == null) {
                return NotFound();
            }

            bookData.Title = model.Title;
            bookData.Description = model.Description;

            await appDbContext.SaveChangesAsync();

            return Ok(model);
        }
        [HttpPut("")]
        public async Task<IActionResult> UpdateBookBySingleQuerry( [FromBody] Book model)
        {
            appDbContext.Books.Update(model);

            await appDbContext.SaveChangesAsync();

            return Ok(model);
        }

        [HttpPut("Bulk")]
        public async Task<IActionResult> UpdateBookBulk()
        {

            await appDbContext.Books.ExecuteUpdateAsync(x => x.SetProperty
            (p => p.Description, "This is book description")
            .SetProperty(p => p.Title, p => p.Title + "Updated")
            );

            return Ok();
        }

        [HttpDelete("{bookId}")]
        public async Task<IActionResult> DeleteBook([FromRoute] int bookId)
        {
            //var book = appDbContext.Books.FirstOrDefault(p => p.Id == bookId);
            //if(book == null)
            //{
            //    return NotFound(); 
            //}
            //appDbContext.Books.Remove(book);

            //or using single querry without hitting db twice 

            var book = new Book { Id = bookId };
            appDbContext.Entry(book).State = EntityState.Deleted;


            await appDbContext.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("bulk")]
        public async Task<IActionResult> DeleteBookBulk()
        {
            var book = await appDbContext.Books.Where(x => x.Id>3).ToListAsync();
            if(book == null)
            {
                return NotFound(); 
            }
            appDbContext.Books.RemoveRange(book);

            await appDbContext.SaveChangesAsync();

            //or in above code it is call the db several time depends on given ids and below code one time call the db
            //var books = await appDbContext.Books.Where(x => x.Id > 3).ExecuteDeleteAsync();

            return Ok();
        }
    };
    
}
