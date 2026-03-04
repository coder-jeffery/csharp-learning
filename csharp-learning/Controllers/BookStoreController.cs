using Microsoft.AspNetCore.Mvc;

namespace BookStore.controller;

[ApiController]
[Route("BookStore")]
public class BookStoreController : Controller
{
    // 模拟数据库的内存集合
    private static readonly List<Book> _books = new()
    {
        new Book { Id = 1, Title = "ASP.NET Core 8 实战", Author = "张三", Price = 59.9m },
        new Book { Id = 2, Title = "C# 高级编程", Author = "李四", Price = 79.9m }
    };
    
    
    [HttpGet]
    [Route("/Index")]
    public String Index()
    {
        return "Hello World!";
    }
    
    
    [HttpGet]
    public ActionResult<IEnumerable<Book>> GetAll()
    {
        return Ok(_books);
    }
    

    [HttpGet("{id:int}")]
    public ActionResult<Book> GetById(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book == null)
        {
            // 返回 404 Not Found
            return NotFound($"ID为{id}的图书不存在");
        }
        return Ok(book);
    }
    

    [HttpPost]
    public IActionResult Create([FromBody] Book book)
    {
        book.Id = _books.Max(b => b.Id) + 1;
        _books.Add(book);
        
        // 返回 201 Created，并在响应头中提供新资源的路径
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }


    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Book book)
    {
        if (id != book.Id)
        {
            // 返回 400 Bad Request
            return BadRequest("URL中的ID与请求体中的ID不匹配");
        }

        var existingBook = _books.FirstOrDefault(b => b.Id == id);
        if (existingBook == null)
        {
            return NotFound();
        }

        // 执行更新
        existingBook.Title = book.Title;
        existingBook.Author = book.Author;
        existingBook.Price = book.Price;

        // 返回 204 No Content
        return NoContent();
    }
    
    
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book == null)
        {
            return NotFound();
        }

        _books.Remove(book);
        return NoContent();
    }
}



// 定义图书模型（DTO）
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public decimal Price { get; set; }
}