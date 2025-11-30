using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DotNetAppSqlDb.Models;using System.Diagnostics;

namespace DotNetAppSqlDb.Controllers
{
    public class LivresController : Controller
    {
        private MyDatabaseContext db = new MyDatabaseContext();

        // GET: Livres
        public ActionResult Index()
        {            
            Trace.WriteLine("GET /Livres/Index");
            return View(db.Livrees.ToList());
        }


        // GET: Livres/Create
        public ActionResult Create()
        {
            Trace.WriteLine("GET /Livres/Create");
            return View(new Livre() { AnneePublication = 2000, Disponible = true });
        }

        // POST: Livres/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Titre,Auteur,Genre,AnneePublication,Disponible")] Livre livre)
        {
            Trace.WriteLine("POST /Livres/Create");
            if (ModelState.IsValid)
            {
                db.Livrees.Add(livre);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(livre);
        }

        // GET: Livres/Edit/5
        public ActionResult Edit(int? id)
        {
            Trace.WriteLine("GET /Livres/Edit/" + id);
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Livre livre = db.Livrees.Find(id);
            if (livre == null)
            {
                return HttpNotFound();
            }
            return View(livre);
        }

        // POST: Livres/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "id,Titre,Auteur,Genre,AnneePublication,Disponible")] Livre livre)
        {
            Trace.WriteLine("POST /Livres/Edit/" + livre.ID);
            if (ModelState.IsValid)
            {
                db.Entry(livre).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(livre);
        }

        // GET: Livres/Delete/5
        public ActionResult Delete(int? id)
        {
            Trace.WriteLine("GET /Livres/Delete/" + id);
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Livre livre = db.Livrees.Find(id);
            if (livre == null)
            {
                return HttpNotFound();
            }
            return View(livre);
        }

        // POST: Livres/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Trace.WriteLine("POST /Livres/Delete/" + id);
            DeleteEmprunts(id);
            Livre livre = db.Livrees.Find(id);
            db.Livrees.Remove(livre);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Search()
        {
            Trace.WriteLine("GET /Livres/Search");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Search(string searchString)
        {
            Trace.WriteLine("POST /Livres/Search/" + searchString);
            if(searchString == null)
            {
                RedirectToAction("Index");
            }
            return RedirectToAction("SearchResults", new { searchString = searchString });
        }

        public ActionResult SearchResults(string searchString)
        {
            Trace.WriteLine("GET /Livres/SearchResults/" + searchString);
            if(searchString == null)
            {
                return RedirectToAction("Index");
            }
            List<Livre> livres = db.Livrees.ToList();
            List<Livre> resultats = new List<Livre>();
            foreach(Livre livre in livres)
            {
                if(livre.Titre.ToLower().Contains(searchString.ToLower()))
                    resultats.Add(livre);
            }
            return View(resultats);
        }
        public void DeleteEmprunts(int id)
        {
            List<Emprunt> emprunts = db.Empruntes.ToList();
            foreach (Emprunt emprunt in emprunts)
            {
                if (emprunt.Id_Livre == id)
                    db.Empruntes.Remove(emprunt);
            }
            db.SaveChanges();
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
