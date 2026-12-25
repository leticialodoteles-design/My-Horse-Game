# My Horse Game | Instruções de desenvolvimento

## Objetivo e autoridade

Jogo de hipismo com provas de salto, carreira, evolução dos cavalos e administração de uma hípica. O bem-estar dos cavalos tem prioridade sobre vencer. Multiplayer ao vivo só depois da validação dos sistemas principais.

A criadora decide as questões criativas e técnicas. Trabalhar em português brasileiro, em D:\My horse game. Não exigir entrevista prévia. Quando uma decisão for indispensável, perguntar uma coisa por vez e aguardar. Registrar decisões pendentes como TODO. Consultar a criadora antes de substituir instruções conflitantes.

## Estado e mapa do projeto

- Fase A, A.2 em validação. A criadora confirmou funcionamento com o Animator fechado e autorizou o avanço, o refinamento de movimentos e o som de galope. Manter a exceção de zoom do Animator registrada como pendência separada. A.3 depende da confirmação e autorização da criadora. Ver PROGRESSO.md e ROADMAP.md.
- Unity 6.7 (6000.7.1f1), C#, URP, Blender para modelos e animações, Git e GitHub (leticialodoteles-design/My-Horse-Game).
- Assets/Scenes/SampleScene.unity contém chão, luz, Main Camera e Horse_Player com Character Controller e Cavalo_Teste.
- A criadora aprovou a Cerca de treino na A.2. A cerca branca tem três réguas, postes de 1,40 m e quatro BoxCollider contínuos nos lados Norte, Sul, Leste e Oeste. Manter a margem para o cavalo e a cobertura dos cantos ao redimensionar a pista. A delimitação é fixa e não conta como obstáculo da prova.
- Assets/Horse/01_Unity reúne o FBX InPlace, as texturas, o prefab, Teste_passo.controller e Cavalo_Teste_Andamentos.controller. Preservar o segundo, mesmo vazio. O prefab ainda o referencia.
- Em Scripts, MovimentacaoCavalo move e alimenta o Animator. CameraCavalo segue o jogador. CavaloTesteAndamentos testa sem deslocamento e permanece desativado na cena. Editor/CavaloPrepararAndamentos reimporta o FBX e cria recursos. Não executar essa ferramenta como teste de leitura.
- Assets/Settings guarda perfis gráficos, Packages lista dependências e ProjectSettings define a configuração da Unity. Arquivos .meta mantêm os vínculos entre recursos.
- Preservar W para avançar, S ou soltar W para frear, A/D para girar, 1/2/3 para passo, trote e galope. Limites atuais de 1,246, 2,984 e 4,5 unidades/s. Não alterar aparência, controles ou velocidades sem decisão da criadora.
- Resources/GalopeAreia.wav dentro de Assets/Horse/01_Unity contém quatro passadas. MovimentacaoCavalo cria uma fonte de áudio para o jogador em Play. Ajustes de volume e transição ficam em Horse_Player. A cadência acompanha a duração do ciclo, sem garantia de alinhamento exato de cada casco. Validar no jogo.
- Salto e aterrissagem não localizados na A.1. Se surgir versão anterior, informar antes de restaurar. Não recriar na A.2.

## Fluxo obrigatório

1. Conferir o Git e analisar o que existe. Explicar objetivo, proposta, alternativas relevantes, arquivos envolvidos e riscos. Solicitar aprovação da etapa se ainda não houver autorização.
2. Executar somente a parte aprovada, em pequenas mudanças independentes. Reaproveitar sistemas funcionais. Usar C# compatível com Unity 6, nomes claros, convenções locais, responsabilidades simples e comentários úteis em português. Evitar duplicações e expor ajustes frequentes no Inspector.
3. Revisar diferenças e executar testes disponíveis. Distinguir leitura de arquivos, compilação, execução em Play e confirmação da criadora. Explicar conceitos, interação entre scripts, componentes, ajustes, erros e cliques exatos no editor.
4. Registrar objetivo, arquivos criados e alterados, resultado, testes feitos e pendentes, problemas conhecidos e proposta seguinte. Atualizar AGENTS.md quando decisões ou etapa mudarem.
5. Só concluir quando o projeto abrir sem erros de compilação, não houver novos erros no Console, comportamentos antigos funcionarem, o teste em Play der o resultado esperado e a criadora confirmar. Aguardar aprovação antes de avançar.

## Limites

- Trabalhar exclusivamente na pasta do projeto. Proteger alterações locais. Não apagar arquivos, descartar trabalho, fazer commit, push, reset destrutivo, limpeza do Git ou envio forçado sem autorização expressa.
- Não editar binários manualmente. Preservar cenas, prefabs, componentes, modelos, animações e .meta. Sem autorização, não instalar pacotes, trocar engine ou versão, alterar configurações importantes, reescrever sistemas inteiros nem substituir recursos.
- Não expor credenciais, implementar chat livre ou coletar nomes reais ou datas de nascimento de jogadores. Não usar logotipos da CBH nem apresentar o jogo como oficial.

## Regras fornecidas pela criadora

- categorias.csv na raiz é a tabela editável fornecida com base no Regulamento de Salto CBH 2026. Não houve conferência oficial nesta etapa. Comunicar divergências e pedir autorização antes de mudar valores.
- CSV em UTF-8, colunas separadas por ponto e vírgula, decimais com vírgula, alturas em metros e idades inclusivas de personagens fictícios em anos. Máximo vazio significa sem limite superior. Manter categorias sobrepostas. Não deduzir uma categoria única apenas pela idade. Leitura pelo jogo prevista na fase B.
- Idade mínima do cavalo em provas iniciais é 6 anos, de Mini-Mirim a Júnior é 7 e em Sênior e Sênior Top é 8.
- Obstáculo derrubado vale 4 pontos. Primeira refugada ou desobediência vale 4. Segunda elimina. Queda elimina. Somar 1 ponto por segundo iniciado acima do tempo concedido. Casos obrigatórios em ROADMAP.md.
- Cada cavalo terá nome, idade, nível de 1 a 5, energia, saúde e confiança. Cavalos cansados ou machucados precisam descansar e receber cuidados.

## TODO da criadora

- Nome definitivo, estilo visual, plataforma, perspectiva final, controles futuros e grau de realismo.
- Salto, assistência, trajetória, critérios de aterrissagem, desenho da pista e dos obstáculos.
- Detalhes das competições, progressão de personagens e cavalos, treino, envelhecimento, aposentadoria e gestão da hípica.
- Classificação, desempates, serviços online e regras de sincronização. Não antecipar arquitetura complexa.
