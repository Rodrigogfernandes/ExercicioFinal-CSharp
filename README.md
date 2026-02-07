# 🏦 Banco Team – Sistema Bancário em C# (Console)

Projeto desenvolvido em **C#** com foco em **lógica de programação** e **Programação Orientada a Objetos (POO)**. O sistema simula operações bancárias básicas em um aplicativo de **console**, permitindo criar contas, realizar depósitos, saques e gerenciar múltiplos usuários.

---

## 📌 Funcionalidades

* Criar conta bancária
* Depósito inicial opcional
* Realizar **depósitos**
* Realizar **saques** (com taxa fixa de R$ 5,00)
* Validação de valores inválidos
* Exibição dinâmica de saldo, titular e número da conta
* Mensagens de feedback das operações
* Reset da conta para novo usuário
* Interface em console com **ASCII Art**

---

## 🧠 Conceitos aplicados

* Programação Orientada a Objetos (POO)

  * Classes
  * Encapsulamento
  * Métodos
  * Construtores
  * Override de `ToString()`
* Estruturas de repetição (`while`)
* Estruturas condicionais (`if / else`)
* Validação de entrada do usuário
* Manipulação de dados no console

---

## 🛠️ Tecnologias utilizadas

* **C#**
* **.NET Console Application**
* **Visual Studio**
* **Git & GitHub**

---

## ▶️ Como executar o projeto

1. Clone o repositório:

```bash
git clone https://github.com/Rodrigogfernandes/ExercicioFinal-CSharp.git
```

2. Abra o projeto no **Visual Studio**

3. Execute o projeto (`Ctrl + F5` ou `dotnet run`)

---

## 🧾 Estrutura do projeto

```
ExercicioFinal/
│
├── Program.cs          # Fluxo principal do sistema
├── ContaBancaria.cs    # Classe de domínio da conta bancária
├── README.md           # Documentação do projeto
└── .gitignore
```

---

## 💡 Regras do sistema

* Depósitos devem ser **maiores que zero**
* Saques não podem exceder o saldo disponível
* Cada saque possui taxa fixa de **R$ 5,00**
* O sistema permite criar **novas contas** sem reiniciar o programa

---

## 📚 Objetivo do projeto

Este projeto foi desenvolvido com fins **educacionais**, visando reforçar:

* Lógica de programação
* Boas práticas em C#
* Organização de código
* Uso correto de objetos e estado

---

## 👤 Autor

**Rodrigo Guedes**
Estudante de desenvolvimento e entusiasta de C#

📌 GitHub: [https://github.com/Rodrigogfernandes](https://github.com/Rodrigogfernandes)

---

⭐ Se este projeto te ajudou ou serviu como estudo, deixe uma estrela no repositório!
