# System reboot - AI Agent Context & Guidelines (Antigravity)

Este documento fornece as diretrizes, a arquitetura e o estado atual do projeto **System reboot** para o agente **Antigravity** e demais assistentes de IA que cooperam no desenvolvimento do jogo.

---

## 1. Visão Geral do Jogo
* **Gênero**: Roguelite Survivor / Brotato-like top-down 2D.
* **Motor**: Unity 6.
* **Mecânica Principal**: Jogadores controlam mechas de combate que devem sobreviver a ondas de inimigos. Armas orbitam ao redor do jogador e atacam de forma autônoma ou direcionada.
* **Suporte Cooperativo**: O jogo possui suporte para Co-op local de 2 jogadores. O Player 1 utiliza Teclado e Mouse; o Player 2 utiliza Controle (Gamepad). Eles dividem a mesma tela com foco dinâmico da câmera (Cinemachine Target Group), compartilham o XP (pegando Gemas, ambos aumentam a mesma barra de nível), e os upgrades de Level Up são sequenciais (primeiro Player 1, depois Player 2).

---

## 2. Arquitetura Técnica e Fluxos de Controle

O projeto adota uma arquitetura modular com separação de responsabilidades claras:

```
[Input System] ---> [PlayerInputHandler] ---> [PlayerMovement / PlayerController]
                                                      |
                                             (Registra presença)
                                                      v
[CameraTargetManager] <--- [Player] ---------------> [GameManager]
       (Câmera)                                          ^
                                                 (Alvo de Perseguição)
                                                         |
                                                    [EnemyBase] <--- [EnemySpawner]
```

### A) Jogador (Player)
* **[PlayerController.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Player/PlayerController.cs)**: Controlador principal do GameObject do jogador. Injeta dependências entre os componentes no `Awake` e se registra no [GameManager.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Game/GameManager.cs) e no [CameraTargetManager.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Camera/CameraTargetManager.cs). Suporta a variável `playerIndex` (0 para P1, 1 para P2) e carrega dinamicamente a sprite `robo_principal_P2.png` para o Player 2.
* **[PlayerMovement.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Player/PlayerMovement.cs)**: Gerencia o movimento baseado em física em `FixedUpdate`. Usa a propriedade moderna `Rigidbody2D.linearVelocity` da Unity 6. Implementa uma corrotina para execução de esquiva (Dash).
* **[PlayerHealth.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Player/PlayerHealth.cs)**: Monitora a integridade de vida e o estado de invencibilidade temporário (IFrames) piscando o sprite em vermelho. Ao morrer, desativa o objeto (em vez de destruí-lo) para viabilizar mecânicas de reanimação em Co-op.
* **[PlayerInputHandler.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Player/PlayerInputHandler.cs)**: Conecta o novo Input System. Possui `InitializeInput(InputDevice)` e `InitializeInputForKeyboardAndMouse()` para associar dispositivos específicos para cada jogador.
 
### B) Sistema de Armas (Weapons)
* **[WeaponBase.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/weapons/WeaponBase.cs)**: Classe abstrata que serve de base para todo o arsenal. Ela duplica os dados estáticos do `WeaponData` para variáveis de memória local na inicialização para evitar a mutação/corrupção dos ScriptableObjects originais no disco.
* **[WeaponManager.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/weapons/WeaponManager.cs)**: Gerencia e instancia as armas equipadas na órbita circular de cada jogador. As referências globais `Instance` foram removidas para viabilizar instâncias independentes por mecha.
  * **Sniper (Balanceamento)**: `cooldown` configurado para **2.2s** (de 1.5s) e `pierceCount` reduzido para **1** (alvo único) para não obliterar hordas no início do jogo.ara não obliterar hordas no início do jogo.
* **[BulletProjectile.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/weapons/BulletProjectile.cs)** & **[SlashHitbox.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/weapons/SlashHitbox.cs)**: Lógica física de projéteis e hitboxes físicas. Usam listas negras de colisão (`alreadyHitEnemies`) para evitar múltiplos hits no mesmo frame.

### C) Sistema de Inimigos (Enemies)
* **[EnemyBase.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Enemy/EnemyBase.cs)**: Controla a perseguição inteligente ao jogador mais próximo registrado no `GameManager`. Implementa separação de boids com círculo de colisão local para evitar o acúmulo infinito de oponentes no mesmo pixel. Implementa a corrotina de piscar em vermelho (`Flash`) e instancia números flutuantes de dano ao ser atingido.
* **[EnemySpawner.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Enemy/EnemySpawner.cs)**: Spawna inimigos fora da visão da câmera virtuais baseado em ondas (`WaveConfig`). Utiliza a biblioteca oficial de **Object Pooling** (`UnityEngine.Pool.ObjectPool`) para otimizar alocação de memória.
  * **Configuração de Ondas (45s de duração cada)**:
    * **Onda 1 (0s)**: spawnInterval = 1.5s, apenas Burro. (Início dinâmico e balanceado).
    * **Onda 2 (45s)**: spawnInterval = 1.2s, apenas Burro.
    * **Onda 3 (90s)**: spawnInterval = 1.0s, Burro e Preditivo.
    * **Onda 4 (135s)**: spawnInterval = 0.8s, Burro e Preditivo.
    * **Onda 5 (180s+)**: spawnInterval = 0.5s, Burro e Preditivo.
  * **Escalonamento por Tempo**:
    * `statIncreasePerMinute = 0.3f` (vida/dano aumentam 30% a cada minuto).
    * `spawnRateIncreasePerMinute = 0.15f` (ritmo de spawn acelera 15% a cada minuto).
* **[PredictiveEnemy.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Enemy/PredictiveEnemy.cs)**: IA avançada que calcula o vetor de velocidade atual do jogador e corre para interceptar seu caminho futuro.
* **[KamikazeEnemy.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Enemy/KamikazeEnemy.cs)**: Explode ao aproximar-se do jogador, gerando uma explosão circular que causa dano a jogadores e inimigos próximos.

### D) Progressão e Upgrades
* **[ExperienceManager.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Game/ExperienceManager.cs)**: Mantém o controle de nível de experiência. Aumenta a meta necessária de XP a cada subida de nível e dispara a geração de ofertas no [UpgradeManager.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/upgrades/UpgradeManager.cs).
* **[XPGem.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Game/XPGem.cs)**: Representa gemas de XP dropadas. Contém lógica de magnetismo com aceleração dinâmica em direção ao jogador mais próximo. Também abriga as classes `DamageNumber` e `DamageNumberSpawner` para exibição e animação programática de dano TextMeshPro em World Space.
* **[UpgradeManager.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/upgrades/UpgradeManager.cs)**: Gerencia o sorteio de cartas de upgrades baseado em regras de elegibilidade (máximo de 3 armas equipadas e apenas upgrades para armas que o jogador já possui). Pausa o fluxo de tempo (`Time.timeScale = 0`) durante a escolha.
* **[UpgradeCard.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/upgrades/UpgradeCard.cs)**: Gera as melhorias de status dependendo da raridade sorteada:
  * **Lendário**: 3 buffs (Multiplicador 3.0x).
  * **Épico**: 2 buffs (Multiplicador 1.0x).
  * **Raro**: 1 buff (Multiplicador 1.5x).
  * **Comum**: 1 buff (Multiplicador 1.0x).
* **[UpgradeCartaUI.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/upgrades/UpgradeCartaUI.cs)**: Controla a exibição visual de cada opção de upgrade. Gerencia o 9-slicing do background (`Type.Sliced`), o alinhamento dinâmico dos componentes via código (para evitar sobreposição de textos) e a preservação de aspecto dos ícones (para evitar imagens esticadas), além de aplicar cores legíveis por raridade.

### E) Interface de HUD (UI)
* **[HUDManager.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Game/HUDManager.cs)**: Singleton gerenciador da interface visual do jogo. Atualiza o timer (MM:SS) e a contagem de baixas (Kills) do jogador em tempo real. Cria e gerencia a tela de Game Over ao registrar a morte do Mecha e salva o score do jogador ativo.
* **[MainMenuController.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Game/MainMenuController.cs)**: Gerencia a navegação das telas do Menu Inicial (Menu Principal, Configuração de Nome/Modo e Tabela de Scores) e carrega a cena de jogo.
* **[ScoreManager.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Game/ScoreManager.cs)**: Controla a persistência das pontuações dos pilotos locais utilizando PlayerPrefs serializado em JSON.
* **[PlayerHealthBar.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Player/PlayerHealthBar.cs)**: Gera dinamicamente um Canvas World Space acoplado abaixo do Mecha. Renderiza a moldura de vida e o preenchimento verde baseado na porcentagem de vida do jogador.

### F) Geração Procedural e Cenário (Environment)
* **[InfiniteMapManager.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Game/InfiniteMapManager.cs)**: Orquestrador da geração infinita. Identifica o centro dinâmico do Co-op, posiciona e ativa os blocos de mapa próximos e gerencia a reciclagem via Object Pooling.
* **[MapChunk.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Game/MapChunk.cs)**: Representa uma célula de piso 20x20. Ladrilha o sprite do chão e espalha obstáculos/decorações aleatórios respeitando a distância mínima de segurança.
* **[ItemObstacle.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Game/ItemObstacle.cs)**: Elemento individual gerado no mapa. Fatia dinamicamente o sprite sheet original em tempo de execução e gerencia sua colisão física/estética.
* **[SetupProceduralMap.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Editor/SetupProceduralMap.cs)**: Utilitário do Unity Editor para automação completa do cenário e criação dos prefabs.

---

## 3. Diretrizes de Desenvolvimento (Lints & Boas Práticas)

Qualquer agente de IA modificando este repositório deve seguir as regras abaixo:

1. **Mutabilidade de ScriptableObjects**: **NUNCA** grave alterações dinâmicas de jogo nos arquivos de `ScriptableObject` (como [PlayerData.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Player/PlayerData.cs), [EnemyData.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/Enemy/EnemyData.cs) ou [WeaponData.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts/weapons/WeaponData.cs)). Mantenha as modificações restritas à memória local das instâncias (ex: `currentDamage`, `currentCooldown`).
2. **Uso de Física**: Toda movimentação e manipulação de colisores e velocidades físicas deve ser feita em `FixedUpdate`. Sempre utilize `linearVelocity` para Rigidbody2D (padrão Unity 6).
3. **Gerenciamento de Instâncias**: Prefira injeção de dependências e registro em listas de gerenciadores via Eventos ou Métodos dedicados (como `RegisterPlayer` e `UnregisterPlayer` no `GameManager`) ao invés de buscar referências em loop na Unity usando `FindObjectOfType` de forma abusiva.
4. **Pausa de Jogo**: Sempre respeite o estado `Time.timeScale` ao implementar novas ações ou corrotinas. Se o jogo estiver pausado, corrotinas de combate e timers locais de armas devem congelar de acordo.
5. **Controle Co-op**: Ao criar lógicas que envolvem posições de jogadores, não assuma que existe apenas um Player no mapa. Sempre consulte a lista `GameManager.Instance.activePlayers` e selecione o player ideal usando loops ou filtragem de distância.

---

## 4. Invariantes do Sistema

Para garantir que o código funcione sem erros de lógica ou congelamento de execução, as seguintes invariantes devem ser sempre mantidas:

| Componente | Invariante | Razão |
|---|---|---|
| **Armas** | `currentCooldown >= 0.1f` | Evitar loops infinitos de disparos e estouro de memória no mesmo frame. |
| **Jogadores** | `GameManager.Instance.activePlayers` sincronizado com ciclo de vida. | Evita referências nulas (NullReferenceException) quando inimigos tentam caçar um player morto. |
| **Upgrades** | local weapons count `<= maxWeapons (3)` per player | Garante que nenhum jogador ultrapasse o limite de armas físicas orbitando. |
| **Colisões** | `alreadyHitEnemies` limpo a cada nova instância de ataque. | Garante que o mesmo golpe ou projétil não cause dano contínuo infinito no mesmo frame. |
| **Interface** | `Time.timeScale == 1f` após escolher a carta. | Previne que o jogo continue eternamente congelado após o término da escolha de upgrades. |
| **HUD** | `Time.timeScale == 0f` em Game Over. | Previne que o tempo passe ou inimigos continuem agindo após a destruição do jogador. |
| **Geração de Mapa** | Limpeza e reciclagem completa de Chunks e Itens. | Evita vazamento de memória e acúmulo excessivo de GameObjects inativos na hierarquia da cena. |
| **Feedbacks** | Redefinição de cor dos inimigos no `Initialize()` e destruição de `DamageNumber` após `0.8s`. | Garante que inimigos vindos da piscina de pooling não surjam vermelhos, e previne vazamento de memória com TextMeshPro. |
| **Magnetismo** | Gemas procuram apenas jogadores ativos e ativos na hierarquia. | Evita referências nulas ou comportamento de atração em mechas já destruídos ou desativados. |
| **Navegação** | `MenuNavigation.CameFromMainMenu` indica a origem da partida. | Permite pular o menu de debug e iniciar diretamente o gameplay no modo correto. |
| **Recordes** | Limitação de 10 entradas ordenadas na tabela de High Scores. | Evita estouro de string de dados e consumo excessivo de memória no PlayerPrefs. |


---

## 5. Mapeamento de Caminhos Importantes

* **Diretório de Scripts**: [Assets/Scripts](file:///c:/Users/Gabriel/System%20reboot/Assets/Scripts)
* **Diretório de Prefabs**: [Assets/Prefabs](file:///c:/Users/Gabriel/System%20reboot/Assets/Prefabs)
* **Prefab do Player**: [Assets/Prefabs/Game/Player.prefab](file:///c:/Users/Gabriel/System%20reboot/Assets/Prefabs/Game/Player.prefab)
* **Sprite do Player 2**: [Assets/Sprites/Principal/robo_principal_P2.png](file:///c:/Users/Gabriel/System%20reboot/Assets/Sprites/Principal/robo_principal_P2.png)
* **Diretório de Configurações de Upgrades**: [Assets/Data/upgrades](file:///c:/Users/Gabriel/System%20reboot/Assets/Data/upgrades)
* **Cena Principal**: [Assets/Scenes/SampleScene.unity](file:///c:/Users/Gabriel/System%20reboot/Assets/Scenes/SampleScene.unity)
* **Cena do Menu Inicial**: [Assets/Scenes/MainMenu.unity](file:///c:/Users/Gabriel/System%20reboot/Assets/Scenes/MainMenu.unity)
* **Assets de Interface do Menu**: [Assets/Sprites/UI/](file:///c:/Users/Gabriel/System%20reboot/Assets/Sprites/UI/) (`menu_background.png`, `menu_button_frame.png`, `menu_panel_frame.png`)
* **Gerador do Menu (Editor)**: [Assets/Editor/SetupMainMenu.cs](file:///c:/Users/Gabriel/System%20reboot/Assets/Editor/SetupMainMenu.cs)
* **Sprites de Cartas (UI)**: [Assets/Sprites/UI/](file:///c:/Users/Gabriel/System%20reboot/Assets/Sprites/UI/) (`card_common.png`, `card_rare.png`, `card_epic.png`, `card_legendary.png`, `card_unlock.png`)
* **Prefabs de Cenário**: [Assets/Prefabs/Game/MapChunk.prefab](file:///c:/Users/Gabriel/System%20reboot/Assets/Prefabs/Game/MapChunk.prefab), [Assets/Prefabs/Game/ItemObstacle.prefab](file:///c:/Users/Gabriel/System%20reboot/Assets/Prefabs/Game/ItemObstacle.prefab)
* **Diretório do Cenário**: [Assets/Sprites/Cenario/](file:///c:/Users/Gabriel/System%20reboot/Assets/Sprites/Cenario/) (`piso.jpeg`, `lixo sem fundo.png`)
