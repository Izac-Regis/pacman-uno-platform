# Pac-Man com Uno Platform (C# / XAML)

Este projeto é uma recriação do clássico jogo **Pac-Man**. O grande objetivo aqui foi aplicar conceitos de Orientação a Objetos, arquitetura de software (MVVM) e entender como gerenciar o estado de um jogo em tempo real utilizando tecnologias modernas da plataforma .NET.

Ao invés de ir pelo caminho tradicional de usar Windows Forms ou WPF puro, decidi construir o jogo utilizando o **Uno Platform**. Isso me permitiu usar a sintaxe moderna do WinUI 3 e manter a estrutura aberta para rodar em diferentes plataformas no futuro.

---

## 🛠️ Como o projeto foi estruturado

Para manter o código organizado e fácil de dar manutenção, adotei o padrão **MVVM (Model-View-ViewModel)**. A estrutura de pastas ficou assim:

* **[Engine](file:///PacManUno/Engine):** Contém o motor principal do jogo.
  * `GameEngine.cs`: É o "coração" do jogo. Ele contém a matriz 2D que define o mapa, o timer principal (`System.Timers.Timer`), a lógica de movimento e colisões.
* **[Models](file:///PacManUno/Models):** Contém os objetos de dados puros. 
  * `EntidadeModel.cs`: Define as propriedades básicas de qualquer elemento móvel do jogo (Pac-Man e Fantasmas), como posição X/Y, direção e estado.
* **[ViewModels](file:///PacManUno/ViewModels):** Fazem a ponte entre a lógica de negócios e as telas.
  * O projeto possui três ViewModels separadas: `MenuViewModel`, `JogoViewModel` e `RecordesViewModel`, garantindo que cada tela gerencie seu próprio estado.
* **[Views](file:///PacManUno/Views):** Responsáveis pela interface do usuário.
  * O jogo possui três telas principais em XAML: o Menu Inicial (`TelaMenu`), a tela de gameplay (`TelaJogo`) e a tela de recordes (`TelaRecordes`).
* **[Services](file:///PacManUno/Services):** Serviços auxiliares.
  * `AudioController.cs`: Controla a reprodução dos efeitos sonoros (comendo pastilhas, sirene dos fantasmas, morte, etc.).
  * `ScoreService.cs`: Cuida da persistência dos recordes de pontuação lendo e gravando arquivos JSON locais.

---

## 🧠 Os maiores desafios que enfrentei

Desenvolver um jogo do zero traz desafios bem diferentes de criar sistemas comerciais comuns. Alguns dos problemas reais que precisei resolver foram:

1. **Sincronização entre o Loop do Jogo e a UI Thread:**
   O timer principal (`_gameTimer`) roda em uma thread de background para garantir que o tempo do jogo seja preciso. No entanto, o Uno Platform/WinUI não permite atualizar elementos visuais fora da Thread principal (UI Thread). Precisei contornar isso usando eventos que disparam atualizações no arquivo code-behind da View de forma segura.
   
2. **Fluidez na Movimentação (Fila de Comandos):**
   No Pac-Man original, se você pressionar para virar em uma esquina antes de chegar nela, o jogo guarda a direção e faz a curva assim que o espaço ficar livre. Para replicar isso, criei as variáveis `DirecaoAtual` e `ProximaDirecao`. O jogo tenta virar na direção desejada; se houver parede, ele continua na direção atual até encontrar uma abertura.

3. **Inteligência Artificial (IA) dos Fantasmas:**
   Para manter os fantasmas dinâmicos sem pesar o processamento, implementei uma lógica em que, a cada interseção no mapa, eles decidem aleatoriamente para onde ir, excluindo a direção de onde acabaram de vir (para evitar que fiquem indo e voltando no mesmo lugar).

---

## ⚙️ Como executar o projeto na sua máquina

### Requisitos
* **.NET 10 SDK** (instalado na máquina)
* **IDE:** Visual Studio 2022 ou VS Code (com a extensão C# Dev Kit instalada)

### 💜 Passos para rodar (Visual Studio 2022)
1. Clone o repositório e abra o arquivo `PacManUno.sln`.
2. Defina o projeto `PacManUno` como o projeto de inicialização.
3. Clique em "Iniciar" (ou aperte `F5`).

### 💻 Passos para rodar (VS Code / Terminal)
1. Clone o repositório e abra a pasta do projeto no VS Code.
2. Abra o terminal integrado (`Ctrl + '`).
3. Execute o comando abaixo para compilar e rodar a versão Desktop:
   ```bash
   dotnet run --project PacManUno -f net10.0-desktop
   ```
*(Nota de ambiente: Caso utilize Windows 11 com o Smart App Control ativado, pode ser necessário rodar o projeto de um Dev Drive ou desativar o bloqueio temporário de binários não assinados)*

---

## 🚀 O que pretendo melhorar no futuro

Como este é um projeto de aprendizado acadêmico, ainda existem várias melhorias que quero implementar para deixá-lo mais robusto:
* [ ] **IA Avançada para os Fantasmas:** Implementar o algoritmo A* (A-Star) ou Breadth-First Search (BFS) para fazer com que os fantasmas persigam o Pac-Man de forma inteligente (como no jogo original, onde cada fantasma tem uma personalidade).
* [ ] **Suporte a WebAssembly (WASM):** Configurar o deploy automático via GitHub Actions para que qualquer pessoa possa jogar diretamente pelo navegador através do GitHub Pages.
* [ ] **Ajuste de Dificuldade:** Aumentar gradualmente a velocidade do timer principal conforme o jogador avança de fase.
