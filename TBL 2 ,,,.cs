//1.O que significa polimorfismo?

//É a capacidade de diferentes classes utilizarem o mesmo método, mas apresentarem comportamentos diferentes.

//2. Qual é a função da palavra-chave virtual?

//Permite que um método de uma classe base seja sobrescrito pelas classes filhas.

//3. Qual é a função da palavra-chave override?

//Permite sobrescrever um método virtual ou abstrato da classe base, criando um comportamento específico na classe filha.

//4. O que acontece quando chamamos um método sobrescrito através de uma referência da classe base?

//O C# executa a versão do método correspondente ao objeto que foi criado, e não ao tipo da referência.

//5. Qual é a diferença entre implementar uma interface e herdar de uma classe?

//Herdar de uma classe permite reutilizar atributos e métodos. Implementar uma interface obriga a classe a seguir um conjunto de métodos e propriedades definidos.

//6. Por que uma classe abstrata não pode ser instanciada?

//orque ela serve como modelo para outras classes e pode possuir métodos sem implementação.

//7. Qual é a diferença entre um método concreto e um método abstrato?

//Um método concreto possui implementação, enquanto um método abstrato apenas declara o método, deixando sua implementação para as classes filhas.

//8. Qual é a diferença entre virtual e abstract?
//- virtual: possui implementação, mas permite sobrescrita.
//- abstract: não possui implementação e exige que a classe filha implemente o método.
//9. Por que uma List<Funcionario> pode armazenar objetos Gerente e Programador?

//Porque Gerente e Programador herdam da classe Funcionario, podendo ser tratados como objetos do tipo base.

//10. Qual é a principal vantagem de utilizar polimorfismo em sistemas maiores?

//Facilita a manutenção, reutilização e expansão do código, permitindo adicionar novos comportamentos sem modificar toda a estrutura do sistema
//Parte 2 — Exercício Prático 1: Sistema de pagamentos
using System;
using System.Collections.Generic;

class Pagamento
{
    public virtual void ProcessarPagamento()
    {
        Console.WriteLine("Processando pagamento...");
    }
}

class CartaoCredito : Pagamento
{
    public override void ProcessarPagamento()
    {
        Console.WriteLine("Pagamento realizado com Cartão de Crédito.");
    }
}

class BoletoBancario : Pagamento
{
    public override void ProcessarPagamento()
    {
        Console.WriteLine("Pagamento realizado por Boleto Bancário.");
    }
}

class Pix : Pagamento
{
    public override void ProcessarPagamento()
    {
        Console.WriteLine("Pagamento realizado via Pix.");
    }
}

class Program
{
    static void Main()
    {
        List<Pagamento> pagamentos = new List<Pagamento>();

        pagamentos.Add(new CartaoCredito());
        pagamentos.Add(new BoletoBancario());
        pagamentos.Add(new Pix());

        foreach (Pagamento pagamento in pagamentos)
        {
            pagamento.ProcessarPagamento();
        }

        Console.ReadKey();
    }
}
//Parte 3 — Exercício Prático 2: Funcionários


abstract class Funcionario
{
    public abstract double CalcularSalario();
}

class Gerente : Funcionario
{
    public override double CalcularSalario()
    {
        return 5000 + 2000;
    }
}

class Programador : Funcionario
{
    public override double CalcularSalario()
    {
        return 4000 + 1000;
    }
}

class Program
{
    static void Main()
    {
        List<Funcionario> funcionarios = new List<Funcionario>();

        funcionarios.Add(new Gerente());
        funcionarios.Add(new Programador());

        foreach (Funcionario funcionario in funcionarios)
        {
            Console.WriteLine("Salário: R$ " + funcionario.CalcularSalario());
        }

        Console.ReadKey();
    }
}
