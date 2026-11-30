# ToneVault

## Contexto de utilização

O catálogo ajuda guitarristas a encontrar um som pelo álbum ou pela música. No editor, a tarefa passa a ser transcrever ou ajustar uma configuração enquanto se toca. A capa identifica a referência musical. A ordem dos efeitos, os valores e o estado ativo de cada pedal identificam o som.

## Superfícies, cor e tipografia

Os tokens globais estão em `ToneVault/wwwroot/css/site.css`. Usar `--bg` para o fundo, `--surface` para painéis e `--surface-2` para superfícies interiores. O cobre `--accent` identifica a localização na navegação, a ação principal e os valores ajustáveis. O estado de um efeito combina texto ou controlo marcado com cor. Reservar `--shadow-panel` para painéis e `--shadow-floating` para elementos sobrepostos.

Os títulos usam a família de apresentação definida no projeto. A leitura corrente usa a família de texto e os valores do equipamento usam numeração tabular. Alinhar as legendas aos controlos a que pertencem. As capas do catálogo conservam a proporção quadrada. A ilustração de destaque pode ocupar um enquadramento mais largo.

## Padrões de interação

- Usar ligações MVC para navegação, formulários GET para pesquisa e POST para alterações. O servidor confirma a gravação, eliminação ou mudança de favorito antes da mensagem de sucesso.
- Usar o mesmo cartão no catálogo, biblioteca e favoritos e a mesma ficha para presets de álbum e pessoais. No telemóvel, a capa acompanha os metadados numa linha. O destaque da página inicial conserva a apresentação editorial.
- No editor, manter agrupados a identidade, o equipamento, a equalização, a cadeia e as notas. Os parâmetros acompanham o seu efeito quando a posição muda.
- No explorador, Principiante explica o percurso e Avançado acrescenta os parâmetros gravados. No universo, a lista permite aceder aos mesmos presets que o mapa.
- Usar `--motion-fast` (105 ms) para feedback breve, `--motion` (160 ms) para revelar conteúdo e `--motion-panel` (210 ms) para o painel de navegação. O mapa acompanha diretamente o ponteiro. A preferência de movimento reduzido desativa a animação e a transição entre documentos.
- Manter o foco visível em fundos escuros e devolver o foco à origem ao fechar o explorador ou a navegação. Os campos usam etiquetas e mensagens de validação junto ao controlo.

## Verificação de uma alteração

Confirmar a leitura da ficha e o acesso aos filtros a 320 e 390 px, a organização em tablet e portátil e o enquadramento das capas em desktop. Ao alterar o editor, guardar e reabrir um preset com efeitos ordenados, um parâmetro personalizado e um efeito desativado. Fazer os ensaios de escrita numa base de dados de teste.
