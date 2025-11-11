using GestaoDeBiblioteca.Data;
using GestaoDeBiblioteca.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestaoDeBiblioteca.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly AppDbContext _context;
        public CategoriasController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var Categorias = _context.Categorias.ToList();
            return View(Categorias);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public IActionResult Create(Categoria categoria)
        {
            if (ModelState.IsValid)
            {
                _context.Categorias.Add(categoria);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(categoria);
        }

        public IActionResult Edit(int id)
        {
            var categoria = _context.Categorias.Find(id);
            return View(categoria);
        }

        [HttpPost]

        public IActionResult Edit(Categoria categoria)
        {
            if (ModelState.IsValid)
            {
                _context.Categorias.Update(categoria);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(categoria);
        }


        public IActionResult Delete(int id)
        {
            var categoria = _context.Categorias.Find(id);
            _context.Categorias.Remove(categoria);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
