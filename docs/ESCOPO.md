# Escopo — EventMaster
Sistema acadêmico de eventos e ingressos. Administrador gerencia cadastros e todos os eventos; organizador gerencia seus eventos, lotes, programação e presença; participante consulta eventos, inscreve-se e emite certificados após presença. Visitante consulta catálogo e valida certificados.

## Regras
- Eventos em rascunho são editáveis; publicação exige lote ativo válido e capacidade compatível.
- Inscrições gratuitas, uma por participante/evento; vendas respeitam datas e capacidade.
- Check-in por código único, de duas horas antes do início até o fim do evento; segunda entrada rejeitada.
- Certificado somente após presença; validação pública por código. Impressão pelo navegador.
- Exclusão somente sem histórico relevante; cancelamento de evento futuro sem presença e sem pagamentos impeditivos preserva registros; encerramento manual após o fim.
- ViaCEP preenche endereço do local, publicado nos detalhes do evento. Falhas são tratadas.
- Pagamentos, favoritos, avaliações e notificações ainda não possuem fluxos completos nesta versão.

## Casos de uso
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
## Aceite
Emitir ingresso, registrar check-in, rejeitar segunda entrada, emitir certificado para presente e rejeitar emissão para ausente. Ver roteiro em VALIDACAO-INTERFACE.md e script em scripts/Testar-Aceite.ps1.
