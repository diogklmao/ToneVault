# Revisão da interface do ToneVault

## Ponto de partida

O projeto já tinha um dashboard com capas de álbum, dez tons de catálogo, uma ficha partilhada, um editor de efeitos e um mapa de presets. Biblioteca e favoritos estavam vazios na base fornecida. A revisão começou com a aplicação em execução. Foram comparados o enquadramento das capas, a hierarquia dos controlos, os estados vazios, a leitura em ecrãs estreitos e a resposta às interações.

O Git estava inicializado sem commits, com os ficheiros do projeto por registar. O inventário abaixo identifica as intervenções desta revisão. As verificações de escrita usaram cópias temporárias da base SQLite.

## Problemas encontrados e correções

| Área | Observação inicial | Alteração |
|---|---|---|
| Editor | Os modelos HTML de efeitos e parâmetros novos conservavam os marcadores de índice. O MVC podia ignorar os campos submetidos. | Os nomes são atualizados após adicionar, remover ou reordenar. O teste gravou um pedal novo com o parâmetro «Tempo» a «375 ms», reabriu-o e confirmou o valor. |
| Validação e saída | Os dois scripts de validação falhavam ao abrir o editor. Sair do formulário podia perder trabalho. | O jQuery já distribuído com o projeto carrega antes dos validadores. Os campos inválidos têm indicação visual. O browser pede confirmação ao sair com alterações. Guardar continua a usar POST e a confirmação do servidor. |
| Catálogo e coleções | As capas eram recortadas num formato largo. No telemóvel, filtros e ordenação ocupavam grande parte do primeiro ecrã. | Capas quadradas e cartões em linha nos telemóveis estreitos. Os filtros secundários podem recolher e os filtros ativos ficam acessíveis. Pesquisa, ordenação e favoritos mantêm os formulários MVC. |
| Dashboard | Faltava regressar aos presets consultados. A fotografia competia com a descrição no telemóvel. | O histórico apresenta até quatro fichas visitadas, com capa e artista. Um cookie local, limitado a quatro identificadores e 30 dias, permite apresentar dados atuais e omitir presets eliminados. A zona de leitura do destaque ganhou contraste. |
| Biblioteca | A cópia de um tom de álbum já existia. Criar uma variante de um preset pessoal exigia introduzir os dados outra vez. | «Duplicar preset» abre o editor preenchido. A nova cópia só é criada quando é guardada. |
| Ficha e cadeia de sinal | A explicação e os parâmetros competiam pela atenção, e fechar o leitor nem sempre devolvia o foco à etapa escolhida. | O modo Principiante apresenta a função da etapa. Avançado acrescenta os parâmetros reais. O foco acompanha a abertura e regressa ao controlo de origem ao fechar. A solução aplica-se à ficha partilhada pelos dois tipos de preset. |
| Tone Universe | A deslocação do mapa dependia do ponteiro. Os filtros e os controlos de zoom ficavam apertados no telemóvel. | O mapa aceita as teclas de seta. Os filtros reorganizam-se em duas colunas com pesquisa a toda a largura. A seleção, as posições por ID, as ligações e a vista em lista conservam os dados existentes. |
| Navegação e dispositivos | O menu móvel precisava de manter o ciclo de foco. O estado do DNAfx GiT tinha pouco contexto. | O menu responde a Tab, Shift+Tab e Escape. O painel do dispositivo explica a situação do USB e a aplicação manual dos parâmetros. As definições de apresentação continuam disponíveis no cabeçalho. |
| Movimento | Havia durações dispersas e movimento de capa também em contextos de toque. | A navegação usa transições entre documentos quando suportadas. Os painéis e notificações usam entradas curtas. O efeito de elevação da capa depende de um ponteiro com hover. O modo de movimento reduzido mantém a interação imediata. |

## Sistema visual e acessibilidade

O cobre da navegação e das ações principais passou para o ficheiro de tokens partilhado. Painéis do editor e do universo usam a mesma elevação. As superfícies sobrepostas têm uma sombra mais profunda. A página inicial mantém o enquadramento editorial e o catálogo privilegia capas reconhecíveis. As regras de utilização estão em [DESIGN.md](DESIGN.md).

Os campos de efeitos têm etiquetas associadas, os modos de leitura usam um grupo de opções nativo e o foco continua visível nos controlos do mapa. A remoção ou deslocação de um efeito devolve o foco a uma ação disponível. Os formulários indicam um envio em curso e bloqueiam uma segunda submissão do mesmo formulário. O servidor continua a decidir o resultado da operação.

## Skills instaladas e utilizadas

O diretório local `.agents/skills/` contém as dez skills pedidas e a dependência Impeccable. Dez já estavam presentes. A instalação nova foi **adapt 2.1.1**. O projeto Impeccable integrou posteriormente esta funcionalidade na skill principal. Para disponibilizar também o nome autónomo pedido, foi usada a versão oficial do commit `7670d1325ac731d6aa0190b003c1b8482dd0f619`. A CLI oficial instalou a cópia obtida desse commit e o identificador Git do ficheiro instalado foi confirmado com o original. A origem está registada em `skills-lock.json`. A nova skill fica disponível para invocação no turno seguinte.

| Skill | Utilização nesta revisão |
|---|---|
| adapt | Reorganização dos cartões e filtros, alvos táteis e verificação em várias larguras. |
| impeccable | Contexto de utilização por guitarristas, continuidade da identidade visual e hierarquia entre descoberta e edição. |
| improve-animations | Auditoria de duração, movimento em cadeia, hover em toque e respeito por movimento reduzido. |
| apple-design | Resposta direta ao gesto no mapa e nos faders e transições breves dos painéis. |
| emil-design-eng | Feedback de pressão e de envio, abertura e fecho e recuperação de foco. |
| better-ui | Enquadramento das capas, alinhamento dos metadados, contraste e estados dos controlos. |
| beautiful-shadows | Elevação neutra e diferenciada para painéis e elementos sobrepostos, traduzida para CSS. |
| frontend-design | Continuidade entre a fotografia de palco, a coleção de capas e as superfícies de equipamento. |
| design-review | Crítica das capturas iniciais e finais, com verificação de hierarquia, consistência e adaptação ao ecrã. |
| libraries-dev | Avaliação dos efeitos de imagem disponíveis. Para as capas locais, o efeito adequado foi uma transformação CSS breve, sem pacote de renderização. |
| shadcn | Organização de campos, validação, estados dos botões e seleção exclusiva, aplicada com HTML e Razor. |

A instalação e a leitura local dispensaram alterações de confiança ou hooks. A telemetria da CLI foi desativada e o pedido de métricas da skill de revisão foi omitido. Todas as skills pedidas estão presentes. A aplicação usa os pacotes frontend que já distribuía. Playwright Core e Sharp foram usados numa pasta temporária para automatizar os browsers e montar as folhas de capturas.

## Verificação

- **Build** — SDK local .NET 11.0.100, projeto `net11.0`, compilação com zero erros e zero avisos. A solução não contém um projeto de testes .NET. Os testes funcionais abaixo correram contra o servidor MVC e SQLite.
- **Chrome** — dashboard, destaques, definições, dispositivo, pesquisa, ordenação, favorito, cópia do catálogo, histórico recente, duplicação pessoal, criação de raiz, edição, eliminação, validação de campos e aviso de saída. Foi verificado o retorno de foco do menu e do explorador. A passagem funcional final terminou sem erros na consola.
- **Edge** — abertura das dez fichas de álbum e da última etapa de cada cadeia, navegação anterior e seguinte, resposta 404, catálogo e alternativa do universo com JavaScript desativado. Verificada a preferência de movimento reduzido.
- **Interação tátil** — gestos sintetizados no Edge móvel deslocaram a câmara do mapa e alteraram o valor de um fader. Foram também testados o zoom, a pesquisa sem resultados, a reposição dos filtros, a mudança para lista e a conservação das coordenadas dos nós.
- **Dimensões** — Chrome a 320 × 640, 390 × 844, 768 × 1024, 1024 × 768 e 1440 × 900. O ensaio de fichas no Edge usou 1920 × 1080. A inspeção mediu a largura do documento, a posição dos controlos principais e o carregamento das imagens.
- **Dados** — CRUD, favoritos e duplicação foram exercitados em bases temporárias. O esquema, as migrações e as relações existentes foram preservados.

## Capturas

A pasta [verificacao-visual](verificacao-visual/) inclui o dashboard, catálogo, ficha, biblioteca, favoritos, editor, universo, explorador, definições e pesquisa sem resultados, nas versões desktop e telemóvel. Inclui ainda o formulário de edição, a confirmação de eliminação, coleções preenchidas, o histórico recente, o modo avançado, a navegação móvel e o painel do dispositivo.

[Visão geral em desktop](verificacao-visual/resumo-desktop.png) · [Visão geral em telemóvel](verificacao-visual/resumo-mobile.png) · [Explorador avançado](verificacao-visual/cadeia-avancado-desktop.png) · [Histórico recente](verificacao-visual/recentes-desktop.png)

## Ficheiros intervencionados

| Localização | Ficheiros |
|---|---|
| Skills | `.agents/skills/adapt/SKILL.md`, `skills-lock.json` |
| Controllers | `HomeController.cs`, `AlbumTonesController.cs`, `LibraryController.cs` |
| Histórico | `Extensions/RecentPresets.cs`, `ViewModels/DashboardViewModel.cs` |
| Views | `Home/Index.cshtml`, `Library/Editor.cshtml`, `Universe/Index.cshtml` |
| Views partilhadas | `_Layout.cshtml`, `_PresetDetails.cshtml`, `_CatalogueFilters.cshtml`, `_ValidationScriptsPartial.cshtml` |
| CSS | `site.css`, `phase2.css`, `dashboard.css`, `preset-details.css`, `universe.css` |
| JavaScript | `site.js`, `signal-explorer.js`, `universe.js` |
| Documentação e imagens | `DESIGN.md`, `REVISAO-UI.md`, `verificacao-visual/*.png` |

## Limites da verificação

O teste de acessibilidade cobriu teclado, foco, semântica, dimensões e movimento reduzido. A experiência com leitor de ecrã, Safari, Firefox e aparelhos físicos continua por verificar. Chrome e Edge partilham o motor Chromium. A comparação de presets não existia nesta versão. O estado USB continua indicado como indisponível.
