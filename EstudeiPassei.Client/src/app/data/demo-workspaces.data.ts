import { EspacoTrabalho } from '../pages/dashboard/dashboard';

export function criarEspacosDemo(): EspacoTrabalho[] {
  const agora = Date.now();
  return [
    {
      id: 1001,
      nome: 'Arquitetura .NET & C#',
      abaAtiva: 'tarefas',
      tarefas: [
        {
          id: 101,
          titulo: 'Revisar ciclos de vida de DI (Scoped vs Singleton)',
          concluida: false,
          anotacoes:
            'Atenção à Captive Dependency: nunca injetar um serviço Scoped (ex: DbContext) dentro de um Singleton. Usar IServiceScopeFactory quando necessário.'
        },
        {
          id: 102,
          titulo: 'Praticar LINQ e execução adiada (Deferred Execution)',
          concluida: false,
          anotacoes:
            'Where, Select e OrderBy só executam na materialização (ToList, Count, foreach).'
        },
        {
          id: 103,
          titulo: 'Resolver lista de questões de async/await e Task.WhenAll',
          concluida: true,
          anotacoes: 'Concluído com 90% de acerto!'
        }
      ],
      anotacoes:
        'RESUMO — PERFORMANCE EM .NET & BANCO DE DADOS\n\n1. Evite N+1 queries em loops: prefira carregamento em lote (batching) ou projeções diretas.\n2. Use AsNoTracking() em consultas somente leitura no EF Core.\n3. Prefira ExecuteUpdateAsync / ExecuteDeleteAsync para atualizações em massa fora do ChangeTracker.\n4. Para leitura de payloads JSON grandes, considere Utf8JsonReader em streaming.',
      flashcards: [
        {
          id: 201,
          frente: 'Qual a diferença entre igualdade em record e class no C#?',
          verso:
            'Records implementam igualdade por valor (comparam propriedades), enquanto classes usam igualdade por referência por padrão.',
          pontuacao: 2,
          proximaRevisao: agora - 1000
        },
        {
          id: 202,
          frente: 'O que é uma Captive Dependency em Injeção de Dependência?',
          verso:
            'Ocorre quando um serviço de ciclo de vida mais curto (ex: Scoped) é injetado em um serviço mais longo (ex: Singleton), mantendo-o preso na memória.',
          pontuacao: 1,
          proximaRevisao: agora - 1000
        },
        {
          id: 203,
          frente: 'Quando uma consulta LINQ com .Where() é efetivamente executada?',
          verso:
            'Somente na materialização (iteração com foreach, ToList(), Count(), FirstOrDefault()), devido à execução adiada (Deferred Execution).',
          pontuacao: 3,
          proximaRevisao: agora - 1000
        }
      ]
    },
    {
      id: 1002,
      nome: 'Concurso · Direito Constitucional',
      abaAtiva: 'tarefas',
      tarefas: [
        {
          id: 104,
          titulo: 'Revisar Art. 5º — Remédios Constitucionais',
          concluida: false,
          anotacoes:
            'Habeas Corpus (liberdade de locomoção), Habeas Data (informações pessoais), Mandado de Segurança (direito líquido e certo), Ação Popular.'
        },
        {
          id: 105,
          titulo: 'Fazer 20 questões de Organização do Estado',
          concluida: false
        },
        {
          id: 106,
          titulo: 'Ler resumo de Princípios Fundamentais (Arts. 1º ao 4º)',
          concluida: true
        }
      ],
      anotacoes:
        'FUNDAMENTOS DA REPÚBLICA (SO-CI-DI-VA-PLU)\n- Soberania\n- Cidadania\n- Dignidade da pessoa humana\n- Valores sociais do trabalho e da livre iniciativa\n- Pluralismo político\n\nDica de prova: não confundir Fundamentos (Art. 1º) com Objetivos (Art. 3º — verbos no infinitivo: construir, garantir, erradicar, promover).',
      flashcards: [
        {
          id: 204,
          frente: 'Qual o mnemônico dos Fundamentos da República (Art. 1º da CF/88)?',
          verso:
            'SO-CI-DI-VA-PLU: Soberania, Cidadania, Dignidade da pessoa humana, Valores sociais do trabalho/livre iniciativa e Pluralismo político.',
          pontuacao: 2,
          proximaRevisao: agora - 1000
        },
        {
          id: 205,
          frente: 'Qual remédio constitucional protege direito líquido e certo não amparado por HC ou HD?',
          verso: 'Mandado de Segurança (Art. 5º, LXIX da CF/88).',
          pontuacao: 1,
          proximaRevisao: agora - 1000
        }
      ]
    },
    {
      id: 1003,
      nome: 'Inglês Técnico (B2)',
      abaAtiva: 'tarefas',
      tarefas: [
        {
          id: 107,
          titulo: 'Praticar 15 min de leitura de documentação técnica sem tradutor',
          concluida: false
        },
        {
          id: 108,
          titulo: 'Revisar Phrasal Verbs de reuniões e code review',
          concluida: true
        }
      ],
      anotacoes:
        'EXPRESSÕES ÚTEIS EM CODE REVIEW & DAILY\n- "Walk me through..." -> Me explique passo a passo...\n- "Trade-off" -> Escolha/compromisso entre prós e contras\n- "Bottleneck" -> Gargalo de performance\n- "Roll back" -> Reverter uma alteração/deploy',
      flashcards: [
        {
          id: 206,
          frente: 'O que significa "bottleneck" em engenharia de software?',
          verso: 'Gargalo — o ponto de um sistema que limita o desempenho geral.',
          pontuacao: 3,
          proximaRevisao: agora - 1000
        },
        {
          id: 207,
          frente: 'Como dizer "reverter um deploy" em inglês técnico?',
          verso: 'Roll back a deployment (ou perform a rollback).',
          pontuacao: 2,
          proximaRevisao: agora - 1000
        }
      ]
    }
  ];
}
