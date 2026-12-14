# Perfect World Mausoléu

Leia explicitamente o [AGENTS.md central](<../../AGENTS.md>) antes de alterar este projeto, mesmo aberto sozinho no VS Code. Resolva o link a partir deste arquivo, não do diretório corrente. Se não existir, use `PW_WORKSPACE_ROOT/AGENTS.md` quando a variável estiver definida, ou procure `Programas PW/AGENTS.md` entre ancestrais e seus irmãos. Informe se o catálogo estiver indisponível e continue nas partes independentes.

O central reúne o catálogo de projetos, ferramentas, skills e materiais do jogo. Antes de implementar ou investigar uma regra, consulte somente as referências pertinentes. O [código-fonte de referência](<../../Codigos PW/codigo_fonte/source/>) pode ajudar a investigar o Mausoléu: verifique a versão e cite arquivo/linha; esse fonte não comprova o comportamento do cliente atual. Para investigação de funcionalidades do executável, leia e aplique a skill global `automacao-windows-ghidra` indicada no central.

## Orientações do projeto

- Mantenha o solucionador independente da interface WPF.
- Preserve a estética compacta escura e os indicadores de ordem; não use recursos externos sem necessidade.
- Não automatize interações com o cliente do jogo; o app é um auxiliar manual.
- Trate as máscaras Lights Out como hipótese até validação empírica. Se houver diferenças, atualize o mapeamento e os testes.
- Valide os 512 estados iniciais e os três objetivos, incluindo estado já resolvido e minimalidade.
- Documente mudanças e resultados de compilação/testes reais.
