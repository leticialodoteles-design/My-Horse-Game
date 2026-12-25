# Progresso de My Horse Game

**Estado atual — A.2 em validação.** A criadora confirmou funcionamento com a janela Animator fechada e autorizou o avanço. O registro mais recente está no fim deste documento.

### Retomada após a pausa de 25/12/2026

Abrir Assets/Scenes/SampleScene.unity na Unity 6000.7.1f1. A primeira tarefa é validar a cerca em Play nos quatro lados e nos cantos. Depois conferir as curvas, a redução do galope para o trote, o som de cascos e o Console. Os roteiros estão na seção A.2. O log registra a importação da cena e do material da cerca. A confirmação visual e física continua pendente.

Registrar o resultado com a criadora antes de iniciar A.3. A exceção de zoom do Animator continua em investigação. Nenhum salto foi restaurado ou recriado.

## 25/12/2026 — A.1 em validação

**Situação:** correção aplicada e verificações estáticas concluídas. Faltam teste em Play, comparação do Console e confirmação da criadora. A.2 não foi iniciada.

### Base existente

- Pasta D:\My horse game, Unity 6000.7.1f1, cena SampleScene já aberta durante a revisão. Git inicialmente limpo em main, commit 82f2ccf, coincidente com a referência local origin/main. Sem consulta remota, commit ou push.
- Existem movimentação com aceleração e frenagem, curvas, gravidade, seleção de andamentos, câmera de acompanhamento e 17 clipes configurados no FBX. A cena desativa CavaloTesteAndamentos. Funcionamento em Play ainda por confirmar.
- O protótipo ainda precisa de salto, aterrissagem, pista, seis obstáculos, largada, ordem e chegada. Fases B a E planejadas em ROADMAP.md.

### Entregas e alterações revisadas

- [x] Criados AGENTS.md, ROADMAP.md, PROGRESSO.md e categorias.csv na raiz. CSV para edição em planilha, sem leitor em C# nesta fase.
- [x] Único recurso do jogo alterado: Assets/Horse/01_Unity/Teste_passo.controller. No Blend Tree do estado Galope_Esquerda, o clipe médio passou de 709895446737834381 para 8001723911943158057 e o longo de 4985899323018432315 para -6454901054495672966. São identificadores internos de clipes do mesmo FBX.
- [x] Preservados galope direito, passada curta esquerda, velocidades, controles, câmera, scripts, aparência, cena, prefab, modelo, animações originais, configurações e arquivos .meta.

### Evidências sobre o Animator

O campo animator de MovimentacaoCavalo na cena salva aponta para o alvo 1977069861053726786. A instância de Cavalo_Teste atribui Teste_passo.controller a esse mesmo alvo. No Start, GetComponentInChildren procura o Animator novamente. A seleção em execução precisa ser conferida em Play.

O prefab original usa Cavalo_Teste_Andamentos.controller, com três parâmetros, sem estados e sem estado inicial. A cena também referencia esse controlador em outro alvo (4920867626476429384). Não foi possível confirmar se esse segundo alvo ainda está ativo. Não remover nem substituir o arquivo ou as referências sem autorização. Não aplicar as alterações da instância ao prefab durante os testes.

### Busca de salto e aterrissagem

- [x] Inspecionados nomes e conteúdo de recursos locais do projeto, scripts, arquivos de entrada, cena, prefab, controladores, metadados dos clipes, possíveis cópias e arquivos ignorados relevantes. Nenhum sistema anterior localizado.
- [x] Git local tem um único commit em todas as referências. Reflog sem versão anterior distinta, stash vazio e git fsck sem objetos inalcançáveis. Jump aparece nos controles genéricos e na navegação. Não há comando de salto no código do cavalo, impulso vertical positivo nem clipes configurados de salto e aterrissagem.
- Não houve busca fora do projeto, restauração ou recriação. TODO confirmar a origem de outra versão antes de A.4, caso esteja disponível.

### Verificações executadas

| Verificação | Resultado |
|---|---|
| Compilação isolada dos seis scripts antes da alteração de dados | Roslyn da própria Unity, com os arquivos de parâmetros gerados pelo projeto. Assembly-CSharp e Assembly-CSharp-Editor retornaram código 0, sem diagnósticos. Não houve alteração de C# depois disso. |
| Saída temporária da compilação | Temp/A1-f0ea23a8, ignorada pelo Git, com dois conjuntos de .rsp, .dll, .ref.dll e .pdb. As saídas usadas pelo editor foram preservadas. |
| Registro do editor | Logs/Editor.log contém compilação bem-sucedida. Não foram encontrados erros ou avisos CS. Havia mensagens do cliente de licenças, inclusive 404, e de consulta à interface de diagnóstico D3D12. Impacto em Play desconhecido. |
| Referências após a correção | Verificados os dois estados, suas árvores, os identificadores do FBX, as seis passadas e os limites 2,905 / 3,741 / 4,5. Todos correspondem aos valores esperados. |
| CSV | Dez linhas lidas em UTF-8. Nomes, limites de idade e alturas em centímetros conferidos com a tabela da criadora. Sem verificação de regulamento externo. |
| Revisão Git | Duas substituições no controlador. git diff --check sem erro. Aviso de normalização futura de LF para CRLF pelo Git. Nenhuma configuração alterada. |
| Testes Unity | Não foi localizada suíte automatizada própria. Não executados Play, teste visual ou build do jogo. |

### Roteiro de validação pendente

- [ ] Voltar à Unity e aguardar a atualização. Se necessário, usar Assets → Refresh. Conferir Window → General → Console antes de Play e anotar erros existentes. Não salvar modificações de teste.
- [ ] Em Assets → Horse → 01_Unity, abrir Teste_passo e depois Galope_Esquerda. Selecionar o Blend Tree. Conferir no Inspector os clipes Esquerda 01_Curto, 02_Medio e 03_Longo. Repetir para Direita.
- [ ] Em Play, abrir Horse_Player → Cavalo_Teste na Hierarchy. Confirmar Controller = Teste_passo, CavaloTesteAndamentos desativado e ausência de avisos novos sobre Animator.
- [ ] No Inspector de Horse_Player, manter Mao Direita marcada. Na janela Game, segurar W, trocar 1, 2 e 3, virar com A/D e frear com S. Testar também soltar W. Observar câmera e animações em piso livre.
- [ ] Apenas em Play, desmarcar Mao Direita, voltar à Game e acelerar com 3 e W. Observar no Animator o estado Galope_Esquerda e a mão nas passadas média e longa. Repetir com a direita. Observar possível deslizamento em baixa velocidade e registrar para A.3.
- [ ] Encerrar Play, comparar Console e confirmar o resultado com a criadora. Se houver falha, registrar mensagem, objeto e comando que a reproduz. Manter A.1 aberta até resolver e validar.

**Proposta seguinte:** após confirmação e autorização, medir transições e frenagem em A.2 antes de propor qualquer ajuste.

## 25/12/2026 — Segunda verificação da A.1

A.1 permanece aberta. A correção anterior estava intacta. Nesta revisão, apenas este registro foi atualizado entre os arquivos de desenvolvimento. Os quatro arquivos na raiz e as duas substituições em Teste_passo.controller continuam locais, sem commit. O planejamento contém 32 etapas e mantém as decisões em aberto.

### Evidências adicionais

- O log registra importação de Teste_passo.controller pela Unity e duas entradas em Play. Estes são registros do editor, sem observação visual do comportamento do cavalo por quem fez esta revisão.
- A cena salva e a cópia temporária usada na entrada em Play (Temp/__Backupscenes/0.backup, examinada somente em leitura) ligam o Animator 1977069861053726786 a Teste_passo. Na cópia, a referência externa 12 identifica esse controlador, enquanto a 13 identifica o controlador vazio em outro alvo. Não foi demonstrado que o segundo alvo esteja ativo.
- As cinco transições de Any State apontam para os estados previstos. Os três parâmetros coincidem em nome e tipo com o C#. Para Andamento = 3, MaoDireita verdadeiro leva ao galope direito e falso ao esquerdo. As seis passadas, seus limites e as dez linhas do CSV passaram novamente nas verificações estáticas.
- Recompilação isolada após a correção, com saída em Temp/A1-c5e9561d. Jogo e editor retornaram 0 sem diagnósticos. git diff --check e git fsck passaram. Permanece o aviso de normalização de fim de linha do Git.
- A nova busca local e no histórico não recuperou o salto. A ocorrência de Jump na cópia temporária era maxJumpAcrossDistance, uma configuração de navegação.

### Exceção observada e teste para isolar a causa

Na leitura de Logs/Editor.log, houve 94 ocorrências de NullReferenceException iniciadas em UnityEditor.Graphs.AnimationStateMachine.GraphGUI.GetFocusRect, na sequência de rolagem e zoom da janela Animator (ZoomManipulator.OnScroll). A pilha aponta para a interface da Unity. Não foi estabelecida relação causal com a correção dos clipes. O erro de licença 404 também permanece registrado.

1. Guardar as mensagens existentes no Console. Sair de Play antes de começar se ele já estiver ativo. Fechar a aba Animator pelo menu da aba e anotar a contagem de erros.
2. Entrar em Play, testar as duas mãos e os controles pelo Inspector e pela aba Game, sem abrir Animator. Comparar o Console e anotar qualquer nova exceção.
3. Se essa rodada estiver limpa, abrir Window → Animation → Animator com Cavalo_Teste selecionado. Verificar primeiro sem zoom, depois fazer uma única rolagem sobre o gráfico. Registrar se a mesma exceção volta e em qual ação. Se aparecer, parar o teste, guardar a primeira mensagem e a pilha. Não mudar configurações globais.
4. Encerrar Play e confirmar o resultado com a criadora. A.2 continua sem autorização.

## 25/12/2026 — A.2, curvas, troca de andamento e som

A confirmação da criadora liberou a A.2. A exceção de zoom observada na janela Animator continua pendente. Não atribuir a ela falhas de movimentação sem evidência. A.3 não iniciada.

### Mudanças

- MovimentacaoCavalo.cs mantém controles, limites, aceleração e frenagem. CalcularCurva suaviza a entrada e a saída do giro e reduz a virada perto da parada. EscolherAndamento usa margens diferentes ao entrar e sair de um andamento para evitar alternância perto dos limites. A escolha do trote permite a redução mesmo com o limite de 2,984 próximo do galope.
- Criados Assets/Horse/01_Unity/Resources e GalopeAreia.wav com seus novos .meta. Efeito original de cascos sobre areia compacta, em mono, quatro passadas por repetição. Áudio 2D para o cavalo do jogador. A gravação original permanece local em UserSettings/AudioA2. Não é necessária para jogar.
- O script carrega o WAV no Start e adiciona um AudioSource em execução. LateUpdate ajusta a cadência conforme a duração do ciclo no Animator e suaviza o volume. Só inicia em galope com contato no chão. OnDisable interrompe a reprodução. Sem mudanças na cena, prefab, câmera, modelo ou clipes de animação.
- AGENTS.md e ROADMAP.md atualizados. categorias.csv preservado.

### Verificações

- Compilação isolada do jogo e editor com Roslyn da Unity concluída sem diagnósticos. Teste local em Temp/A2-71b77009 com Mono e a biblioteca de matemática da Unity. As 131 verificações passaram, incluindo simulação das velocidades a 30, 60 e 120 quadros/s com sequência 0 → 1 → 2 → 3 → 2 → 1 → 0, curvas simétricas, parada e limites de transição. O teste usou os métodos compilados de curva e seleção de andamento, sem simular física da cena.
- Gravação ouvida fora do jogo. WAV de 3,36 s, 48 kHz, 16 bits, mono, quatro trechos com áudio, extremos em zero e sem saturação digital. Importação confirmada em Logs/Editor.log. A relação entre ritmo e tempo de ciclo ainda precisa de avaliação visual e auditiva em Play.

### Teste pendente na Unity

1. Sair de Play, aguardar a recompilação e conferir o Console. Manter a janela Animator fechada no primeiro teste. Verificar se o áudio da janela Game está habilitado.
2. Voltar a Play, focar Game e usar W com 1, 2 e 3. Começar uma curva com A, soltar e repetir com D. Frear com S e depois testar soltar W. Esperar giro suave sem rotação parado e sem oscilações de andamento.
3. Ouvir pelo menos duas repetições em galope, fazendo uma curva para permanecer no piso. Reduzir para 2 mantendo W. Esperar entrada e saída graduais, sem galope audível durante o trote estável. Testar também com Mao Direita desmarcada somente em Play.
4. Em Horse_Player → Movimentacao Cavalo → Som dos cascos, testar Volume Galope em 0 e 0,55 e Transicao Som em 0,12 s. Conferir o Console ao sair de Play. Confirmar sensação das curvas, volume, ritmo e eventuais erros antes de avançar.

### A.2 — Cerca física de treino aprovada pela criadora

- Acrescentada a raiz Cerca de treino em Assets/Scenes/SampleScene.unity. Material branco próprio Assets/Scenes/CercaBranca.mat com seu novo .meta. Quatro lados, 80 postes com acabamento a 1,40 m e três réguas por lado. Nenhum script ou componente do cavalo foi modificado nesta alteração.
- O piso mede 60 × 60 unidades. Os quatro BoxCollider sólidos ocupam a faixa externa de 1 m, de 0,10 m abaixo do chão até 1,40 m acima dele, com sobreposição nos cantos. A face interna a 29 m do centro reserva espaço para o focinho. O limite não depende de colisões nas réguas individuais.
- Verificação estática da cena gravada: referências locais, material, altura e objetos anteriores preservados. Os quatro cantos têm cobertura dupla. Uma amostra de 3.600 direções a partir do centro encontrou cobertura em todo o perímetro. A simulação física em Play segue pendente.
- Testar em Play a aproximação frontal em passo e galope, chegada diagonal em cada canto e saída com W e A ou D. Confirmar que o cavalo permanece no piso, que o focinho não atravessa as réguas e que é possível voltar ao centro. Observar a câmera ao se afastar da cerca e o Console. Reavaliar a altura física ao implementar o salto.
