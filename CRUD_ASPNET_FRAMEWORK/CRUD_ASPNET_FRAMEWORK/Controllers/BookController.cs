using CRUD_ASPNET_FRAMEWORK.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CRUD_ASPNET_FRAMEWORK.Controllers
{
    public class BookController : Controller
    {
        // GET: Book
        public ActionResult Index()
        {
            using (DbModels context = new DbModels())
            {
                return View(context.Books.ToList());
            }            
        }

        // GET: Book/Details/5
        public ActionResult Details(int id)
        {
            using (DbModels context = new DbModels())
            {
                return View(context.Books.Where(x => x.book_id == id).FirstOrDefault());
            }
        }

        // GET: Book/Create
        public ActionResult Create()
        {
            using (DbModels context = new DbModels())
            {
                // 1. Obtén un único objeto, o null si no se encuentra.
                Books book = context.Books.FirstOrDefault(x => x.book_id == 0);
                //Books book;
                // 2. Si el objeto es null (es decir, no se encontró), inicializa uno nuevo.
                if (book == null)
                {
                    book = new Books();
                }

                // 3. Pasa el objeto (nuevo o existente) a la vista.
                return View(book);
            }
        }

        // POST: Book/Create
        [HttpPost]
        public ActionResult Create(Books books)
        {
            try
            {
                using (DbModels context = new DbModels())
                {
                    context.Books.Add(books);
                    context.SaveChanges();
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Book/Edit/5
        public ActionResult Edit(int id)
        {
            using (DbModels context = new DbModels())
            {
                return View(context.Books.Where(x => x.book_id == id).FirstOrDefault());
            }
        }

        // POST: Book/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, Books books)
        {
            try
            {
                using(DbModels context = new DbModels())
                {
                    context.Entry(books).State = EntityState.Modified;
                    context.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Book/Delete/5
        public ActionResult Delete(int id)
        {
            using (DbModels context = new DbModels())
            {
                return View(context.Books.Where(x => x.book_id == id).FirstOrDefault());
            }
        }

        // POST: Book/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here
                using( DbModels context = new DbModels())
                {
                    Books book = context.Books.Where(x=>x.book_id == id).FirstOrDefault();
                    context.Books.Remove(book);
                    context.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
