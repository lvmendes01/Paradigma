using Paradigma.Tarefa2.Services;


Console.WriteLine("Hello, World!");
int[] cenario1 = { 3, 2, 1, 6, 0, 5 };
int[] cenario2 = { 7, 5, 13, 9, 1, 6, 4 };

Console.WriteLine("===== Cenário 1 =====");
var arv1 = ArvoreService.ConstruirArvore(cenario1);
ArvoreService.Imprimir(arv1);

Console.WriteLine("\n===== Cenário 2 =====");
var arv2 = ArvoreService.ConstruirArvore(cenario2);
ArvoreService.Imprimir(arv2);

Console.ReadKey();