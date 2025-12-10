namespace Paradigma.Tarefa2.Entidade
{
    public class Node
    {
        public int Valor { get; set; }
        public Node Esquerda { get; set; }
        public Node Direita { get; set; }

        public Node(int valor)
        {
            Valor = valor;
        }
    }
}
