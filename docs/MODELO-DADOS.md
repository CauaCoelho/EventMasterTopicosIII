# EventMaster — Modelo de Dados

## Diagrama entidade-relacionamento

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
