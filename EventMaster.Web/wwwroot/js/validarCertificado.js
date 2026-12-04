(function () {
    document.addEventListener('DOMContentLoaded', function () {

        const formulario = document.getElementById('validacao-form');
        const codigo = document.getElementById('validacao-codigo');
        const botao = document.getElementById('validacao-botao');
        const resultado = document.getElementById('validacao-resultado');

        let consultando = false;

        function adicionarTexto(tag, texto, classe) {
            const elemento = document.createElement(tag);

            elemento.textContent = texto;

            if (classe) {
                elemento.className = classe;
            }

            resultado.appendChild(elemento);
        }

        function mostrarErro(mensagem) {
            resultado.replaceChildren();

            resultado.className =
                'mt-6 rounded-lg p-5 bg-red-950 border border-red-700 flex flex-col gap-2';

            adicionarTexto(
                'h2',
                'Não foi possível validar o certificado',
                'text-xl font-bold text-red-400'
            );

            adicionarTexto('p', mensagem, 'text-red-200');
        }

        function mostrarCertificado(dados) {
            resultado.replaceChildren();

            resultado.className =
                'mt-6 rounded-lg p-5 bg-emerald-950 border border-emerald-700 flex flex-col gap-3';

            adicionarTexto(
                'h2',
                'Certificado válido',
                'text-2xl font-bold text-emerald-400'
            );

            adicionarTexto(
                'p',
                dados.titulo,
                'font-semibold text-lg'
            );

            adicionarTexto(
                'p',
                'Participante: ' + dados.nomeParticipante
            );

            adicionarTexto(
                'p',
                'Evento: ' + dados.nomeEvento
            );

            adicionarTexto(
                'p',
                'Data de emissão: ' +
                new Date(dados.dataEmissao).toLocaleString('pt-BR')
            );

            adicionarTexto(
                'p',
                'Código de validação:'
            );

            adicionarTexto(
                'p',
                dados.codigoValidacao,
                'font-mono break-all text-emerald-300'
            );

            adicionarTexto(
                'p',
                dados.mensagem || 'Autenticidade confirmada.',
                'text-emerald-400 font-semibold'
            );
        }

        async function validar() {
            if (consultando) return;

            const valor = codigo.value.trim().toUpperCase();

            if (!/^[A-F0-9]{48}$/.test(valor)) {
                mostrarErro(
                    'Informe um código válido de 48 caracteres.'
                );
                return;
            }

            consultando = true;
            botao.disabled = true;
            botao.textContent = 'Consultando...';

            resultado.className =
                'mt-6 rounded-lg p-5 bg-slate-800';

            resultado.textContent =
                'Verificando autenticidade do certificado...';

            try {
                const resposta = await fetch(
                    '/api/Certificados/validar/' +
                    encodeURIComponent(valor)
                );

                const dados = await resposta.json()
                    .catch(function () {
                        return {};
                    });

                if (!resposta.ok || dados.valido !== true) {
                    mostrarErro(
                        dados.mensagem ||
                        'Certificado não encontrado ou inválido.'
                    );

                    return;
                }

                mostrarCertificado(dados);

            } catch (erro) {
                mostrarErro(
                    'Não foi possível consultar o servidor. Tente novamente.'
                );

            } finally {
                consultando = false;
                botao.disabled = false;
                botao.textContent = 'Validar certificado';
            }
        }

        formulario.addEventListener('submit', function (e) {
            e.preventDefault();
            validar();
        });

        const codigoUrl = new URLSearchParams(
            window.location.search
        ).get('codigo');

        if (codigoUrl) {
            codigo.value = codigoUrl;
            validar();
        }
    });
})();