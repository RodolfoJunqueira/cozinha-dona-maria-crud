using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CozinhaDonaMaria.Model.Repositories
{
    /// <summary>
    /// Antes era assim:
    /// 
    /// internal class RepositoryIngrediente
    /// {
    /// }
    /// </summary>
    public class RepositoryIngrediente
    {
        private CozinhaDonaMariaContext db;
    

        public RepositoryIngrediente()
        {
                db = new CozinhaDonaMariaContext();
        }

        /// <summary>
        /// 1° Modelo de Incluir na Programação:
        /// </summary>
        /// <param name="oIngrediente"></param>
        /// <returns></returns>
        public Ingrediente Incluir(Ingrediente oIngrediente)
        {
            db.Entry(oIngrediente).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            db.SaveChanges();
            return oIngrediente;
        }

        /// <summary>
        /// 2° Modelo de Incluir na Programação:
        /// </summary>
        /// <param name="oIngrediente"></param>
        /// <returns></returns>
        public Ingrediente Incluir2(Ingrediente oIngrediente)
        {
            db.Ingredientes.Add(oIngrediente);   
            db.SaveChanges();
            return oIngrediente;
        }

        public void Alterar(Ingrediente oIngrediente)
        {
            db.Entry(oIngrediente).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            db.SaveChanges();
        }


        public void Excluir(Ingrediente oIngrediente)
        {
            db.Entry(oIngrediente).State = Microsoft.EntityFrameworkCore.EntityState.Deleted;
            db.SaveChanges();
        }

        public void Excluir2(Ingrediente oIngrediente)
        {
            db.Ingredientes.Remove(oIngrediente);
            db.SaveChanges();
        }

        public void Excluir(int id)
        {
            Ingrediente ig = db.Ingredientes.Find(id);
            db.Ingredientes.Remove(ig);
            db.SaveChanges();
        }

        public Ingrediente? Seleccionar(int id)
        {
            return db.Ingredientes.Find(id);
        }
        public List<Ingrediente> SelecionarTodos()
        {
            return (from p in db.Ingredientes orderby p.Nome select p).ToList();

        }

        public  void Dispose()
        {
            db.Dispose();
        }
    }
}
