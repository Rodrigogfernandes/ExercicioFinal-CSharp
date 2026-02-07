using System;
using System.Globalization;


namespace ExercicioFinal {
    class Program {
        static void Main(string[] args) {
        
            ContaBancaria conta = new ContaBancaria(0000, " ", 0000);

            while (true) {
                
                Console.Write(conta);
                Console.Write("Digite o numero da conta: ");
                int numero = int.Parse(Console.ReadLine());
                Console.Write("Digite o nome do titular da conta: ");
                string titular = Console.ReadLine();

                Console.Write("Havera deposito inicial (s,n)?  ");
                char resp = char.Parse(Console.ReadLine());

                if (resp == 's' || resp == 'S') {
                    Console.Write("Entre com o valor inicial: ");
                    double depositoInicial = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                    conta = new ContaBancaria(numero, titular, depositoInicial);
                }
                else {
                   conta = new ContaBancaria(numero, titular);
                }    
                
                while (true) {
                    Console.Clear();
                    Console.WriteLine(conta);
                    Console.Write(conta.menu);

                    int opcao = int.Parse(Console.ReadLine());
                    if (opcao == 1) {
                        while (true) {
                            Console.Write("Digite o valor do deposito: ");
                            double quantia = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                            if (quantia <= 0) {
                                Console.Clear();
                                conta.OperacaoRealizada = "O depósito deve ser maior que zero!";
                                continue;
                            }
                            else{
                                conta.Depositar(quantia);
                                Console.Clear();
                                conta.OperacaoRealizada = "Depositado realizado com sucesso";
                                break;
                            }
                        }
                        
                        Console.WriteLine(conta);

                    }
                    else if (opcao == 2) {
                        while (true) {
                            Console.Write("Digite o valor do saque: ");
                            double quantia = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                            
                            if (quantia <= 0) {
                                Console.Clear();
                                conta.OperacaoRealizada = "O saque deve ser maior que zero!";
                                continue;
                            }                           
                            else if (quantia > conta.Saldo) {
                                Console.Clear();
                                conta.OperacaoRealizada = "Saldo insuficiente para realizar o saque";
                                continue;
                            }
                            else if (quantia > 0 && quantia <= conta.Saldo) {
                                conta.Sacar(quantia);
                                Console.Clear();
                                conta.OperacaoRealizada = "Saque realizado com sucesso";
                                break;
                            }
                        }                     
                     

                    }
                    if (opcao != 1 && opcao != 2 && opcao != 3) {
                        conta.OperacaoRealizada = "Opcao invalida, digite 1 para deposito ou 2 para saque";
                        continue;
                    }
                    if (opcao == 3) {
                        conta.OperacaoRealizada = " ";
                        Console.Clear();
                        break;
                    }
                }
                                
                Console.WriteLine(conta);
                Console.Write("Deseja Entrar com outro Usuario (s,n)? ");
                char resposta = char.Parse(Console.ReadLine());
                if (resposta == 's' || resposta == 'S') {
                    conta.Reset();
                    Console.Clear();
                    continue;
                }
                else if (resposta == 'n' || resposta == 'N') {
                    
                    Console.WriteLine("\nObrigado por utilizar nosso sistema bancario, volte sempre!");
                    break;
                }
                else {
                    Console.WriteLine("Resposta invalida, digite s para sim ou n para nao");
                    break;
                }
            }



        }
    }
}