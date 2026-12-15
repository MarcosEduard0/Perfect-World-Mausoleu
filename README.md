# PW Mausoléu
Aplicativo Windows em C# / WPF / .NET 10. Sem dependências externas.

O ícone do executável e da janela usa `mausoleu.ico`, incorporado durante a compilação.

## Abrir e compilar a solução
Abra `PW.Mausoleu.sln` no Visual Studio com suporte ao .NET 10 e WPF. Para compilar pelo PowerShell:

```powershell
dotnet build PW.Mausoleu.sln -c Release
```

Compilação Release validada no Windows em 14/12/2026, sem avisos ou erros.

## Formatação
As regras do projeto estão em `.editorconfig`. No Visual Studio, abra **Tools > Options** e procure **Code Cleanup**; habilite a execução do perfil ao salvar e inclua **Format document** no perfil. Para formatar o arquivo atual manualmente, use **Ctrl+K, Ctrl+D**. Pelo terminal, formate a solução com:

```powershell
dotnet format PW.Mausoleu.sln
```

## Executar
Instale o SDK .NET 10 no Windows. No PowerShell, dentro desta pasta:

```powershell
dotnet run --project PW.Mausoleu.csproj
```

## Publicar executável autocontido
```powershell
dotnet publish PW.Mausoleu.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```
Resultado em `bin/Release/net10.0-windows/win-x64/publish/`.

## Uso
Clique nas esferas para reproduzir as cores do jogo. Escolha **Todas brancas** ou **Todas pretas** e clique em Resolver. A sequência numerada indica o nome e a posição de cada esfera a atingir, usando a menor quantidade de golpes para a cor escolhida.

A disposição, confirmada pelo usuário no Círculo das Nove Estrelas, é:

```text
Xun     Li      Kun
Zhen    Zhong   Dui
Gen     Kan     Qian
```

A versão anterior tinha as linhas deslocadas: GEN aparecia no meio à esquerda, com XUN abaixo, o que alterava as vizinhanças associadas aos nomes. Essa disposição foi corrigida, preservando os desenhos de cada constelação.

Simular golpe e Simular resultado alteram somente o tabuleiro local, não o jogo. Ao passar o mouse sobre uma esfera, você pode conferir quais cores o modelo altera ao atingi-la. A edição manual ou a troca de objetivo invalida a solução anterior. Reiniciar coloca todas brancas.

## Testes

```powershell
dotnet run --project tests/PW.Mausoleu.Tests.csproj -c Release
```

Em 14/12/2026, passaram os 1.024 casos (512 estados × 2 objetivos), com resultado e minimalidade comparados a uma busca em largura independente. Também passaram os testes do golpe em GEN, reversibilidade, entradas inválidas e dos controles WPF: disposição, dois objetivos, sequência, simulações, troca de objetivo, edição manual e reinício. Os testes WPF carregam a janela sem exibi-la e não acessam o jogo.

## Limitações
Modelo clássico Lights Out: cada ataque inverte a própria posição e as vizinhas ortogonais, sem diagonais. O usuário confirmou a disposição e o caso GEN: GEN preta acende, ZHEN branca apaga e KAN preta acende. Os outros oito golpes ainda precisam de confirmação no jogo; os testes exaustivos comprovam o modelo matemático, não essa correspondência completa. Não houve teste novo dentro do cliente. Os desenhos das constelações são estilizados. Não acessa o processo do jogo.

Referências consultadas: [PWpedia — Whispering Mausoleum](https://pwi.fandom.com/wiki/Whispering_Mausoleum), que descreve a inversão das vizinhas, e [Perfect Guias — Círculo das Nove Estrelas](https://perfectguias.com.br/tutoriais/mausoleu-sussurrante-como-entrar-desafios-sala-estrategias-bosses.html), que descreve os dois objetivos de cor. A busca textual no fonte local fornecido não localizou a implementação específica do puzzle; o mapeamento desta correção vem da confirmação do usuário.
