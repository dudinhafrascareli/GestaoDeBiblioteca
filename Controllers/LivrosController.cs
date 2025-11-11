using GestaoDeBiblioteca.Data;
using GestaoDeBiblioteca.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestaoDeBiblioteca.Controllers
{
    public class LivrosController : Controller
    {

        private readonly AppDbContext _context;
        public LivrosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var Livros = _context.Livros.ToList();
            return View(Livros);
        }

        public IActionResult Create()
        {
            ViewData["Categorias"] = new SelectList(_context.Categorias, "Id", "Nome");
            return View();
        }
        [HttpPost]
        public IActionResult Create(Livro livro)
        {
            if (ModelState.IsValid)
            {
                _context.Livros.Add(livro);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(livro);
        }

        public IActionResult Edit(int id)
        {
            var livro = _context.Livros.Find(id);
            return View(livro);
        }

        [HttpPost]

        public IActionResult Edit(Livro livro)
        {
            if (ModelState.IsValid)
            {
                _context.Livros.Update(livro);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(livro);
        }

        public IActionResult Delete(int id)
        {
            var livro = _context.Livros.Find(id);
            _context.Livros.Remove(livro);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
