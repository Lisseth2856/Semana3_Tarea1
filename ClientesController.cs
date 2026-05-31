using CrudClientesWeb.Data;
using CrudClientesWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrudClientesWeb.Controllers
{
    public class ClientesController : Controller
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Prueba()
{
    return Content("Controlador Clientes funcionando");
}

        // LISTAR
        public IActionResult Index()
        {
            return View(_context.Clientes.ToList());
        }

        // CREAR
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                _context.Clientes.Add(cliente);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(cliente);
        }

        // EDITAR
        public IActionResult Edit(int id)
        {
            var cliente = _context.Clientes.Find(id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        [HttpPost]
        public IActionResult Edit(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // ELIMINAR
        public IActionResult Delete(int id)
        {
            var cliente = _context.Clientes.Find(id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        [HttpPost]
        public IActionResult Delete(Cliente cliente)
        {
            _context.Clientes.Remove(cliente);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}