param([string]$Base = 'https://localhost:7260', [string]$AdminEmail = 'admin@eventmaster.com', [string]$OrganizadorEmail = 'organizador@eventmaster.com')
$ErrorActionPreference = 'Stop'
function Login($email, $senha) { (Invoke-RestMethod -Uri "$Base/api/autenticacao/login" -Method Post -ContentType 'application/json' -Body (@{email=$email;senha=$senha}|ConvertTo-Json)).token }
function Api($method,$path,$token,$body=$null,$expected=200) {
 $args = @{Uri="$Base/api/$path";Method=$method;SkipHttpErrorCheck=$true}
 if($token){$args.Headers=@{Authorization="Bearer $token"}}
 if($null -ne $body){$args.ContentType='application/json';$args.Body=$body|ConvertTo-Json -Depth 8}
 $r=Invoke-WebRequest @args
 if([int]$r.StatusCode -ne $expected){throw "$method $path : esperado $expected, recebido $($r.StatusCode) $($r.Content)"}
 Write-Host "OK $method $path ($expected)" -ForegroundColor Green
 if($r.Content -and $r.Headers['Content-Type'] -match 'json'){return ($r.Content|ConvertFrom-Json)}
}
# PowerShell 7+, certificado HTTPS local confiável, aplicação em execução.
# Cria registros de teste exclusivos e preserva o histórico; não executa em produção.
$admin=Login $AdminEmail (Read-Host 'Senha administrador' -MaskInput)
$org=Login $OrganizadorEmail (Read-Host 'Senha organizador' -MaskInput)
$suffix=[guid]::NewGuid().ToString('N').Substring(0,10)
$cat=Api Post 'categoriasevento' $admin @{nome="Aceite $suffix";descricao='Teste automatizado'} 201
$loc=Api Post 'locaisevento' $admin @{nome="Auditório $suffix";logradouro='Praça da Sé';numero='100';complemento='';bairro='Sé';cidade='São Paulo';estado='SP';cep='01001-000';capacidade=50} 201
$organizers=Api Get 'organizadores' $admin
$owner=$organizers|Where-Object email -eq $OrganizadorEmail|Select-Object -First 1
if(!$owner){throw 'Organizador não localizado'}
$now=Get-Date; $start=$now.AddMinutes(90); $fmt='yyyy-MM-ddTHH:mm:ss'
$ev=Api Post 'eventos' $org @{nome="Aceite $suffix";descricao='Teste de integração';dataInicio=$start.ToString($fmt);dataFim=$start.AddHours(3).ToString($fmt);capacidade=10;organizadorId=$owner.id;localEventoId=$loc.id;categoriaEventoId=$cat.id} 201
$lot=Api Post 'lotesingresso' $org @{nome='Gratuito';preco=0;quantidadeDisponivel=10;dataInicio=$now.AddHours(-1).ToString($fmt);dataFim=$start.ToString($fmt);eventoId=$ev.id} 201
Api Patch "eventos/$($ev.id)/publicar" $org | Out-Null
$pass='Aceite@2026!'+$suffix
$tokens=@();$tickets=@()
foreach($n in 1,2){$email="aceite.$suffix.$n@example.com";Api Post 'autenticacao/cadastro' $null @{nome="Participante Aceite $n";email=$email;senha=$pass;telefone=$null;cpf=$null} 201|Out-Null;$t=Login $email $pass;$tokens+=$t;$i=Api Post 'inscricoes' $t @{eventoId=$ev.id;loteIngressoId=$lot.id} 201;$tickets+=$i.ingresso}
Api Post 'inscricoes' $tokens[0] @{eventoId=$ev.id;loteIngressoId=$lot.id} 409|Out-Null
Api Post 'checkin' $org @{eventoId=$ev.id;codigo=$tickets[0].codigo} 201|Out-Null
Api Post 'checkin' $org @{eventoId=$ev.id;codigo=$tickets[0].codigo} 409|Out-Null
$cert=Api Post 'certificados' $tokens[0] @{eventoId=$ev.id} 201
Api Post 'certificados' $tokens[0] @{eventoId=$ev.id} 409|Out-Null
Api Post 'certificados' $tokens[1] @{eventoId=$ev.id} 409|Out-Null
$v=Api Get "certificados/validar/$($cert.codigoValidacao)" $null
if(!$v.valido){throw 'Certificado não validado'}
Api Delete "eventos/$($ev.id)" $org $null 409|Out-Null
Api Delete "categoriasevento/$($cat.id)" $admin $null 409|Out-Null
Api Get 'ingressos/meus' $null $null 401|Out-Null
Api Post 'categoriasevento' $org @{nome='Sem permissão';descricao='Teste'} 403|Out-Null
Write-Host "Aceite concluído. Evento $($ev.id), certificado $($cert.codigoValidacao)." -ForegroundColor Green