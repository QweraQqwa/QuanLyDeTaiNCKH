using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLDeTaiNCKH.Data;
using QLDeTaiNCKH.Models;

namespace QLDeTaiNCKH.Controllers
{
    public class DeTaiController : Controller
    {
        private readonly AppDbContext _context;

        public DeTaiController(AppDbContext context)
        {
            _context = context;
        }

      
        public async Task<IActionResult> Index()
        {
            
            var dsDeTai = await _context.DeTais
                                        .Include(d => d.LinhVuc)
                                        .Include(d => d.DotDangKy)
                                        .ToListAsync();
            return View(dsDeTai);
        }


        [HttpGet]
        public IActionResult Create()
        {
            var linhVucs = _context.LinhVucs.ToList();

          
            ViewBag.MaLV = new SelectList(linhVucs, "MaLV", "TenLV");

            var dotDangKys = _context.DotDangKys.ToList();
            ViewBag.MaDot = new SelectList(dotDangKys, "MaDot", "TenDot");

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