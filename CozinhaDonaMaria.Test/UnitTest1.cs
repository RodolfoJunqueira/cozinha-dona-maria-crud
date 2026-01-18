using CozinhaDonaMaria.Model;
using CozinhaDonaMaria.Model.Repositories;

namespace CozinhaDonaMaria.Test
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        /// <summary>
        ///  [Test]
        ///public void IncluirIngrediente1()
        ///{
        ///    RepositoryIngrediente _Rep = new RepositoryIngrediente();
        ///    Ingrediente oIngr = new Ingrediente();
        ///    oIngr.Nome = $"Ingrediente {DateTime.Now.ToString()}";
        ///    oIngr.Descricao = "Teste de inclusão";
        ///    _Rep.Incluir(oIngr);
        ///    Assert.Pass(oIngr.Id.ToString());
        ///}
        /// </summary>



        [Test]
        public void AlterarIngrediente()
        {
            RepositoryIngrediente _Rep = new RepositoryIngrediente();
            Ingrediente oIngr = new Ingrediente();
            oIngr.Id = 2;
            oIngr.Nome = $"Ingrediente Alterado {DateTime.Now.ToString()}";
            oIngr.Descricao = "TESTE de ALTERAÇÃO";
            _Rep.Alterar(oIngr);
            Assert.Pass();
        }

       

    }
}