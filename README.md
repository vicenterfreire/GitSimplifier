# GitSimplifier

Gerenciador Git simples em **WPF + Blazor Hybrid** (janela desktop Windows), usando Clean Architecture e o Git CLI instalado na máquina.

## Requisitos

- .NET SDK 11.x
- Git disponível no `PATH`
- WebView2 Runtime (já presente na maioria dos Windows com Edge)

## Executar

```bash
dotnet run --project src/GitSimplifier.Desktop -- --repo "C:\caminho\do\repositorio"
```

Se `--repo` não for informado, o diretório atual é usado. Também funciona no formato `--repo=C:\caminho`.

Para gerar o executável:

```bash
dotnet publish src/GitSimplifier.Desktop -c Release -r win-x64 --self-contained false
```

## O que existe hoje

- Janela desktop com sidebar `Branches` / `Commits` / `Diff`, lista central e footer de ações.
- Lista de branches locais com marcação da branch atual.
- Lista dos últimos 200 commits da branch atual.
- Painel `Diff` com as alterações não staged da working tree.
- Ações do footer:
  - `Commit`: `git commit -m <mensagem>` (**não** faz `git add`).
  - `Merge`: `git merge --no-edit <branch selecionada>` na branch atual.
  - `Checkout`: `git switch <branch selecionada>`.
  - `Pull`: `git pull --ff-only`.
  - `Push`: `git push` se houver upstream; senão `git push -u origin <branch atual>`. Sem force.
  - `Nova branch`: `git switch -c <nome>` (cria a partir da branch atual e já faz checkout).
  - `Fetch`: `git fetch --all --prune`.
  - `Diff`: atualiza o painel de alterações não staged.
- `Merge` e `Checkout` ficam desabilitados quando a branch selecionada já é a atual.
- `Push` fica desabilitado quando não há branch atual.

## Estrutura

```text
src/
  GitSimplifier.Domain/         Entidades (Branch, Commit)
  GitSimplifier.Application/    Porta IGitRepository + casos de uso
  GitSimplifier.Infrastructure/ Adaptador GitProcessRunner/GitCliRepository
  GitSimplifier.Desktop/        WPF + BlazorWebView, DI e painel Razor
```

As dependências apontam para dentro: `Desktop -> Application -> Domain` e `Infrastructure -> Application/Domain`. O `App.xaml.cs` faz a composição na raiz.

## Decisões

- **WPF + Blazor Hybrid**: tela desktop Windows sem exigir a workload MAUI. Os componentes Razor são hospedados em `BlazorWebView` com WebView2.
- **Git CLI via `Process`** com `ArgumentList` (sem shell), saída/erro lidos em paralelo e timeout de 60 s.
- **Commits apenas da branch atual**, limite de 200, para manter a primeira versão previsível.
- **Sem `git add` automático**: o usuário escolhe commitar somente o que já está staged.
- **Pull somente fast-forward**: nunca cria merge commit nem reescreve histórico.
- **Push sem force**: usa o upstream quando existe; caso contrário publica em `origin` com `-u`.
- **Diff da working tree**: primeiro versão mostra apenas `git diff` (não staged).
- **Criação de branch a partir da atual**, com checkout imediato.
- **Fetch em todos os remotes com prune**, removendo referências de branches remotos apagados.
- **Sem seletor de pasta por enquanto**: o repo vem de `--repo` ou do diretório atual.

## Notas técnicas

- O SDK 11 gera `.slnx` por padrão.
- O projeto Desktop usa `Microsoft.NET.Sdk.Razor` com `UseWPF=true` para compilar `.razor` dentro do app WPF.
- O TFM é `net11.0-windows10.0.17763.0`; declarar essa versão mínima do Windows evita o erro de carregamento do `Microsoft.Windows.SDK.NET` pelo WebView2.
- Os arquivos de `wwwroot` são servidos como static web assets embarcados; não é necessário copiá-los manualmente.
