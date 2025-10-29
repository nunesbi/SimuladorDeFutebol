# 🏆 Jogo de Futebol – Simulador de Console (.NET 8)

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=.net&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual_Studio-5C2D91?style=for-the-badge&logo=visual-studio&logoColor=white)

---

## 📖 Descrição
Este projeto é uma **aplicação console em C#** que simula um **jogo de futebol** entre dois times, utilizando conceitos de **Programação Orientada a Objetos (POO)** — **sem herança**, mas com **associação, agregação e composição**.  

A simulação mostra as falas dos técnicos, ações de ataque e defesa e até um **gol com placar atualizado** no console.

---

## ⚙️ Estrutura do Projeto

📁 **Solução:** `JogoDeFutebol`  
📄 **Projeto:** `SimuladorFutebolConsole`

JogoDeFutebol
│
├── SimuladorFutebolConsole
│ ├── Program.cs
│ ├── Bola.cs
│ ├── Atacante.cs
│ ├── Goleiro.cs
│ ├── Tecnico.cs
│ ├── Juiz.cs
│ ├── Time.cs
│ ├── Trava.cs
│ └── SimuladorFutebolConsole.csproj
│
└── README.md


---

## 🧱 Classes e Relações

### ⚽ **Bola**
- **Atributos:** `Cor`, `EmMovimento`  
- **Métodos:** `Chutar()`, `Parar()`

### 🧤 **Goleiro**
- **Atributos:** `Nome`, `Trava`  
- **Métodos:** `Defender(Bola bola)`  
- **Relação:** *Composição* → o goleiro contém uma `Trava`.

### 👟 **Atacante**
- **Atributos:** `Nome`  
- **Métodos:** `Chutar(Bola bola)`

### 🧠 **Técnico**
- **Atributos:** `Nome`  
- **Métodos:** `OrientarTime()`

### ⚖️ **Juiz**
- **Atributos:** `Nome`  
- **Métodos:** `ApitarInicio(Time, Time)`, `ApitarFim()`  
- **Relação:** *Associação* → o juiz interage com os times, mas não os “possui”.

### 🏟️ **Time**
- **Atributos:** `Nome`, `Atacante`, `Goleiro`, `Técnico`  
- **Relação:** *Agregação* → o time agrega jogadores e técnico (eles existem fora do time).

### 🦶 **Trava**
- **Atributos:** `Material`, `Estado`  
- **Métodos:** `SegurarBola()`

---

## 🎮 Execução do Jogo

Durante a execução, o console exibe:
1. O juiz apita o início do jogo  
2. Os técnicos orientam seus times  
3. O atacante adversário chuta e o goleiro tenta defender  
4. O atacante do time 1 chuta e faz um gol  
5. O placar é mostrado e o juiz encerra a partida  

---

## 🖥️ Exemplo de Saída

Anderson Daronco apita o início da partida entre Corinthians e Barcelona!

Tite: Vamos atacar com tudo e marcar forte!
Guardiola: Vamos atacar com tudo e marcar forte!

--- Primeiro Lance ---

Messi correu e chutou! A bola foi chutada e está em movimento!
Cássio defendeu! A trava ajudou na defesa!

--- Segundo Lance ---
Ronaldo correu e chutou! A bola foi chutada e está em movimento!

GOOOOOOL!!! Ronaldo marca para o Corinthians!

--- Placar Parcial ---
Corinthians: 1 | Barcelona: 0

Anderson Daronco apita o fim do jogo!

Jogo Encerrado!
Placar Final: Corinthians 1 x 0 Barcelona


---

## 🧩 Conceitos de POO Aplicados

| Conceito       | Exemplo na Aplicação                                   |
|----------------|--------------------------------------------------------|
| **Associação** | Juiz → Times                                           |
| **Agregação**  | Time → Atacante, Goleiro, Técnico                      |
| **Composição** | Goleiro → Trava                                        |

---

## 🚀 Como Executar

1. Abra o projeto no **Visual Studio** ou **VS Code**  
2. Certifique-se de que o arquivo `.csproj` contém:  
   ```xml
   <TargetFramework>net8.0</TargetFramework>
   <OutputType>Exe</OutputType>

3. Compile e execute o projeto com:
   dotnet run
4. Observe a simulação do jogo no console 🎉

👨‍💻 Autor

Desenvolvido por Bianca Nunes

💬 Projeto acadêmico de Programação Orientada a Objetos (POO) em C# Console
