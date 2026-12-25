# Planejamento de My Horse Game

Atualização de 25/12/2026. A.2 em validação após autorização da criadora. As tarefas futuras são propostas ajustáveis. As dependências indicam ordem técnica. Cada avanço exige aprovação da criadora e os critérios gerais de AGENTS.md. TODO indica uma decisão aberta.

## Fase A — Protótipo jogável

| Etapa | Depende de | Tarefas pequenas | Evidência para concluir |
|---|---|---|---|
| A.1 Revisão e correção | Diagnóstico | Conferir Git e compilação. Mapear Animator e prefab. Corrigir dois clipes esquerdos. Buscar salto e testar regressões. | Seis referências de galope corretas. Mãos, câmera e controles validados em Play. Resultado da busca registrado. |
| A.2 Movimentação, transições e som do galope | A.1 | Suavizar entrada e saída de curvas. Estabilizar trocas de andamento. Testar 1 → 2 → 3 e retorno, frenagem e som dos cascos. | W atinge os três limites atuais, S e soltar W param, A/D giram em movimento e as trocas permanecem estáveis. Nas duas mãos, os cascos soam durante o galope em solo e silenciam ao voltar ao trote. Volume ajustável, sem cortes ou duplicação perceptíveis. |
| A.3 Sincronização | A.2 | Comparar velocidade e apoio dos cascos. Inspecionar misturas e ambas as mãos. Avaliar os clipes de aceleração disponíveis. | Registrar teste lento, médio e rápido por andamento e nas duas mãos do galope. Sem troca indevida de mão. Deslizamento dentro da tolerância aprovada (TODO). |
| A.4 Física do salto | A.3 | Verificar eventual versão recuperada. Definir comando e trajetória (TODO). Testar saída do chão, voo, colisão e retorno ao solo. | Um salto por comando válido, sem novo impulso indevido no ar. Pouso retoma o movimento em três tentativas consecutivas. |
| A.5 Salto e aterrissagem | A.4 e clipes aprovados | Vincular saída, voo e pouso às fases físicas. Conferir retomada dos andamentos. | Observar uma saída e uma aterrissagem por salto, sem repetição no ar, deslocamento duplicado ou bloqueio após o pouso. |
| A.6 Pista | A.5 | Aprovar dimensões e desenho (TODO). Reaproveitar o piso e a cerca branca de treino da A.2. Ajustar as aproximações e reavaliar o perímetro com o salto ativo. | Percorrer trajeto planejado com a câmera acompanhando, sem ultrapassar os limites, cair pelo piso ou ficar preso no caminho. |
| A.7 Seis obstáculos | A.6 | Aprovar modelos e alturas (TODO). Montar um obstáculo testável. Posicionar e identificar os seis. | Seis identificadores distintos. Testar aproximação, passagem e colisão em cada um. |
| A.8 Largada, ordem e chegada | A.7 | Marcar início e fim. Registrar próximo obstáculo. Tratar cruzamento repetido e reinício. | Largada e seis passagens na ordem liberam uma única conclusão. Pular um item ou repetir o anterior não completa a sequência. |
| A.9 Validação completa | A.1 a A.8 | Reabrir a cena. Testar percurso completo, tentativa incompleta e reinício. Conferir Console e registrar retorno da criadora. | Dois percursos completos reproduzíveis. Tentativa incompleta não gera vitória. Reinício limpa o progresso. |

## Fase B — Competições

Começar após A.9. TODO definir critérios de refugada, queda e derrubada, tempo concedido e formato das provas com a criadora.

| Tarefa | Depende de | Implementação e teste de aceite |
|---|---|---|
| B.1 Derrubadas | A.9 | Identificar obstáculo e passagem. Testar toque sem queda e derrubada com múltiplos contatos. Contar uma vez por derrubada válida. |
| B.2 Refugadas e desobediências | B.1 | Distinguir aproximação, recusa e nova tentativa. Uma recusa prolongada conta uma vez. Nova desobediência conta como segunda. |
| B.3 Cronômetro | B.2 | Medir da largada à chegada. Testar reinício, tempo exato, excesso fracionário e inteiro. Resultado congela ao encerrar. |
| B.4 Pontuação | B.3 | Somar faltas e arredondar só o excesso positivo para cima. Conferir casos numéricos da tabela abaixo. |
| B.5 Eliminações | B.4 | Tratar queda e segunda desobediência. Ambos encerram a prova como eliminada, mesmo ao cruzar a chegada depois. |
| B.6 Categorias | B.5 | Ler as dez linhas do CSV sem duplicar valores em C#. Validar limites de altura e idade, sobreposições e mínimos dos cavalos. Testar abaixo, no limite e acima, incluindo máximo vazio. |
| B.7 Resultados | B.6 | Exibir categoria, tempo, faltas, total ou motivo da eliminação. Reproduzir os oito casos na interface. Reiniciar sem dados da prova anterior. |

### Casos obrigatórios de pontuação

Considerar dentro do tempo quando não houver excesso indicado.

| Caso | Resultado esperado |
|---|---|
| Percurso limpo dentro do tempo | 0 pontos |
| Um obstáculo derrubado | 4 pontos |
| Dois obstáculos derrubados | 8 pontos |
| Uma refugada e um obstáculo derrubado | 8 pontos |
| Duas refugadas | Eliminação |
| Queda | Eliminação |
| Excesso de 2,3 segundos | 3 pontos |
| Uma derrubada e excesso de 2,3 segundos | 7 pontos |

## Fase C — Carreira

Após B.7. TODO aprovar progressão, duração do tempo no jogo, cuidados, aposentadoria e recursos da hípica.

| Tarefa | Depende de | Implementação e teste de aceite |
|---|---|---|
| C.1 Personagens | B.7 | Criar personagem fictício e retomar carreira. Preservar atributos e categorias elegíveis ao recarregar, sem pedir dados pessoais reais. |
| C.2 Cavalos | C.1 | Cadastrar dois cavalos distintos. Manter nome, idade, nível de 1 a 5, energia, saúde e confiança independentes após salvar e carregar. |
| C.3 Bem-estar | C.2 | Aplicar cansaço, lesões, descanso e cuidados. Cavalos cansados ou machucados ficam fora das provas até a recuperação definida. |
| C.4 Treinamento | C.3 | Definir sessões e efeitos. Comparar atributos antes e depois. Impedir treino incompatível com a saúde do cavalo. |
| C.5 Progressão | C.4 | Separar evolução de cavaleiro ou amazona e cavalo. Testar desbloqueios e recusa de inscrição sem os requisitos aprovados. |
| C.6 Envelhecimento e aposentadoria | C.5 | Aplicar passagem do tempo aprovada. Testar limites de idade, retirada das provas e preservação do histórico. |
| C.7 Administração da hípica | C.6 | Organizar cavalos, cuidados e atividades. Reabrir a carreira e conferir que a rotina de cada cavalo foi preservada. |

## Fase D — Ranking e fantasmas

Após C.7. TODO definir empates, provas comparáveis e precisão da reprodução.

| Tarefa | Depende de | Implementação e teste de aceite |
|---|---|---|
| D.1 Histórico | C.7 | Registrar resultado, categoria e percurso. Reabrir o jogo e recuperar duas tentativas distintas sem duplicação. |
| D.2 Ranking | D.1 | Ordenar resultados válidos e identificar melhores tempos. Conferir empates e eliminações contra exemplos aprovados. |
| D.3 Gravação | D.2 | Registrar tempo, posição, orientação, andamento e saltos de uma tentativa. Validar ordem temporal do início ao fim. |
| D.4 Fantasma | D.3 | Reproduzir uma gravação sem colisão ou interferência na pontuação. Comparar passagem nos seis obstáculos e tempo final com a tolerância aprovada. |

## Fase E — Multiplayer online

Somente após validação de A a D e autorização específica. TODO decidir plataforma, serviço, limites de sessão e critérios de rede.

| Tarefa | Depende de | Implementação e teste de aceite |
|---|---|---|
| E.1 Arquitetura | D.4 | Desenhar responsabilidades de cliente e servidor, dados mínimos, privacidade e falhas. Aprovar desenho e custos antes de contratar serviços ou instalar pacotes. |
| E.2 Segurança e privacidade | E.1 | Usar identificadores sem dados pessoais, definir permissões e validar ações. Verificar acesso negado a outra conta e ausência de segredos nos registros. Sem chat livre. |
| E.3 Sincronização | E.2 | Conectar dois participantes de teste. Conferir jogador, cavalo, posição, andamento e salto em ambas as telas dentro dos limites acordados. |
| E.4 Competições online | E.3 | Compartilhar largada, percurso e resultado validado. Os dois clientes devem concordar sobre faltas, eliminações e classificação. |
| E.5 Testes multiplayer | E.4 | Simular latência, desconexão, retorno e fim da sessão. Conferir ausência de resultados duplicados e aplicação da política de reconexão aprovada. |
