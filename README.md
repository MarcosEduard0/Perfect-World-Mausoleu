# PW Mausoléu
Aplicativo Windows em C# / WPF / .NET 10. Sem dependências externas.

## Abrir e compilar a solução
Abra `PW.Mausoleu.sln` no Visual Studio com suporte ao .NET 10 e WPF. Para compilar pelo PowerShell:

```powershell
dotnet build PW.Mausoleu.sln -c Release
```

Compilação Release validada no Windows em 14/12/2026, sem avisos ou erros. Essa verificação não inclui testes da interface ou das regras do puzzle.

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
Clique nas esferas para reproduzir as cores do jogo. Selecione o objetivo e resolva. Próximo golpe e Simular resultado alteram somente o tabuleiro local, não o jogo. A edição manual invalida a solução anterior. Reiniciar coloca todas brancas.

## Limitações
Modelo clássico Lights Out: cada ataque inverte a própria posição e as vizinhas ortogonais. Ainda não confirmado no Perfect World. Os nomes seguem o protótipo e podem ser ajustados após confirmar a disposição do jogo. Desenhos das constelações são estilizados. A busca examina as 512 combinações possíveis, escolhendo a menor quantidade de golpes. Não acessa o processo do jogo.
