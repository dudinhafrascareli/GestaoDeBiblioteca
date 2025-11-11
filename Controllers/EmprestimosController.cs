using GestaoDeBiblioteca.Data;
using GestaoDeBiblioteca.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestaoDeBiblioteca.Controllers
{
    public class EmprestimosController : Controller
    {
        private readonly AppDbContext _context;
        public EmprestimosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var Emprestimos = _context.Emprestimos.Include(e => e.Livro).Include(e => e.Aluno).ToList();
            return View(Emprestimos);
        }

        public IActionResult Create()
        {
            ViewData["Livros"] = new SelectList(_context.Livros, "Id", "Titulo");
            ViewData["Alunos"] = new SelectList(_context.Alunos, "Id", "Nome");
            return View();
        }

        [HttpPost]

        public IActionResult Create(Emprestimo emprestimo)
        {

            var livro = _context.Livros.Find(emprestimo.LivroId);
            ViewData["Livros"] = new SelectList(_context.Livros, "Id", "Titulo");
            ViewData["Alunos"] = new SelectList(_context.Alunos, "Id", "Nome");
            if (livro == null)
            {
                ViewData["Livros"] = new SelectList(_context.Livros, "Id", "Titulo");
                ViewData["Alunos"] = new SelectList(_context.Alunos, "Id", "Nome");
                ViewBag.MensagemErro = "Livro não encontrado!";
                return View(emprestimo);
            }

            if (livro.Estoque <= 0)
            {
                ViewData["Livros"] = new SelectList(_context.Livros, "Id", "Titulo");
                ViewData["Alunos"] = new SelectList(_context.Alunos, "Id", "Nome");
                ViewBag.MensagemErro = "Este livro não tem mais estoque!";
                return View(emprestimo);
            }

            livro.Estoque = livro.Estoque - 1;

            emprestimo.DataEmprestimo = DateTime.Now;

            if (ModelState.IsValid)
            {
                _context.Emprestimos.Add(emprestimo);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(emprestimo);
        }

        public IActionResult Devolver(int id)
        {
            var emprestimo = _context.Emprestimos.Find(id);
            if (emprestimo == null) return NotFound();

            var livro = _context.Livros.Find(emprestimo.LivroId);
            if (livro != null)
            {
                livro.Estoque += 1;
            }

            _context.Emprestimos.Remove(emprestimo);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var emprestimo = _context.Emprestimos.Find(id);
            return View(emprestimo);
        }

        [HttpPost]

        public IActionResult Edit(Emprestimo emprestimo)
        {
            if (ModelState.IsValid)
            {
                _context.Emprestimos.Update(emprestimo);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(emprestimo);
        }


        public IActionResult Delete(int id)
        {
            var emprestimo = _context.Emprestimos.Find(id);
            _context.Emprestimos.Remove(emprestimo);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
