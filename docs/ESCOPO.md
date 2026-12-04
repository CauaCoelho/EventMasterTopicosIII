# Escopo — EventMaster
Sistema acadêmico de eventos e ingressos. Administrador gerencia cadastros e todos os eventos; organizador gerencia seus eventos, lotes, programação e presença; participante consulta eventos, inscreve-se e emite certificados após presença. Visitante consulta catálogo e valida certificados.

## Contexto e objetivos

Centralizar a organização de eventos e o controle de inscrições, evitando entradas duplicadas e emissão de certificados sem presença. O objetivo é disponibilizar uma jornada integrada do cadastro do evento até a comprovação da participação.

## Requisitos funcionais

| ID | Requisito | Perfil |
|---|---|---|
| RF01 | Consultar catálogo, buscar, filtrar, ordenar e paginar eventos | Público |
| RF02 | Autenticar usuários e cadastrar participantes | Usuário |
| RF03 | Gerenciar categorias, locais, palestrantes e organizadores | Administrador |
| RF04 | Consultar CEP e preencher endereço do local | Administrador |
| RF05 | Criar, editar, publicar, cancelar, encerrar e excluir eventos conforme regras | Administrador/organizador |
| RF06 | Gerenciar lotes gratuitos e programação de palestrantes | Administrador/organizador |
| RF07 | Realizar inscrição e consultar ingresso e QR Code | Participante |
| RF08 | Registrar presença pelo código do ingresso | Administrador/organizador |
| RF09 | Emitir, consultar e imprimir certificado após presença | Participante |
| RF10 | Validar certificado por código | Público |
| RF11 | Consultar indicadores de eventos e participação | Administrador/organizador |

## Requisitos não funcionais

- API REST em ASP.NET Core/.NET 10, documentada por Swagger; persistência EF Core/SQL Server com migrations e seed idempotente.
- Autenticação JWT, autorização por perfil e propriedade, proteção de segredos e integridade referencial.
- Interface responsiva que consome a API; tratamento de falhas de comunicação, inclusive ViaCEP.
- Execução acadêmica local em HTTPS, com instruções reproduzíveis no README.

## Regras
- Eventos em rascunho são editáveis; publicação exige lote ativo válido e capacidade compatível.
- Inscrições gratuitas, uma por participante/evento; vendas respeitam datas e capacidade.
- Check-in por código único, de duas horas antes do início até o fim do evento; segunda entrada rejeitada.
- Certificado somente após presença; validação pública por código. Impressão pelo navegador.
- Exclusão somente sem histórico relevante; cancelamento de evento futuro sem presença e sem pagamentos impeditivos preserva registros; encerramento manual após o fim.
- ViaCEP preenche endereço do local, publicado nos detalhes do evento. Falhas são tratadas.
- Pagamentos, favoritos, avaliações e notificações ainda não possuem fluxos completos nesta versão.

## Casos de uso

![Diagrama de casos de uso](CASOS-DE-USO.svg)

Representação textual complementar:
```mermaid
flowchart LR
 A[Administrador] --> C[Gerenciar cadastros]
 A --> E[Gerenciar eventos e lotes]
 O[Organizador] --> E
 O --> P[Gerenciar programação]
 O --> K[Registrar presença]
 U[Participante] --> I[Inscrever-se e obter ingresso]
 U --> S[Emitir certificado]
 K --> S
 V[Visitante] --> L[Consultar catálogo e validar certificado]
 C --> CEP[Consultar ViaCEP]
```
## Integração externa

ViaCEP (https://viacep.com.br/) é consultado pelo servidor via HttpClient injetado. O retorno preenche o endereço do local e é utilizado nos detalhes do evento. CEP inválido, inexistente e indisponibilidade recebem tratamento.

## Aceite
Emitir ingresso, registrar check-in, rejeitar segunda entrada, emitir certificado para presente e rejeitar emissão para ausente. Ver roteiro em VALIDACAO-INTERFACE.md e script em scripts/Testar-Aceite.ps1.
