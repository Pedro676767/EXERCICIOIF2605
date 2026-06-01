using System.ComponentModel.Design;

string nome;
int chamada, mes, senhamestre, senhateste;

Console.WriteLine("Digite o seu nome completo: ");
nome = Console.ReadLine();

Console.WriteLine("Digite o seu numero de chamada: ");
chamada = int.Parse(Console.ReadLine());

senhamestre = chamada + mes;

Console.WriteLine("digite uma senha para abrir o cofre: ");
senhateste = int.Parse(Console.ReadLine());

if (senhamestre == senhateste);
{
    Console.WriteLine(nome + ", desbloqueada com sucesso");
}
else
{
    Console.WriteLine(nome + ", acesso negado");


}