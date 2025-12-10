using Paradigma.Tarefa2.Entidade;
using System;

namespace Paradigma.Tarefa2.Services
{
    public static  class ArvoreService
    {
        public static Node ConstruirArvore(int[] arr)
        {
            if (arr == null || arr.Length == 0)
                return null;


            int max = arr.Max();
            int pos = Array.IndexOf(arr, max);

            Node raiz = new Node(max);

            var esquerda = arr.Take(pos).OrderByDescending(x => x).ToList();

            var direita = arr.Skip(pos + 1).OrderByDescending(x => x).ToList();

            raiz.Esquerda = MontarCadeia(esquerda);

            raiz.Direita = MontarCadeia(direita);

            return raiz;
        }

        private static Node MontarCadeia(List<int> valores)
        {
            if (valores == null || valores.Count == 0)
                return null;

            Node root = new Node(valores[0]);
            Node atual = root;

            for (int i = 1; i < valores.Count; i++)
            {
                atual.Direita = new Node(valores[i]); 
                atual = atual.Direita;
            }

            return root;
        }

        public static void Imprimir(Node node, string indent = "", bool ultimo = true)
        {
            if (node == null)
                return;

            Console.Write(indent);
            Console.Write(ultimo ? "└─" : "├─");
            Console.WriteLine(node.Valor);

            indent += ultimo ? "  " : "| ";

            Imprimir(node.Esquerda, indent, false);
            Imprimir(node.Direita, indent, true);
        }
    }
}
