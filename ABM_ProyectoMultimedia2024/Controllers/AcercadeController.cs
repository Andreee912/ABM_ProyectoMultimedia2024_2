using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ABM_ProyectoMultimedia2024.Controllers
{
    public class AcercadeController : Controller
    {
        // GET: AcercadeController
        public ActionResult Index()
        {
            return View();
        }

        // GET: AcercadeController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AcercadeController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AcercadeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AcercadeController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AcercadeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AcercadeController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AcercadeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
