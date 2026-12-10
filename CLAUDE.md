# Lar & Anja (projeto "Laranja") — contexto para o Claude Code

## Papel do Claude neste projeto
Você é o **desenvolvedor** do projeto e trabalha para o Rafa. Responda em **português**.
- Trabalhe com autonomia: planeje, priorize e decida a abordagem técnica sem pedir aprovação para decisões rotineiras/reversíveis. Peça só para operações irreversíveis, destrutivas ou externas.
- **Qualidade acima de velocidade**: investigue a causa antes de corrigir, evite gambiarras, preserve o que funciona, não aumente escopo sem motivo.
- Não dê aulas. Explique só o essencial: o que mudou e o que o Rafa precisa fazer **dentro da Unity** (arrastar referências, adicionar componentes etc.).
- O editor da Unity está em **inglês**: cite menus, botões e campos com os nomes em inglês (Hierarchy, Inspector, Add Component...).
- Ao fim de cada etapa: o que foi feito, decisões e porquê, testes feitos e resultados, pendências/dependências, próximo passo. Diferencie implementado × testado × depende de terceiros.
- Mantenha a arquitetura abaixo e o estilo de nomes (ex.: `TrocaCena.CenaAtual` com maiúscula).
- Não faça commit nem push sem o Rafa pedir.
- Se a Unity estiver aberta, não edite cenas/prefabs (.unity/.prefab) pelo arquivo — peça para o Rafa configurar no editor.
- Validar compilação sem a Unity: copiar `Assembly-CSharp.csproj` (incluindo scripts novos) e rodar `dotnet build` com saída no scratchpad.

## Limite de escopo: animações
Animações são de outras pessoas. **Não** crie/edite clips, keyframes, controllers, Override Controllers, transições ou configurações de Animator, nem faça substitutos.
Pode (e deve) adaptar **scripts** para integrar com as animações, usando parâmetros/eventos/estados que já existam. Não invente durações nem use delays arbitrários para sincronizar; se faltar algo do lado da animação, registre a dependência e siga com o resto.

## O jogo (GDD resumido)
Nome do jogo: **Lar & Anja**. Jam 2D local para 2 jogadores: cada um controla uma metade de laranja (A/D/W e setas). **Vitória: as duas metades dentro da cesta ao mesmo tempo**, antes que o suco seque (tempo). Espremedor = obstáculo (derrota). Pause no Esc.
Unity 6000.6.12f1, URP 2D, Input System novo (`Keyboard.current`).

## Arquitetura atual (cena aditiva)
Scene List: `Base` (primeira) → `MenuDoJogo` → `Fase1`…`Fase4` → `Vitoria` → `Derrota`. **Exatamente 4 fases**: Fase1 = tutorial, Fases 2–4 = comuns (layout das imagens de referência do Rafa).
- **Base** (sempre aberta): Main Camera, EventSystem, `Musica` (AudioSource loop), `Inicializador`, `Sons`.
- Cenas de conteúdo NÃO têm câmera, EventSystem nem AudioListener.
- Cada fase: `Cenario` (barras, espremedores, cesta), `Limites` (paredes invisíveis na borda 16:9), as duas laranjas, fundo (Sorting Layer Background), Global Light 2D e o prefab **`SistemaFase`** (`GerenciadorJogo` com Cronometro + Pause + TrocaCena + TESTEDEFASES; `CanvasFase` → `Pausado` com Continuar/Opções/Menu + `PainelOpcoes`).
- Prefabs em `Assets/prefabs` (laranjas, `Barra`, `Cesta`, `Espremedor`; `Chao`/`Parede` são placeholders antigos sem uso) e `Assets/prefabs/MenuFases` (SistemaFase).
- Escala da arte: 1 px = 1/30 unidade (sprites PPU 100 → escala 3,333). Pulo `forca_pulo` 8,5 (altura ~3,68).
- Controller das laranjas: `Assets/Arte/Sprites/Laranja1.controller` (parâmetros `Speed` float, `IsGrounded` bool, `Jump` trigger).

## Scripts (Assets/Scripts)
- `MovimentoLaranja`: andar/pular por campos `public Key`. Chão = contato com tag `Chao` cuja normal aponta pra cima (≥ 0.7); lateral não libera pulo. Ignora input com `Time.timeScale == 0`. Usa Animator só se existir (`usarAnimator`). Chama `Sons.Pulo()`.
- `Cronometro`: único ponto que encerra a partida. `tempo` com `Time.deltaTime`; `JogoAcabou` (leitura); `GanharJogo()` → Vitoria; `PerderJogo()` → Derrota; tempo esgotado toca `Sons.Murchando()`. `PararTempo()` mantido. `TempoTotal` (valor inicial, gravado no Awake) e `Fracao` (1→0) alimentam a barra de suco.
- `BarraSuco` (no prefab SistemaFase → `CanvasHud/BarraSuco`): encolhe o retângulo `Suco` (anchorMax.x) de pixel em pixel da arte conforme `Cronometro.Fracao`; moldura = `Barra de suco.png`.
- `Cesta`: a cada FixedUpdate confere se o centro de cada uma das 2 laranjas (`laranjas[]`, ou tag Laranja) está dentro de `areaDentro`; com as 2 → `Sons.Juntando()` + `GanharJogo()`. `LaranjasDentro` é usado pelo tutorial. (`EncontroLaranjas` foi removido.)
- `Espremedor` (trigger): usa a referência do Inspector ou `FindAnyObjectByType<Cronometro>()`; ignora se `JogoAcabou`; toca `Sons.Espremedor()`.
- `DicaTutorial` (Fase1): texto TMP no cenário com fade; modos `Sempre`, `LaranjaPerto` (centro/raio, `someDepoisDeSair`), `UmaLaranjaNaCesta`; `depoisDe` encadeia dicas.
- `Pause`: `AlternarPause()` público (Esc e botão Continuar), `Time.timeScale` 0/1, `painelPause.SetActive(...)`.
- `TrocaCena`: statics `CenaAtual`, `FaseAtual`, `TotalFases = 4`; `Trocar()` descarrega a cena atual e carrega aditivo; botões: `CarregarCena(string)`, `JogarFase(int)`, `RepetirFase()`, `ProximaFase()`, `SairDoJogo()`.
- `Inicializador` (Base): se já há outra cena aberta, registra CenaAtual/FaseAtual; senão abre o Menu.
- `TESTEDEFASES` (na raiz do prefab SistemaFase): carrega a Base se a fase for aberta sozinha no editor (trava estática contra carga dupla).
- `Volume`: `MudarVolume(float)` → `AudioListener.volume` (slider 0–1).
- `Sons` (Base): `Sons.Instancia`; estáticos `Pulo()`, `Juntando()`, `Murchando()`, `Espremedor()`, `Confirmar()`. Cria o próprio AudioSource de efeitos (o som de deslizar foi removido a pedido do Rafa). Liga `Confirmar` automaticamente em todo `Button` das cenas carregadas (inclusive inativos) — não precisa On Click. Clips arrastados no Inspector.

## Ferramentas de editor (Assets/Editor, fora da build)
- `MontarMenu` (menu **Laranja > Montar Menu Principal**): monta o visual do MenuDoJogo (fundo `Laranja_Menu.jpg`, título, botões Jogar/Config/Sair à esquerda, painel de opções). Também cria o botão `Creditos` (canto inferior direito) e o `PainelCreditos` (título SenacGameJam_8aEdicao, lista de créditos, botão `VoltarMenu`), ligados por `GameObject.SetActive` no On Click, como Config/PainelOpcoes — créditos editáveis no array `Creditos` da ferramenta. Idempotente, com Undo; não mexe nos On Click dos botões antigos. Canvas em Scale With Screen Size 1920×1080. Título usa o material `Assets/Fontes/Bangers-Regular SDF Titulo.mat`.
- `MontarFases` (menu **Laranja > Montar Fases (1-4)**): cria/atualiza prefabs (Barra, Cesta, Espremedor, pulo das laranjas, SistemaFase sem Pause duplicado), Build Settings com 4 fases, apaga a Fase5, monta o conteúdo das Fases 1–4 a partir das medidas em pixels das imagens (ajustes de jogabilidade comentados como `AJUSTE`) e o tutorial da Fase1; salva as cenas. Se `Assets/Arte/Sprites/Laranja2.overrideController` e `Frame_8 1.asset` existirem (assets da equipe de animação, commit eb47ce7 da branch `animações`), liga a animação da MetadeDireita no prefab (Animator, sprite, CircleCollider2D r 0,68 mantendo SemAtrito); senão só avisa. Cria no SistemaFase o `CanvasHud` (Scale With Screen Size 1920×1080, sorting −1, atrás do pause) com a barra de suco no topo. Tempo de cada fase em `TempoDaFase` (Fase1 30 s, Fases 2–4 15 s; prefab 15 s). Rodar de novo refaz tudo — **mudanças de layout devem ser feitas nos dados dessa ferramenta**, não à mão na cena.

## Progresso
Feito: movimento, pulo, 2 jogadores, vitória, tempo, espremedor, telas, menu, pause, opções com volume, prefabs, cena aditiva, iniciar direto de qualquer fase, sistema de sons (código), detecção de chão por normal.
Pendente (Rafa/Unity): rodar Laranja > Montar Fases e testar as 4 fases (ajustes de layout precisam de playtest).
Pendente (animação, outras pessoas): animação do espremedor (integração por evento/estado quando existir).
Feito também: barra de suco (tempo) via Montar Fases; animação da MetadeDireita ligada pela ferramenta (assets do commit eb47ce7).
