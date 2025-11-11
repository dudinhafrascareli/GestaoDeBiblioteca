using GestaoDeBiblioteca.Data;
using GestaoDeBiblioteca.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestaoDeBiblioteca.Controllers
{
    public class AlunosController : Controller
    {
        private readonly AppDbContext _context;
        public AlunosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var Alunos = _context.Alunos.ToList();
            return View(Alunos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public IActionResult Create(Aluno aluno)
        {
            if (ModelState.IsValid)
            {
                _context.Alunos.Add(aluno);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(aluno);
        }

        public IActionResult Edit(int id)
        {
            var aluno = _context.Alunos.Find(id);
            return View(aluno);
        }

        [HttpPost]

        public IActionResult Edit(Aluno aluno)
        {
            if (ModelState.IsValid)
            {
                _context.Alunos.Update(aluno);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(aluno);
        }

        public IActionResult Delete(int id)
        {
            var aluno = _context.Alunos.Find(id);
            _context.Alunos.Remove(aluno);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
