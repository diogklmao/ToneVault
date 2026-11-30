# ToneVault

ToneVault é um catálogo de tons de guitarra inspirados em álbuns e um estúdio de presets.
O projeto foi pensado para o fluxo de trabalho com a Harley Benton DNAfx GiT, mas não processa
áudio: quem toca é o processador multi-efeitos. A aplicação serve para descobrir, compreender
e gerir tons.

**[Descarregar o ToneVault para Windows x64](https://github.com/diogklmao/ToneVault/releases/latest/download/ToneVault.exe)** · [Ver versões](https://github.com/diogklmao/ToneVault/releases)

![Página inicial do ToneVault com o preset em destaque e a coleção de tons de álbum](verificacao-visual/inicio-desktop.png)

> Os tons de álbum são aproximações independentes criadas por fãs, inspiradas nas gravações
> referidas. Não são presets oficiais dos artistas, editoras ou estúdios.

## Stack

- .NET 11 / ASP.NET Core MVC
- Entity Framework Core 11 com SQLite
- Razor views e CSS escrito à mão (sem framework de UI)
- jQuery Validation disponível para os formulários
- Serviços de aplicação para pesquisa, CRUD, favoritos e clonagem de tons

## Aplicação de Windows

Descarrega `ToneVault.exe` da última Release e abre-o com um duplo clique. O catálogo, o editor e o Tone Universe abrem numa janela própria. Ao fechar a janela, o servidor local termina. Podes mover o executável ou criar um atalho. Os presets ficam em `%LOCALAPPDATA%\ToneVault\tonevault.db`.

A distribuição para Windows x64 inclui o .NET, as vistas e os recursos gráficos. A janela usa o Microsoft Edge WebView2 Runtime. Se faltar no teu PC, instala a versão Evergreen da Microsoft. Na primeira utilização, o .NET extrai os componentes nativos necessários para a cache do utilizador. [Obter o WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/)

Para copiar a biblioteca da versão web num primeiro arranque, executa na pasta da solução:

```powershell
.\dist\ToneVault.exe --import-database ".\ToneVault\tonevault.db"
```

A importação cria uma cópia SQLite e preserva a base original. Uma biblioteca desktop já existente tem prioridade. A partir daí, cada versão guarda as alterações na sua própria biblioteca.

Para gerar novamente o executável, executa `.\Publish-Windows.ps1` na pasta da solução. O script usa o SDK local quando disponível. Para desenvolvimento, a versão web também pode ser executada pelos comandos abaixo.

## Executar localmente

Pré-requisito: .NET SDK 11.

```bash
dotnet restore ToneVault/ToneVault.csproj
dotnet run --project ToneVault
```

Abre o endereço mostrado na consola (por predefinição `http://localhost:5130`). No primeiro
arranque, a aplicação aplica as migrações, cria `ToneVault/tonevault.db` e preenche o catálogo
com 10 tons de álbum. A base de dados é ignorada pelo git.

Se o SDK não estiver no PATH deste workspace, o SDK local pode ser usado com:

```bash
./.dotnet/dotnet run --project ToneVault
```

## Migrações

O EF Core CLI está fixado no manifesto `dotnet-tools.json`. Na pasta da solução, usa:

```bash
dotnet tool restore --tool-manifest dotnet-tools.json
dotnet tool run dotnet-ef migrations add <NomeDaMigracao> --project ToneVault
dotnet tool run dotnet-ef database update --project ToneVault
```

A aplicação também chama `Database.MigrateAsync()` no arranque, por isso uma instalação nova
fica pronta automaticamente.

## Estrutura

```
ToneVault/
  Controllers/        Home, AlbumTones, Library e Favorites
  Data/               DbContext, seeder idempotente e migrações EF
  Extensions/         Nomes de apresentação em pt-PT
  Models/             Album, Preset, Effect, PresetEffect e enums
  Services/           Pesquisa, filtros, CRUD, favoritos e clonagem
  ViewModels/         Modelos de lista, editor e detalhe
  Views/              Layout, catálogo, detalhes, biblioteca, favoritos e editor
  wwwroot/            Design system, JS do editor, artwork SVG original
```

## Funcionalidades

- Catálogo de 10 tons de álbum com pesquisa por nome, artista, álbum ou música
- Filtros por categoria, artista, álbum e favoritos, com ordenação
- Página de detalhes com cadeia de sinal, efeitos, parâmetros, equalização e notas
- Biblioteca pessoal com CRUD completo e persistência em SQLite
- Editor de presets com adição, remoção, ativação e reordenação de efeitos
- Favoritos persistentes no catálogo, na biblioteca e na página dedicada
- Clonagem de um tom de álbum para a biblioteca, onde fica totalmente editável
- Validação de formulários, mensagens, estados vazios, confirmação de eliminação e 404 em pt-PT
- Mapa de presets no Tone Universe e explorador da cadeia de sinal com modos Principiante e Avançado

Em *Master of Puppets*, a cadeia de sinal mostra a guitarra, os três pedais, o amplificador e a coluna. Seleciona uma etapa para consultar a sua função e os parâmetros guardados. Na ficha, os seis controlos do amplificador e os cursores do equalizador mostram os valores do preset. Para os alterar num tom de álbum, escolhe **Guardar na minha biblioteca** e depois **Editar preset**.

![Cadeia de sinal de Master of Puppets, da guitarra à coluna](verificacao-visual/cadeia-desktop.png)

![Ficha de Master of Puppets com o amplificador, os parâmetros dos três pedais e as notas de estudo](verificacao-visual/ficha-equipamento-desktop.png)

## Limitações conhecidas

- Não existe autenticação: a biblioteca é local e representa um único utilizador.
- A integração USB com o DNAfx GiT não faz parte desta fase.
- A reordenação dos efeitos é feita com botões de subir/descer, não com drag-and-drop.
- Se um efeito já existir na base de dados, o tipo existente é mantido.
