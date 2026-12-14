using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Day_6_Nguyễn_Bá_Quốc.Models;
using Microsoft.AspNetCore.Authorization;
using Day_6_Nguyễn_Bá_Quốc.Services;

public class ProductController : Controller
{
    private readonly Day_6_Nguyễn_Bá_QuốcContext _context;
    private readonly IProductDescriptionAssistant _descriptionAssistant;

    public ProductController(
        Day_6_Nguyễn_Bá_QuốcContext context,
        IProductDescriptionAssistant descriptionAssistant)
    {
        _context = context;
        _descriptionAssistant = descriptionAssistant;
    }

    // GET: PRODUCTS
    [AllowAnonymous]
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Product.ToListAsync());
    }
    

    // GET: PRODUCTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Product
            .FirstOrDefaultAsync(m => m.Id == id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SuggestDescription([FromBody] ProductDescriptionSuggestionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { error = "Vui lòng nhập tên sản phẩm trước khi gợi ý mô tả." });
        }

        try
        {
            var description = await _descriptionAssistant.GenerateDescriptionAsync(
                request.Name.Trim(), request.Price, HttpContext.RequestAborted);

            return Json(new { description });
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "Không thể kết nối đến dịch vụ AI. Vui lòng thử lại sau." });
        }
        catch (JsonException)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "Dịch vụ AI trả về dữ liệu không hợp lệ." });
        }
    }

    [Authorize(Roles = "Admin")]
    // GET: PRODUCTS/Create
    public IActionResult Create()
    {
        return View();
    }

public sealed record ProductDescriptionSuggestionRequest(string Name, decimal Price);

    [Authorize(Roles ="Admin")]
    // POST: PRODUCTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Price,Description")] Product product)
    {
        if (ModelState.IsValid)
        {
            _context.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }

    [Authorize(Roles = "Admin")]
    // GET: PRODUCTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Product.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    [Authorize(Roles = "Admin")]
    // POST: PRODUCTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Price,Description")] Product product)
    {
        if (id != product.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(product.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }

    [Authorize(Roles = "Admin")]
    // GET: PRODUCTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Product
            .FirstOrDefaultAsync(m => m.Id == id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }
    [Authorize(Roles = "Admin")]
    // POST: PRODUCTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var product = await _context.Product.FindAsync(id);
        if (product != null)
        {
            _context.Product.Remove(product);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProductExists(int? id)
    {
        return _context.Product.Any(e => e.Id == id);
    }
}
