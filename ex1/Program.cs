using System;

string nome;
int chamada;

Console.WriteLine("Qual o seu nome completo: ");
nome = (Console.ReadLine());

Console.WriteLine("Qual o seu numero da chamada: ");
chamada = int.Parse(Console.ReadLine());

if (chamada % 2 == 0)
{
    Console.WriteLine(nome + "acesso liberado as terças e quintas");
}
else
{
    Console.WriteLine(nome + "acesso liberado as segundas e quartas");
}