(async function () {
    const $ = id => document.getElementById(id);
    const code = new URLSearchParams(location.search).get('codigo') || '';
    try {
        if (!/^[a-f0-9]{48}$/i.test(code)) throw Error('Código inválido.');
        const response = await fetch('/api/certificados/validar/' + encodeURIComponent(code));
        const data = await response.json();
        if (!response.ok || !data.valido) throw Error(data.mensagem || 'Certificado inválido.');
        $('title').textContent = data.titulo; $('person').textContent = data.nomeParticipante;
        $('event').textContent = data.nomeEvento; $('issued').textContent = 'Emitido em ' + new Date(data.dataEmissao).toLocaleDateString('pt-BR');
        $('code').textContent = 'Código de validação: ' + data.codigoValidacao;
        $('validation').href = '/validarCertificado.html?codigo=' + encodeURIComponent(data.codigoValidacao);
        $('certificate').hidden = false; $('print').hidden = false; $('status').textContent = 'Autenticidade confirmada.';
        $('print').onclick = () => window.print();
    } catch (e) { $('status').textContent = e.message; }
})();