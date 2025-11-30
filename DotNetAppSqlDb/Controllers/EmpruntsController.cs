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
    public class EmpruntsController : Controller
    {
        private MyDatabaseContext db = new MyDatabaseContext();

        // GET: Emprunts
        public ActionResult Index()
        {            
            Trace.WriteLine("GET /Emprunts/Index");
            List<Emprunt> emprunts = db.Empruntes.ToList();
            List<EmpruntVue> empruntVues = new List<EmpruntVue>();
            foreach (Emprunt emprunt in emprunts)
            {
                empruntVues.Add(GenerateEmpruntVue(emprunt));
            }
            return View(empruntVues);

        }

        // GET: Emprunts/Create
        public ActionResult Create(int? id)
        {
            Trace.WriteLine("GET /Emprunts/Create/" + id);
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Livre livre = db.Livrees.Find(id);
            if (livre == null)
            {
                return HttpNotFound();
            }
            Emprunt emprunt = new Emprunt();
            emprunt.Id_Livre = livre.ID;
            emprunt.DateLimite = DateTime.Now;
            return View(emprunt);
        }

        // POST: Emprunts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id_Livre,Id_Utilisateur,DateLimite")] Emprunt emprunt)
        {
            Trace.WriteLine("POST /Emprunts/Create" + emprunt.Id_Livre);

            // Voir si l'utilisateur existe
            Utilisateur utilisateur = db.Utilisateures.Find(emprunt.Id_Utilisateur);

            if (ModelState.IsValid && utilisateur != null)
            {
                ChangerDisponible(emprunt.Id_Livre);
                db.Empruntes.Add(emprunt);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(emprunt);
        }

        // GET: Emprunts/Edit/5
        public ActionResult Edit(int? id)
        {
            Trace.WriteLine("GET /Emprunts/Edit/" + id);
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Emprunt emprunt = db.Empruntes.Find(id);
            if (emprunt == null)
            {
                return HttpNotFound();
            }
            return View(emprunt);
        }

        // POST: Emprunts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "id,Id_Livre,Id_Utilisateur,DateLimite")] Emprunt emprunt)
        {
            Trace.WriteLine("POST /Emprunts/Edit/" + emprunt.ID);
            if (ModelState.IsValid)
            {
                db.Entry(emprunt).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(emprunt);
        }

        // GET: Emprunts/Delete/5
        public ActionResult Delete(int? id)
        {
            Trace.WriteLine("GET /Emprunts/Delete/" + id);
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Emprunt emprunt = db.Empruntes.Find(id);
            if (emprunt == null)
            {
                return HttpNotFound();
            }
            EmpruntVue empruntVue = GenerateEmpruntVue(emprunt);
            return View(empruntVue);
        }

        // POST: Emprunts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Trace.WriteLine("POST /Emprunts/Delete/" + id);
            Emprunt emprunt = db.Empruntes.Find(id);
            ChangerDisponible(emprunt.Id_Livre);
            db.Empruntes.Remove(emprunt);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public EmpruntVue GenerateEmpruntVue(Emprunt emprunt)
        {
            Livre livre = db.Livrees.Find(emprunt.Id_Livre);
            Utilisateur utilisateur = db.Utilisateures.Find(emprunt.Id_Utilisateur);
            EmpruntVue empruntVue = new EmpruntVue()
            {
                ID = emprunt.ID,
                TitreLivre = livre.Titre,
                PrenomUtilisateur = utilisateur.Prenom,
                NomUtilisateur = utilisateur.Nom,
                DateLimite = emprunt.DateLimite
            };
            return empruntVue;
        }

        public void ChangerDisponible(int id_livre)
        {
            Livre livre = db.Livrees.Find(id_livre);
            livre.Disponible = !livre.Disponible;
            db.Entry(livre).State = EntityState.Modified;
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
