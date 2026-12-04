# Roteiro de demonstração e entrega

## Preparação
- Confirmar commit final, acesso do professor ao repositório (jhoseju@gmail.com) e autoria de ambos.
- Executar a aplicação HTTPS e o script de aceite. Guardar o resultado real.
- Usar banco local de demonstração; não excluir dados existentes. Preparar evento novo com início daqui a 90 minutos e fim três horas depois; lote gratuito com início uma hora atrás e fim no início do evento. Capacidade 10.
- Criar dois participantes distintos pela interface; manter um sem check-in.

## Demonstração pela interface
1. Administrador: cadastrar local com CEP 01001-000, número 100 e capacidade 50. Mostrar endereço retornado; testar 00000-000 e mensagem de falha. Se indisponível, mostrar falha e evidência anterior real do mesmo código.
2. Organizador: criar evento, lote e publicar. Mostrar catálogo público, busca, filtros, ordenação e paginação quando houver mais de seis eventos.
3. Participantes: inscrever ambos, mostrar ingresso e QR Code do primeiro. Copiar código.
4. Organizador: registrar presença pelo código; repetir e mostrar bloqueio.
5. Primeiro participante: emitir certificado, imprimir e validar publicamente. Segundo: mostrar ausência de autorização de emissão por falta de presença.
6. Mostrar indicadores atualizados e registros persistidos no SQL Server (consulta abaixo).
7. Swagger: GET /api/eventos sem token; GET /api/indicadores sem token (401), com token de administrador (200), com token de participante (403).
8. Mostrar interface em desktop e largura de celular (F12, modo responsivo).
9. Cada integrante explica uma contribuição própria com commit e regra de negócio.

## Evidência SQL Server (somente leitura)

No banco usado pela aplicação (`EventMasterFrontTeste` no perfil HTTPS padrão), substitua 0 pelo ID do evento demonstrado:

```sql
DECLARE @EventoId int = 0;
SELECT e.Id, e.Nome, i.Id AS InscricaoId, i.Status AS StatusInscricao,
       g.Id AS IngressoId, g.Status AS StatusIngresso,
       c.Id AS CheckInId, cert.Id AS CertificadoId
FROM Eventos e
JOIN Inscricoes i ON i.EventoId = e.Id
LEFT JOIN Ingressos g ON g.InscricaoId = i.Id
LEFT JOIN CheckIns c ON c.IngressoId = g.Id
LEFT JOIN Certificados cert ON cert.CheckInId = c.Id
WHERE e.Id = @EventoId;
```

Esperado: dois inscritos, dois ingressos, apenas um check-in e um certificado para os registros deste teste. Não mostrar hashes de senha nem tokens.

## Slides sugeridos
1. EventMaster: problema, cenário e integrantes.
2. Escopo, perfis e casos de uso.
3. Arquitetura .NET, EF Core, SQL Server, JWT e ViaCEP.
4. Modelo de 17 entidades e relacionamentos 1:1, 1:N e N:N.
5. Regras de negócio e teste de aceite (demonstração ao vivo).
6. Integração externa, segurança, contribuições e limitações.

## Entrega
Confirmar README, escopo, diagramas, migrations, seed, Swagger, apresentação e hash final. Verificar autoria com `git shortlog -sne --all` e `git log --format="%h %an %s" --all`. Não declarar testes não executados como aprovados.

## Resultados já informados

Compilação anterior, teste automatizado de aceite, consulta SQL e carregamento corrigido do catálogo foram confirmados pelo integrante. Repetir o aceite na versão entregue e registrar as evidências restantes conforme o roteiro.
