using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLDeTaiNCKH.Data;
using QLDeTaiNCKH.Models;

namespace QLDeTaiNCKH.Controllers
{
    [Authorize] 
    public class DeTaiController : Controller
    {
        private readonly AppDbContext _context;

        public DeTaiController(AppDbContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index(string searchString, int? maLV, int page = 1)
        {
            var query = _context.DeTais
                                .Include(d => d.LinhVuc)
                                .Include(d => d.DotDangKy)
                                .AsQueryable();

            
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(d => d.TenDT.Contains(searchString) || (d.ChuNhiem != null && d.ChuNhiem.Contains(searchString)));
            }

           
            if (maLV.HasValue)
            {
                query = query.Where(d => d.MaLV == maLV.Value);
            }

           
            int pageSize = 5;
            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var dsDeTai = await query
                                .OrderByDescending(d => d.MaDT)
                                .Skip((page - 1) * pageSize)
                                .Take(pageSize)
                                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchString = searchString;
            ViewBag.MaLV = new SelectList(_context.LinhVucs, "MaLV", "TenLV", maLV);

            return View(dsDeTai);
        }

        
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.MaLV = new SelectList(_context.LinhVucs, "MaLV", "TenLV");
            ViewBag.MaDot = new SelectList(_context.DotDangKys, "MaDot", "TenDot");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeTai deTai)
        {
            ModelState.Remove("LinhVuc");
            ModelState.Remove("DotDangKy");
            ModelState.Remove("ThanhVienDeTais");
            ModelState.Remove("DanhGias");

            if (ModelState.IsValid)
            {
                deTai.TrangThai = TrangThaiDeTai.DangKy;
                _context.Add(deTai);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm mới đề tài thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MaLV = new SelectList(_context.LinhVucs, "MaLV", "TenLV", deTai.MaLV);
            ViewBag.MaDot = new SelectList(_context.DotDangKys, "MaDot", "TenDot", deTai.MaDot);
            return View(deTai);
        }

        
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var deTai = await _context.DeTais.FindAsync(id);
            if (deTai == null) return NotFound();

            ViewBag.MaLV = new SelectList(_context.LinhVucs, "MaLV", "TenLV", deTai.MaLV);
            ViewBag.MaDot = new SelectList(_context.DotDangKys, "MaDot", "TenDot", deTai.MaDot);

            return View(deTai);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DeTai deTai)
        {
            if (id != deTai.MaDT) return NotFound();

            ModelState.Remove("LinhVuc");
            ModelState.Remove("DotDangKy");
            ModelState.Remove("ThanhVienDeTais");
            ModelState.Remove("DanhGias");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(deTai);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật đề tài thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DeTaiExists(deTai.MaDT)) return NotFound();
                    else throw;
                }
            }

            ViewBag.MaLV = new SelectList(_context.LinhVucs, "MaLV", "TenLV", deTai.MaLV);
            ViewBag.MaDot = new SelectList(_context.DotDangKys, "MaDot", "TenDot", deTai.MaDot);
            return View(deTai);
        }

        
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var deTai = await _context.DeTais
                .Include(d => d.LinhVuc)
                .Include(d => d.DotDangKy)
                .FirstOrDefaultAsync(m => m.MaDT == id);

            if (deTai == null) return NotFound();

            return View(deTai);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deTai = await _context.DeTais.FindAsync(id);
            if (deTai != null)
            {
                _context.DeTais.Remove(deTai);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã xóa đề tài khỏi hệ thống!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DeTaiExists(int id)
        {
            return _context.DeTais.Any(e => e.MaDT == id);
        }
    }
}