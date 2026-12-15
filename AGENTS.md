# Perfect World Mausoléu

Leia explicitamente o [AGENTS.md central](<../../AGENTS.md>) antes de alterar este projeto, mesmo aberto sozinho no VS Code. Resolva o link a partir deste arquivo, não do diretório corrente. Se não existir, use `PW_WORKSPACE_ROOT/AGENTS.md` quando a variável estiver definida, ou procure `Programas PW/AGENTS.md` entre ancestrais e seus irmãos. Informe se o catálogo estiver indisponível e continue nas partes independentes.

O central reúne o catálogo de projetos, ferramentas, skills e materiais do jogo. Antes de implementar ou investigar uma regra, consulte somente as referências pertinentes. O [código-fonte de referência](<../../Codigos PW/codigo_fonte/source/>) pode ajudar a investigar o Mausoléu: verifique a versão e cite arquivo/linha; esse fonte não comprova o comportamento do cliente atual. Para investigação de funcionalidades do executável, leia e aplique a skill global `automacao-windows-ghidra` indicada no central.

## Orientações do projeto

- Mantenha o solucionador independente da interface WPF.
- Preserve a estética compacta escura e os indicadores de ordem; não use recursos externos sem necessidade.
- Não automatize interações com o cliente do jogo; o app é um auxiliar manual.
- Preserve a disposição confirmada pelo usuário em `PuzzleBoard.cs`: Xun/Li/Kun, Zhen/Zhong/Dui, Gen/Kan/Qian, de cima para baixo. A disposição anterior tinha as linhas deslocadas e associava os nomes às vizinhanças erradas.
- O usuário confirmou que um golpe em GEN inverte GEN, ZHEN e KAN. O modelo usa a própria esfera e vizinhas ortogonais; os outros oito golpes ainda precisam de confirmação empírica. Se houver diferenças, atualize o mapeamento e os testes.
- Ofereça somente os objetivos Todas brancas e Todas pretas. Busque a menor quantidade de golpes para a cor escolhida; não escolha a cor automaticamente.
- Valide os 512 estados iniciais para os dois objetivos, incluindo estado já resolvido e minimalidade. Execute `dotnet run --project tests/PW.Mausoleu.Tests.csproj -c Release`: compara com BFS independente, cobre o caso GEN e os controles WPF sem exibir janela nem acessar o jogo.
- Documente mudanças e resultados de compilação/testes reais.
