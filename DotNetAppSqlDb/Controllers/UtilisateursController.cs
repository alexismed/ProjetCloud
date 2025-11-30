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
    public class UtilisateursController : Controller
    {
        private MyDatabaseContext db = new MyDatabaseContext();

        // GET: Utilisateurs
        public ActionResult Index()
        {            
            Trace.WriteLine("GET /Utilisateurs/Index");
            return View(db.Utilisateures.ToList());
        }


        // GET: Utilisateurs/Create
        public ActionResult Create()
        {
            Trace.WriteLine("GET /Utilisateurs/Create");
            return View(new Utilisateur() { DateNaissance = DateTime.Now });
        }

        // POST: Utilisateurs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nom,Prenom,AdresseEmail,DateNaissance")] Utilisateur utilisateur)
        {
            Trace.WriteLine("POST /Utilisateurs/Create");
            if (ModelState.IsValid)
            {
                db.Utilisateures.Add(utilisateur);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(utilisateur);
        }

        // GET: Utilisateurs/Edit/5
        public ActionResult Edit(int? id)
        {
            Trace.WriteLine("GET /Utilisateurs/Edit/" + id);
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Utilisateur utilisateur = db.Utilisateures.Find(id);
            if (utilisateur == null)
            {
                return HttpNotFound();
            }
            return View(utilisateur);
        }

        // POST: Utilisateurs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "id,Nom,Prenom,AdresseEmail,DateNaissance")] Utilisateur utilisateur)
        {
            Trace.WriteLine("POST /Utilisateurs/Edit/" + utilisateur.ID);
            if (ModelState.IsValid)
            {
                db.Entry(utilisateur).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(utilisateur);
        }

        // GET: Utilisateurs/Delete/5
        public ActionResult Delete(int? id)
        {
            Trace.WriteLine("GET /Utilisateurs/Delete/" + id);
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Utilisateur utilisateur = db.Utilisateures.Find(id);
            if (utilisateur == null)
            {
                return HttpNotFound();
            }
            return View(utilisateur);
        }

        // POST: Utilisateurs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Trace.WriteLine("POST /Utilisateurs/Delete/" + id);
            DeleteEmprunts(id);
            Utilisateur utilisateur = db.Utilisateures.Find(id);
            db.Utilisateures.Remove(utilisateur);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: Utilisateurs/Details/5
        public ActionResult Details(int? id)
        {
            Trace.WriteLine("GET /Utilisateurs/Details/" + id);
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Utilisateur utilisateur = db.Utilisateures.Find(id);
            if (utilisateur == null)
            {
                return HttpNotFound();
            }
            ViewBag.UserID = utilisateur.ID;
            ViewBag.Nom = utilisateur.Nom;
            ViewBag.Prenom = utilisateur.Prenom;
            List<Emprunt> emprunts = db.Empruntes.ToList();
            List<EmpruntVue> empruntVues = new List<EmpruntVue>();
            foreach (Emprunt emprunt in emprunts)
            {
                if (emprunt.Id_Utilisateur == id)
                {
                    Livre livre = db.Livrees.Find(emprunt.Id_Livre);
                    empruntVues.Add(
                        new EmpruntVue()
                        {
                            ID = emprunt.ID,
                            TitreLivre = livre.Titre,
                            DateLimite = emprunt.DateLimite
                        }
                    );
                }
            }
            return View(empruntVues);
        }

        public ActionResult DeleteUserEmprunts(int? id)
        {
            Trace.WriteLine("GET /Utilisateurs/DeleteUserEmprunts/" + id);
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Utilisateur utilisateur = db.Utilisateures.Find(id);
            if (utilisateur == null)
            {
                return HttpNotFound();
            }
            DeleteEmprunts(utilisateur.ID);
            return RedirectToAction("Details", new { id = id });
        }

        public void DeleteEmprunts(int id)
        {
            List<Emprunt> emprunts = db.Empruntes.ToList();
            foreach(Emprunt emprunt in emprunts) 
            {
                if (emprunt.Id_Utilisateur == id)
                {
                    ChangerDisponible(emprunt.Id_Livre);
                    db.Empruntes.Remove(emprunt);
                }
            }
            db.SaveChanges();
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
