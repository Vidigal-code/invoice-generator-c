# invoice-generator-c documentation

## 🇧🇷 Descrição em Português

<details>
<summary><strong>Ver detalhes</strong></summary>

Contrato de documentação: **GitPageDocs 0.0.33**. Versão da documentação da aplicação: **1.0.0**.

O fluxo de Pages existente gera o visualizador a partir da tag `v0.0.33`; a publicação exige um envio (*push*) ou o disparo explícito do fluxo.

A configuração raiz mantém a identidade do projeto, o tema e o histórico de versões. Os recursos oficiais de layout estão fixados em `v0.0.33`. O Markdown, os catálogos de rotas e os textos da interface ficam nesta pasta.

### Leitura e edição

- Comece por [primeiros passos](docs/versions/1.0.0/pt/getting-started.md) ([English](docs/versions/1.0.0/en/getting-started.md) · [español](docs/versions/1.0.0/es/getting-started.md)).
- O documento de escopo do desafio é o [escopo técnico](docs/versions/1.0.0/pt/technical-scope.md) ([technical scope](docs/versions/1.0.0/en/technical-scope.md) · [alcance técnico](docs/versions/1.0.0/es/technical-scope.md)).
- Toda página existe em português (`pt/`), inglês (`en/`) e espanhol (`es/`). Mantenha as três alinhadas e as rotas sincronizadas em `docs/versions/1.0.0/config.json`.
- Os textos da interface de cada idioma ficam em `langs/pt.json`, `langs/en.json` e `langs/es.json`, e no bloco `langmenu` de `config.json`.
- Valide o JSON, os links do Markdown e os destinos das rotas antes de publicar. Nunca copie arquivos de ambiente privados para a documentação.

### Ferramentas

Node.js 20 ou superior. Consulte a versão exata da CLI sem regenerar o conteúdo do projeto:

```sh
npx --yes --package @gitpagedocs/cli@0.0.33 gitpagedocs version
```

O *scaffold* genérico é um modelo, não um atualizador dos textos específicos do projeto. Revise e incorpore os padrões explicitamente. `--push`, `deploy` e `pages deploy` publicam alterações e estão fora deste fluxo de edição local.

Documentação do runtime: [GitPageDocs v0.0.33](https://github.com/Vidigal-code/git-page-docs/blob/v0.0.33/cli/README.md).

### Família de tema fixa e modo claro/escuro

`HideThemeSelector: true` oculta o seletor completo de temas e mantém a família escolhida em `ThemeDefault`. A troca entre claro e escuro continua disponível quando essa família tem um par válido. Um tema diferente vindo da URL ou do armazenamento do navegador não substitui a família fixa.

`ThemeModeDefault` é o valor inicial. Um modo válido em `modetheme=light` ou `modetheme=dark` na URL, um modo salvo ou o botão do leitor podem escolher claro/escuro dentro dessa família. O modo escolhido sobrevive a recarregamentos e à navegação entre documentos. Em telas estreitas, abra o Menu para chegar ao controle padrão. Sem um par válido, o controle é omitido.

As duas entradas do catálogo de layouts precisam habilitar `supportsLightAndDarkModes`, compartilhar o mesmo `supportsLightAndDarkModesReference` não vazio e declarar valores opostos de `mode` (`light` e `dark`). Este projeto usa o catálogo oficial com pares; mantenha a família e as preferências ao atualizar o runtime ou as versões fixadas de layout.

### Configuração de layout

As definições de layout usam o catálogo oficial `gitpagelayouts/config.json`, que contém `base`, `layouts` e `fallbackLayoutIds`. Os diretórios `gitpagelayouts/templates/` e `gitpagelayouts/docs/` e o arquivo `gitpagelayouts/README.md` do projeto de origem continuam disponíveis. `pnpm run layouts:sync` regenera os modelos e a documentação de layout a partir desse catálogo.

</details>

## 🇺🇸 English Description

<details>
<summary><strong>View details</strong></summary>

Documentation contract: **GitPageDocs 0.0.33**. Application documentation version: **1.0.0**.

The existing Pages workflow builds the viewer from tag `v0.0.33`; publishing requires a push or an explicit workflow dispatch.

The root configuration retains project identity, theme and version history. Official layout assets are pinned to `v0.0.33`. Markdown, route catalogs and interface strings remain in this folder.

### Reading and editing

- Start with [getting started](docs/versions/1.0.0/en/getting-started.md) ([português](docs/versions/1.0.0/pt/getting-started.md) · [español](docs/versions/1.0.0/es/getting-started.md)).
- The challenge scope document is [technical scope](docs/versions/1.0.0/en/technical-scope.md) ([escopo técnico](docs/versions/1.0.0/pt/technical-scope.md) · [alcance técnico](docs/versions/1.0.0/es/technical-scope.md)).
- Every page exists in Portuguese (`pt/`), English (`en/`) and Spanish (`es/`). Keep the three in step, and keep their routes synchronized in `docs/versions/1.0.0/config.json`.
- Interface strings for each language live in `langs/pt.json`, `langs/en.json` and `langs/es.json`, and in the `langmenu` block of `config.json`.
- Validate JSON, Markdown links and route destinations before publishing. Never copy private environment files into documentation.

### Toolchain

Node.js 20 or later. Inspect the exact CLI version without regenerating project content:

```sh
npx --yes --package @gitpagedocs/cli@0.0.33 gitpagedocs version
```

The generic scaffold is a template, not an updater for project-specific prose. Review and merge defaults explicitly. `--push`, `deploy` and `pages deploy` publish changes and are outside this local editing workflow.

Runtime documentation: [GitPageDocs v0.0.33](https://github.com/Vidigal-code/git-page-docs/blob/v0.0.33/cli/README.md).

### Fixed theme family and light/dark mode

`HideThemeSelector: true` hides the full theme picker and keeps the family selected by `ThemeDefault`. It still allows light/dark switching when that family has a valid pair. A different theme from the URL or browser storage cannot replace the fixed family.

`ThemeModeDefault` is the initial fallback. A valid mode from `modetheme=light` or `modetheme=dark` in the URL, a saved mode, or the reader’s toggle can select light/dark within that family. The selected mode survives reloads and document navigation. On narrow screens, open Menu to reach the standard control. Without a valid pair, the control is omitted.

Both entries in the layout catalog must enable `supportsLightAndDarkModes`, share the same nonempty `supportsLightAndDarkModesReference`, and declare opposite `mode` values (`light` and `dark`). This project uses the official paired catalog; keep its family and preferences when updating runtime or layout pins.

### Layout configuration

Layout settings use the official `gitpagelayouts/config.json` catalog, which contains `base`, `layouts` and `fallbackLayoutIds`. The upstream `gitpagelayouts/templates/`, `gitpagelayouts/docs/` and `gitpagelayouts/README.md` remain available. `pnpm run layouts:sync` regenerates templates and layout documentation from that catalog.

</details>
