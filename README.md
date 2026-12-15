<p align="center">
  <img src="docs/banner.png" width="620" alt="Lar & Anja">
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.6-f7931e?style=flat-square&labelColor=3b1c0d" alt="Unity 6000.6">
  <img src="https://img.shields.io/badge/C%23-scripts-f7931e?style=flat-square&labelColor=3b1c0d" alt="C#">
  <img src="https://img.shields.io/badge/2_jogadores-mesmo_teclado-f7931e?style=flat-square&labelColor=3b1c0d" alt="2 jogadores no mesmo teclado">
  <img src="https://img.shields.io/badge/Windows-build-f7931e?style=flat-square&labelColor=3b1c0d" alt="Windows">
</p>

<p align="center">
  <a href="https://rafagdlk.itch.io/lar-e-anja"><b>▶ Jogar no itch.io</b></a>
</p>

Lar e Anja nasceram juntas: uma laranja só, inteira e redondinha, tranquila na fruteira. Até que veio a faca.

Um corte seco, e cada metade foi parar de um lado da cozinha. Agora as duas rolam sozinhas, tentando se achar de novo antes que o suco seque.

Em **Lar & Anja**, dois jogadores dividem o mesmo teclado e controlam uma metade cada. A missão é reunir as duas na cesta, pulando o espremedor e sem deixar ninguém pra trás. Afinal, meia laranja não é laranja.

> 🥉 **3º lugar na Senac Game Jam – 8ª edição**, com o tema **"metadinha"**. Feito em **3 dias**.

<p align="center">
  <img src="docs/fase.jpg" width="49%" alt="Fase">
  <img src="docs/tutorial.jpg" width="49%" alt="Tutorial">
</p>

## Como jogar

**Objetivo:** levem as duas metades para a cesta antes que a barra de suco acabe. Cuidado com o espremedor: pulem por cima dele.

| | Andar | Pular |
|---|---|---|
| **Metade da esquerda** | `A` / `D` | `W` |
| **Metade da direita** | `←` / `→` | `↑` |
| **Pausa** | `Esc` | |

Jogo local para 2 pessoas no mesmo teclado. Windows.

<p align="center">
  <img src="docs/vitoria.jpg" width="49%" alt="Tela de vitória">
  <img src="docs/derrota.jpg" width="49%" alt="Tela de derrota">
</p>

## Equipe CaraConcha

| Quem | O quê |
|---|---|
| [Fred](https://frayf.itch.io) | músicas, efeitos sonoros e level design |
| Luan | telas e background |
| [Rafael](https://rafagdlk.itch.io) ([@RafaelGDLK](https://github.com/RafaelGDLK)) | programação |
| [Samuel](https://alexsullivinho.itch.io) ([@AlexSullivinho](https://github.com/AlexSullivinho)) | level design, pixel art e tech art |

## A programação

Fui o programador do Lar & Anja, e ele foi meu primeiro projeto na Unity. Durante a maior parte da jam, escrevi sozinho o movimento e o pulo das metades, o cronômetro, o espremedor, a pausa, a troca de cenas, o controle de volume e a interface responsiva dos menus.

Nas últimas horas, já na madrugada da entrega, o prazo apertou e **comecei a usar IA (Claude Code)**. Com ela saíram a cesta e a condição de vitória, as dicas do tutorial, o sistema de sons, a barra de suco e os scripts de editor que montam as fases e o menu. O arquivo `CLAUDE.md` deste repositório é dessa etapa. No fechamento, o Samuel finalizou a parte de tech art e ajustou alguns scripts em pontos que eu ainda não sabia resolver.

Foi uma boa primeira introdução à Unity. Usei a IA por causa do prazo da jam. Agora que não tem mais prazo, o plano é entender primeiro as estruturas e o funcionamento da engine, programando por conta própria, antes de voltar a usar IA.

| Script | O que faz | Quem fez |
|---|---|---|
| `MovimentoLaranja` | andar e pular de cada metade | eu, antes da IA · ajustado com IA e pelo Samuel |
| `Cronometro` | tempo da fase, vitória e derrota | eu, antes da IA · ajustado com IA |
| `Espremedor` | obstáculo que causa a derrota | eu, antes da IA · ajustado com IA e pelo Samuel |
| `TrocaCena` | carregamento das fases e dos menus | eu, antes da IA · ajustado com IA e pelo Samuel |
| `Pause` | pausa no `Esc` | eu |
| `Volume` | controle de volume | eu |
| `Inicializador` | prepara o jogo ao abrir | eu |
| `Cesta` | confere se as duas metades estão dentro ao mesmo tempo | com IA |
| `DicaTutorial` | dicas da fase 1 | com IA |
| `Sons` | efeitos sonoros | com IA |
| `BarraSuco` | a barra de suco que esvazia | com IA |
| `Editor/MontarFases`, `Editor/MontarMenu` | scripts de editor que montam as fases e o menu | com IA |

O jogo usa **cenas aditivas**: a cena `Base` fica sempre aberta (câmera, música, sons) e as outras entram e saem por cima dela.

```
Base → MenuDoJogo → Fase1 (tutorial) → Fase2 → Fase3 → Fase4 → Vitoria / Derrota
```

### Abrir o projeto
1. Unity **6000.6.12f1** (Unity Hub).
2. *Add project from disk* e escolher esta pasta.
3. Abrir a cena `Assets/Scenes/Base` e dar Play.

## Créditos de terceiros

Fonte [Bangers](https://fonts.google.com/specimen/Bangers), de The Bangers Project Authors, sob SIL Open Font License 1.1.

Feito com Unity.
