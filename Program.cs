Console.WriteLine("Entendendo as variáveis C#");

int idade = 62;
double altura = 1.82;
string nome = "Pita";
char primeiraLetraDoNome = 'P';
bool ativo = true;

Console.WriteLine($"O meu nome é {nome}");
Console.WriteLine($"E a minha idade é {idade} e a minha altura é {altura}");
Console.WriteLine($"A primeira letra do meu nome é {primeiraLetraDoNome}.");

if (ativo)
{
    Console.WriteLine("O usuário está ativo.");
}
else
{
    Console.WriteLine("O usuário NÃO está ativo.");
}
