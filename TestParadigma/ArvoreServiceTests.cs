using Paradigma.Tarefa2.Services;

namespace TestParadigma
{
    public class ArvoreServiceTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Deve_Criar_Raiz_Corretamente_Cenario1()
        {
            int[] arr = { 3, 2, 1, 6, 0, 5 };

            var raiz = ArvoreService.ConstruirArvore(arr);

            Assert.NotNull(raiz);
            Assert.AreEqual(6, raiz.Valor);
        }

        [Test]
        public void Deve_Criar_Raiz_Corretamente_Cenario2()
        {
            int[] arr = { 7, 5, 13, 9, 1, 6, 4 };

            var raiz = ArvoreService.ConstruirArvore(arr);

            Assert.NotNull(raiz);
            Assert.AreEqual(13, raiz.Valor);
        }

        [Test]
        public void Galho_Esquerdo_Deve_Ser_Correto_Cenario1()
        {
            int[] arr = { 3, 2, 1, 6, 0, 5 };

            var raiz = ArvoreService.ConstruirArvore(arr);

            Assert.AreEqual(3, raiz.Esquerda.Valor);
            Assert.AreEqual(2, raiz.Esquerda.Direita.Valor);
            Assert.AreEqual(1, raiz.Esquerda.Direita.Direita.Valor);
        }

        [Test]
        public void Galho_Direito_Deve_Ser_Correto_Cenario1()
        {
            int[] arr = { 3, 2, 1, 6, 0, 5 };

            var raiz = ArvoreService.ConstruirArvore(arr);

            Assert.AreEqual(5, raiz.Direita.Valor);
            Assert.AreEqual(0, raiz.Direita.Direita.Valor);
        }

        [Test]
        public void Deve_Lidar_Array_Vazio()
        {
            int[] arr = { };

            var raiz = ArvoreService.ConstruirArvore(arr);

            Assert.IsNull(raiz);
        }

        [Test]
        public void Galhos_Devem_Ser_Corretos_Cenario2()
        {
            int[] arr = { 7, 5, 13, 9, 1, 6, 4 };

            var raiz = ArvoreService.ConstruirArvore(arr);

            // esquerda
            Assert.AreEqual(7, raiz.Esquerda.Valor);
            Assert.AreEqual(5, raiz.Esquerda.Direita.Valor);

            // direita
            Assert.AreEqual(9, raiz.Direita.Valor);
            Assert.AreEqual(6, raiz.Direita.Direita.Valor);
            Assert.AreEqual(4, raiz.Direita.Direita.Direita.Valor);
            Assert.AreEqual(1, raiz.Direita.Direita.Direita.Direita.Valor);
        }
    }
}