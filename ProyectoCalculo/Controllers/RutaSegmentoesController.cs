using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ProyectoCalculo.Data;
using ProyectoCalculo.Models;
using ProyectoCalculo.Services;
using System.Threading.Tasks;

namespace ProyectoCalculo.Controllers
{
    public class RutaSegmentoesController : Controller
    {
        private ProyectoCalculoContext db = new ProyectoCalculoContext();

        private readonly CalcularConsumo _vehiculoService = new CalcularConsumo();

        private readonly GogleMapsServices _mapsService = new GogleMapsServices();

       
        // GET: RutaSegmentoes
        public async Task<ActionResult> Index()
        {

            var tipos = db.TipoVehiculoes
                .OrderBy(t => t.Nombre)
                .ToList();

            // La clave debe coincidir con el name del DropDownList: "IdTipoVehiculo"
            ViewBag.IdTipoVehiculo = new SelectList(
                tipos,                  // items
                "IdTipoVehiculo",       // dataValueField
                "Nombre"               // dataTextField
            );

            

            return View();
            //return View(db.RutaSegmentoes.ToList());
        }
        [HttpPost]
        public async Task<ActionResult> CalcularRuta(int idTipoVehiculo)
        {
            string origen = "14.6349,-90.5069"; // Ciudad de Guatemala
            string destino = "14.4394,-90.7889"; // Antigua Guatemala

            var tipo = db.TipoVehiculoes.FirstOrDefault(t => t.IdTipoVehiculo == idTipoVehiculo);
            if (tipo == null) return Json(new { ok = false, msg = "Tipo de vehículo inválido." });

            double consumoBaseL100 = (double)tipo.ConsumoGasolina;

            var segmentos = await _mapsService.ObtenerRutaAsync(origen, destino);

            List<(decimal lat, decimal lng)> puntos = new List<(decimal lat, decimal lng)>();
            foreach (var seg in segmentos)
            {
                puntos.Add(((decimal lat, decimal lng))(lat: seg.LatInicio, lng: seg.LngInicio));
                puntos.Add(((decimal lat, decimal lng))(lat: seg.LatFin, lng: seg.LngFin));
            }

            var elevaciones = await _mapsService.ObtenerElevacionesAsync(puntos);

            // 4️ Asignar altitudes a los segmentos
            for (int i = 0; i < segmentos.Count; i++)
            {
                segmentos[i].AltInicio = elevaciones[i * 2];
                segmentos[i].AltFin = elevaciones[i * 2 + 1];

                if (segmentos[i].DistanciaMetros.HasValue && segmentos[i].Pendiente.HasValue)
                {
                    double distanciaKm = (double)segmentos[i].DistanciaMetros.Value / 1000;
                    double pendiente = (double)segmentos[i].Pendiente.Value;
                    segmentos[i].ConsumoLitros = (decimal)_vehiculoService.CalcularConsumoVehiculos(distanciaKm, pendiente, consumoBaseL100);
                }
            }

            decimal consumoTotal = segmentos
        .Where(s => s.DistanciaMetros.HasValue && s.Pendiente.HasValue)
        .Sum(s =>
        {
            double distanciaKm = (double)s.DistanciaMetros.Value / 1000;
            double pendiente = (double)s.Pendiente.Value;
            return (decimal)_vehiculoService.CalcularConsumoVehiculos(distanciaKm, pendiente, consumoBaseL100);
        });

            ViewBag.ConsumoTotal = consumoTotal;

            return Json(new { ok = true, consumoTotal });
        }


        // GET: RutaSegmentoes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RutaSegmento rutaSegmento = db.RutaSegmentoes.Find(id);
            if (rutaSegmento == null)
            {
                return HttpNotFound();
            }
            return View(rutaSegmento);
        }

        // GET: RutaSegmentoes/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: RutaSegmentoes/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdRuta,LatInicio,LngInicio,LatFin,LngFin,AltInicio,AltFin,DistanciaMetros")] RutaSegmento rutaSegmento)
        {
            if (ModelState.IsValid)
            {
                db.RutaSegmentoes.Add(rutaSegmento);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(rutaSegmento);
        }

        // GET: RutaSegmentoes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RutaSegmento rutaSegmento = db.RutaSegmentoes.Find(id);
            if (rutaSegmento == null)
            {
                return HttpNotFound();
            }
            return View(rutaSegmento);
        }

        // POST: RutaSegmentoes/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdRuta,LatInicio,LngInicio,LatFin,LngFin,AltInicio,AltFin,DistanciaMetros")] RutaSegmento rutaSegmento)
        {
            if (ModelState.IsValid)
            {
                db.Entry(rutaSegmento).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(rutaSegmento);
        }

        // GET: RutaSegmentoes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RutaSegmento rutaSegmento = db.RutaSegmentoes.Find(id);
            if (rutaSegmento == null)
            {
                return HttpNotFound();
            }
            return View(rutaSegmento);
        }

        // POST: RutaSegmentoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            RutaSegmento rutaSegmento = db.RutaSegmentoes.Find(id);
            db.RutaSegmentoes.Remove(rutaSegmento);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
