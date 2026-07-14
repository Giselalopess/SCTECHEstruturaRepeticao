int i = 0;
while (i < 30)
{
    i += 1;
    Console.WriteLine(i);
}

//Calcule e exiba a tabuada do 2 ate o 20;

int multiplicador = 0;
while (multiplicador <= 20)
{
    Console.WriteLine($"2 x {multiplicador} = {2 * multiplicador}");
    multiplicador++;
}


//Crie um validador de entrada de dados
// enquanto o usuario não digitar um numero de entre 1 a 10
// peça para ele digitar novamente e indique opção errada

int numero = 0;
while (numero < 1 || numero > 10)
{
    Console.WriteLine("Digite um numero entre 1 e 10: ");
    numero = Convert.ToInt32(Console.ReadLine());
    if (numero < 1 || numero > 10)
    {
        Console.WriteLine("Opção invalida, digite novamente um número entre 1 e 10");


    }

}


/// Validação completa de input


Console.WriteLine("Digite um numero:");
bool ehNumero = int.TryParse(Console.ReadLine(), out int num);

while (!ehNumero)
{
    Console.WriteLine("Valor invalido, Digite um numero");
    ehNumero = int.TryParse(Console.ReadLine(), out num);
}

Console.WriteLine("O numero digitado foi: " + num);