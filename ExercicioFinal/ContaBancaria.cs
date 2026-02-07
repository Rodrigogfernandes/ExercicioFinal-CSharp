namespace ExercicioFinal {
    internal class ContaBancaria {

        public int Numero { get; private set; }
        public string Titular { get; set; }
        public double Saldo { get; private set; }

        public string menu = "Digite 1 para depositar\nDigite 2 para sacar\nDigite 3 para sair\nEscolha uma opcao: ";
        public string OperacaoRealizada = " ";



        public void Depositar(double quantia) {
            Saldo += quantia;
        }
        public void Sacar(double quantia) {
            Saldo -= quantia + 5.0;
        }
        public ContaBancaria(int numero, string titular) {
            Numero = numero;
            Titular = titular;
        }

        public ContaBancaria(int numero, string titular, double saldo) : this(numero, titular) {
            Saldo = saldo;
        }

        public void Reset() {
            Numero = 0;
            Titular = " ";
            Saldo = 0.0;
            OperacaoRealizada = " ";
        }

        public override string ToString() {
            return @$"
      ██████╗ ██████╗ ███╗   ██╗ ██████╗ ██████╗     ████████╗███████╗ █████╗ ███╗   ███╗     Conta: {Numero}
      ██╔══██╗██╔══██╗████╗  ██║██╔════╝██╔═══██╗    ╚══██╔══╝██╔════╝██╔══██╗████╗ ████║     Titular: {Titular}
      ██████╔╝███████║██╔██╗ ██║██║     ██║   ██║       ██║   █████╗  ███████║██╔████╔██║     Saldo: {Saldo:C}
      ██╔══██╗██╔══██║██║╚██╗██║██║     ██║   ██║       ██║   ██╔══╝  ██╔══██║██║╚██╔╝██║      
      ██████╔╝██║  ██║██║ ╚████║╚██████╗╚██████╔╝       ██║   ███████╗██║  ██║██║ ╚═╝ ██║
      ╚═════╝ ╚═╝  ╚═╝╚═╝  ╚═══╝ ╚═════╝ ╚═════╝        ╚═╝   ╚══════╝╚═╝  ╚═╝╚═╝     ╚═╝
      {OperacaoRealizada}
";
        }
    }
}


