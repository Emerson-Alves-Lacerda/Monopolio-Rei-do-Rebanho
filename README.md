# Moonopólio: Rei do Rebanho 🐄

Jogo digital de tabuleiro com temática de pecuária, desenvolvido em **Unity 2019.4** e **C#**. Os jogadores administram uma fazenda, adquirem animais e propriedades, negociam insumos e enfrentam acontecimentos que alteram o rumo da partida.

## Documentos

**Apresentação do trabalho:**
[Moonopólio Rei do Rebanho.pptx](https://github.com/user-attachments/files/35838275/Moonopolio.Rei.do.Rebanho.V19H38.pptx)

**HDC:**
[HCD_template.docx](https://github.com/user-attachments/files/35838616/HCD_template.1.docx)

## Sobre o jogo

A proposta combina estratégia, gestão de recursos e eventos aleatórios em um tabuleiro de **40 casas**. Cada participante precisa equilibrar dinheiro, propriedades, rebanho e produção para cumprir as metas selecionadas antes da partida.

## Manual

<img width="1366" height="768" alt="Captura de Tela (538)" src="https://github.com/user-attachments/assets/801d6c9f-7699-4a53-8407-efa3e0e8b3a5" />
<img width="1366" height="768" alt="Captura de Tela (539)" src="https://github.com/user-attachments/assets/a4f64fb0-1de6-47e5-992d-0542aaabee03" />
<img width="1366" height="768" alt="Captura de Tela (540)" src="https://github.com/user-attachments/assets/dd80e68d-9e8e-4655-9e18-51032409182c" />
<img width="1366" height="768" alt="Captura de Tela (541)" src="https://github.com/user-attachments/assets/96db9526-f14a-4e67-80b3-eb7e650665e5" />

## Funcionalidades

- Partidas locais de **2 a 4 jogadores humanos**.
- Rebanho com **8 tipos de animais**, incluindo versões comuns e de linhagem pura.
- Produção e comercialização de **leite e carne**, incluindo produtos premium.
- Compra de propriedades, cobrança de arrendamento e negociação no Mercado Central.
- **22 cartas oficiais**: 15 de Efeito e 7 de Ação.
- **7 condições de vitória configuráveis**, incluindo uma modalidade com limite de 15 ciclos.
- Interface com zoom em cartas e tabuleiro, transições entre cenas e animação do dado.

## Tecnologias

- Unity 2019.4
- C#
- Interface: Unity UI (uGUI)
- Plataforma principal: Windows (desktop)

## Como abrir o projeto

1. Instale o **Unity Hub** e uma versão compatível do **Unity 2019.4** (consulte `ProjectSettings/ProjectVersion.txt` para a versão exata).
2. Clone ou baixe este repositório.
3. No Unity Hub, use **Add** e selecione a pasta raiz do projeto, que contém `Assets`, `Packages` e `ProjectSettings`.
4. Aguarde a importação dos recursos.
5. Abra a cena `MenuPrincipal` e execute com **Play**. Confira a ordem das cenas em **File > Build Settings**.

## Condições de vitória

O jogo permite selecionar uma ou mais metas antes de iniciar a partida:

1. **Monopólio Financeiro** — atingir $5.000 em dinheiro.
2. **Rei do Rebanho** — possuir 10 animais ativos.
3. **Rei da Genética** — possuir 4 animais de linhagem pura.
4. **Monopólio Estrutural** — possuir 7 propriedades.
5. **Velocista** — completar 10 voltas.
6. **Colecionador** — possuir 4 animais da mesma espécie.
7. **Corrida contra o Tempo** — comparar a pontuação ao final de 15 ciclos.

Quando várias condições tradicionais são selecionadas, elas devem ser cumpridas em conjunto. A combinação de Velocista com Corrida contra o Tempo não é permitida.

## Estrutura do repositório

```text
Assets/            # Cenas, scripts, sprites, materiais e demais recursos
Packages/          # Dependências do Unity
ProjectSettings/   # Configurações e versão do projeto
README.md          # Documentação do jogo
.gitignore         # Arquivos gerados que não entram no Git
```

## Capturas de tela

<img width="1366" height="768" alt="Captura de Tela (532)" src="https://github.com/user-attachments/assets/429d1c71-1418-4365-b3a5-95c49d89fc85" />
<img width="1366" height="768" alt="Captura de Tela (533)" src="https://github.com/user-attachments/assets/25a95533-4f61-4d59-a1fe-740618cd4021" />
<img width="1366" height="768" alt="Captura de Tela (534)" src="https://github.com/user-attachments/assets/4d390889-dbb1-4476-8541-2835a0c88b0d" />
<img width="1366" height="768" alt="Captura de Tela (535)" src="https://github.com/user-attachments/assets/b99cd2fe-dc0e-4d43-9e92-c76cc6145053" />
<img width="1366" height="768" alt="Captura de Tela (536)" src="https://github.com/user-attachments/assets/50e1af9f-a3ac-4ad5-b767-4af35c732507" />
<img width="1366" height="768" alt="Captura de Tela (537)" src="https://github.com/user-attachments/assets/20be6b9f-697c-4ac7-9ced-e3d358bf9a26" />


## Créditos e direitos de uso

Projeto desenvolvido em equipe. Emerson Emanoel Alves Lacerda (Programador), Jauann Dremelly Souza (Design) e Wylliam Marinho Rufino (Idealizador).
