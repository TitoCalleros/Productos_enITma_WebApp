using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebProductos.srProductos;

namespace WebProductos.Controllers
{
    public class ProductosController : Controller
    {
        
        private readonly ProductoWcfClient client = new ProductoWcfClient();

        public async Task<ActionResult> Index()
        {
            try
            {
                var productos = await client.RecuperarCatalogoAsync();
                return View(productos);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error al obtener los productos: {ex.Message}";
                return View("Error");
            }            
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Create(CreacionProductoDTO producto) 
        { 
            if (!ModelState.IsValid)
            {
                return View(producto);
            }
            try
            {
                await client.AgregarProductoAsync(producto);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error al agregar el producto: {ex.Message}";
                return View("Error");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                client.Close();
            }
            base.Dispose(disposing);
        }
    }
}