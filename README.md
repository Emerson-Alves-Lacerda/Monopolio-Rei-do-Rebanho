# Monopólio: Rei do Rebanho 🐄

Jogo digital de tabuleiro com temática de pecuária, desenvolvido em **Unity 2019.4** e **C#**. Os jogadores administram uma fazenda, adquirem animais e propriedades, negociam insumos e enfrentam acontecimentos que alteram o rumo da partida.

> **Estado:** projeto jogável, com ajustes finais de interface e compatibilidade do dado 3D no executável.

## Sobre o jogo

A proposta combina estratégia, gestão de recursos e eventos aleatórios em um tabuleiro de **40 casas**. Cada participante precisa equilibrar dinheiro, propriedades, rebanho e produção para cumprir as metas selecionadas antes da partida.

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

Os arquivos `.meta` pertencentes aos recursos do Unity **devem ser mantidos** no repositório.

## Capturas de tela

Adicione aqui, quando disponíveis, capturas do **menu principal**, do **tabuleiro em partida**, do **mercado** e das **cartas**. Uma boa opção é criar `docs/imagens/` e inserir os links das imagens nesta seção.

## Estado atual e limitações

- Modo contra CPU: **não implementado**; o modo disponível é multiplayer local.
- Dado 3D: em validação no executável Windows; o projeto pode usar uma representação 2D como alternativa.
- O conteúdo e o funcionamento podem receber ajustes após os testes finais.

## Créditos e direitos de uso

Projeto desenvolvido em equipe. Inclua aqui os nomes dos integrantes e a atribuição das artes, das cartas e de eventuais recursos externos utilizados.

**Importante:** o código-fonte e os recursos gráficos podem ter autorias e permissões diferentes. A publicação deste repositório não significa, por si só, que terceiros estejam autorizados a reutilizar todos os arquivos. Uma licença deve ser escolhida com a concordância dos autores e de acordo com as licenças dos recursos de terceiros.
