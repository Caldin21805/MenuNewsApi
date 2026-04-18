using MenuNewsApi.Data;
using MenuNewsApi.DTOs;
using MenuNewsApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace MenuNewsApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MenusController : ControllerBase
{
    private readonly AppDbContext _context;

    public MenusController(AppDbContext context)
    {
        _context = context;
    }

    // Đọc danh sách 
    [HttpGet]
    public async Task<IActionResult> GetMenus()
    {
        var menus = await _context.Menus.Include(m => m.News).ToListAsync();
        return Ok(menus);
    }

    // Tạo mới create
    [HttpPost]
    public async Task<IActionResult> CreateMenu([FromBody] MenuCreateUpdateDto request)
    {
        var newMenu = new Menu { Name = request.Name };

        if (request.NewsIds != null && request.NewsIds.Any())
        {
            newMenu.News = await _context.News.Where(n => request.NewsIds.Contains(n.Id)).ToListAsync();
        }

        _context.Menus.Add(newMenu);
        await _context.SaveChangesAsync();
        return Ok(newMenu);
    }

    // Cập nhật
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMenu(int id, [FromBody] MenuCreateUpdateDto request)
    {
        var menu = await _context.Menus.Include(m => m.News).FirstOrDefaultAsync(m => m.Id == id);
        if (menu == null) return NotFound();

        menu.Name = request.Name;
        menu.News.Clear();

        if (request.NewsIds != null && request.NewsIds.Any())
        {
            var relatedNews = await _context.News.Where(n => request.NewsIds.Contains(n.Id)).ToListAsync();
            foreach (var news in relatedNews) { menu.News.Add(news); }
        }

        await _context.SaveChangesAsync();
        return Ok("Cập nhật thành cgon!");
    }

    // Xóa delete
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMenu(int id)
    {
        var menu = await _context.Menus.FindAsync(id);
        if (menu == null) return NotFound();

        _context.Menus.Remove(menu);
        await _context.SaveChangesAsync();
        return Ok("Xóa thành công!");
    }
}