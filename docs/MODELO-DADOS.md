# EventMaster — Modelo de Dados

## Diagrama entidade-relacionamento

![Modelo de dados com chaves](DIAGRAMA-ER.svg)

As relações 1:1 admitem ausência do dependente até sua criação; os vínculos de usuário são opcionais.

```mermaid
erDiagram
    USUARIO o|--o| PARTICIPANTE : vincula
    USUARIO o|--o| ORGANIZADOR : vincula

    ORGANIZADOR ||--o{ EVENTO : organiza
    CATEGORIA_EVENTO ||--o{ EVENTO : classifica
    LOCAL_EVENTO ||--o{ EVENTO : recebe

    EVENTO ||--o{ EVENTO_PALESTRANTE : possui
    PALESTRANTE ||--o{ EVENTO_PALESTRANTE : apresenta

    EVENTO ||--o{ LOTE_INGRESSO : disponibiliza

    PARTICIPANTE ||--o{ INSCRICAO : realiza
    EVENTO ||--o{ INSCRICAO : recebe
    LOTE_INGRESSO ||--o{ INSCRICAO : vincula

    INSCRICAO ||--o| INGRESSO : gera
    INGRESSO ||--o| CHECK_IN : registra
    CHECK_IN ||--o| CERTIFICADO : permite

    INSCRICAO ||--o{ PAGAMENTO : possui

    PARTICIPANTE ||--o{ AVALIACAO_EVENTO : realiza
    EVENTO ||--o{ AVALIACAO_EVENTO : recebe

    PARTICIPANTE ||--o{ FAVORITO_EVENTO : adiciona
    EVENTO ||--o{ FAVORITO_EVENTO : recebe

    USUARIO ||--o{ NOTIFICACAO : recebe
```

## Observações

O modelo possui 17 entidades de domínio.

A associação entre eventos e palestrantes é realizada
pela entidade EventoPalestrante.

As relações entre inscrição, ingresso, check-in e
certificado garantem a rastreabilidade da participação.

Os índices únicos e as chaves estrangeiras são
configurados no EventMasterDbContext.

O diagrama representa os relacionamentos conceituais.
As propriedades, tipos e restrições completas estão
nas entidades e nas migrations versionadas.

## Chaves principais e estrangeiras

Todas as entidades têm PK `Id`. FKs conforme o modelo:

| Entidade | FKs |
|---|---|
| Usuario | ParticipanteId (opcional), OrganizadorId (opcional) |
| Evento | OrganizadorId, LocalEventoId, CategoriaEventoId |
| EventoPalestrante | EventoId, PalestranteId |
| LoteIngresso | EventoId |
| Inscricao | ParticipanteId, EventoId, LoteIngressoId |
| Ingresso | InscricaoId |
| CheckIn | IngressoId |
| Certificado | CheckInId |
| Pagamento | InscricaoId |
| AvaliacaoEvento | ParticipanteId, EventoId |
| FavoritoEvento | ParticipanteId, EventoId |
| Notificacao | UsuarioId |
| Organizador, Participante, CategoriaEvento, LocalEvento, Palestrante | Nenhuma |

## Integridade e índices

| Entidade | Restrições únicas além da PK |
|---|---|
| CategoriaEvento | Nome |
| Organizador | Email |
| Participante | Email; CPF quando informado |
| Usuario | Email; ParticipanteId e OrganizadorId quando informados |
| EventoPalestrante | EventoId + PalestranteId |
| Inscricao | ParticipanteId + EventoId |
| Ingresso | InscricaoId; Codigo |
| CheckIn | IngressoId |
| Certificado | CheckInId; CodigoValidacao |
| AvaliacaoEvento e FavoritoEvento | ParticipanteId + EventoId (em cada tabela) |

Os relacionamentos configurados usam `DeleteBehavior.Restrict`, evitando exclusões em cascata indevidas. A aplicação trata exclusões permitidas explicitamente e preserva histórico quando necessário. Preço do lote e valor do pagamento usam precisão decimal (10,2). Notificacao possui índice não único em UsuarioId + DataCriacao. As entidades complementares não implicam fluxo funcional completo.
