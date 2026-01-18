using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CozinhaDonaMaria.Model;
using CozinhaDonaMaria.Model.Repositories;
using System.Data.SqlClient;

namespace CozinhaDonaMaria.Controller
{
    public class CIngrediente:IDisposable
    {
        RepositoryIngrediente _Repository;

        public CIngrediente()
        {
            _Repository = new RepositoryIngrediente();
        }

        public List<Ingrediente> SelecionarTodos()
        {
            return _Repository.SelecionarTodos();
        }

        public Ingrediente Incluir(Ingrediente ingrediente)
        {
            return _Repository.Incluir(ingrediente);
        }

        public Ingrediente? Selecionar(int id)
        {
            return _Repository.Seleccionar(id);
        }

        public void Excluir (int id)
        { 
            _Repository.Excluir(id);    
        }
        public void Alterar(Ingrediente ingrediente)
        {
            _Repository.Alterar(ingrediente);
        }
        public void Dispose()
        {
            _Repository.Dispose();
        }
    }

}
