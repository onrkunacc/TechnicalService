using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComponentApp.Web.Controllers
{
    public class ParcaController : Controller
    {
        private readonly IParcaService _parcaService;

        public ParcaController(IParcaService parcaService)
        {
            _parcaService = parcaService;
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var parca = _parcaService.GetParcaById(id);
            if (parca == null)
            {
                return NotFound();
            }

            return View(parca);
        }
        public IActionResult Index()
        {
            var parcalar = _parcaService.GetAllParcalar();
            return View(parcalar);
        }

        [HttpGet]
        public IActionResult Create() 
        {
            return View();        
        }

        [HttpPost]
        public IActionResult Create(Parca parca)
        {
            if (ModelState.IsValid)
            {
                _parcaService.AddParca(parca);
                return RedirectToAction("Index");
            }
            return View(parca);

        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var parca = _parcaService.GetParcaById(id);
            if (parca == null)
            {
                return NotFound();
            }
            return View(parca);
        }

        [HttpPost]
        public IActionResult Edit(int id, Parca parca)
        {
            if (id != parca.ParcaId)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                _parcaService.UpdateParca(parca);
                return RedirectToAction("Index");
            }
            return View(parca);
        }


        public IActionResult Delete(int id)
        {
            var parca = _parcaService.GetParcaById(id);

            if (parca == null)
            {
                return NotFound();
            }
            return View(parca);
        }


        // Parça silme işlemi (POST)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _parcaService.DeleteParcaById(id);
            return RedirectToAction("Index");
        }


    }
}
