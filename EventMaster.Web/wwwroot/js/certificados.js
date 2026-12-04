(function () {
    document.addEventListener('DOMContentLoaded', function () {

        const formulario = document.getElementById('certificado-form');
        const evento = document.getElementById('certificado-evento');
        const botao = document.getElementById('certificado-emitir');
        const mensagem = document.getElementById('certificado-mensagem');
        const resultado = document.getElementById('certificado-resultado');
        const atualizar = document.getElementById('certificado-atualizar');

        if (!formulario) return;

        let ocupado = false;

        function mostrarMensagem(texto, erro) {
            mensagem.textContent = texto;

            mensagem.className = erro
                ? 'rounded-md p-3 bg-red-900 text-red-200'
                : 'rounded-md p-3 bg-emerald-900 text-emerald-200';
        }

        function atualizarBotoes() {
            botao.disabled = ocupado || !evento.value;
            atualizar.disabled = ocupado;
            evento.disabled = ocupado;
        }

        function formatarData(valor) {
            const data = new Date(valor);

            return Number.isNaN(data.getTime())
                ? 'Data indisponível'
                : data.toLocaleString('pt-BR');
        }

        function criarElemento(tag, texto, classe) {
            const elemento = document.createElement(tag);

            elemento.textContent = texto;

            if (classe) {
                elemento.className = classe;
            }

            return elemento;
        }

        function exibirCertificado(certificado) {
            resultado.replaceChildren();

            resultado.className =
                'rounded-md border border-emerald-500 p-4 flex flex-col gap-3';

            resultado.append(
                criarElemento(
                    'h3',
                    certificado.titulo,
                    'text-xl font-semibold text-emerald-400'
                ),
                criarElemento(
                    'p',
                    'Participante: ' + certificado.nomeParticipante
                ),
                criarElemento(
                    'p',
                    'Evento: ' + certificado.nomeEvento
                ),
                criarElemento(
                    'p',
                    'Emitido em: ' +
                    formatarData(certificado.dataEmissao)
                ),
                criarElemento(
                    'p',
                    'Código de validação:'
                ),
                criarElemento(
                    'p',
                    certificado.codigoValidacao,
                    'font-mono break-all text-emerald-400'
                )
            );

            const link = document.createElement('a');

            link.href =
                '/validarCertificado.html?codigo=' +
                encodeURIComponent(certificado.codigoValidacao);

            link.textContent = 'Validar este certificado';

            link.className =
                'rounded-md bg-emerald-600 text-white text-center p-3';

            resultado.appendChild(link);
        }

        async function carregarEventos() {
            ocupado = true;
            atualizarBotoes();

            evento.replaceChildren(
                new Option('Carregando eventos...', '')
            );

            try {
                const respostas = await Promise.all([
                    window.EventMaster.apiFetch('/api/Ingressos/meus'),
                    window.EventMaster.apiFetch('/api/Certificados/meus')
                ]);

                const ingressos = await respostas[0].json();
                const certificados = await respostas[1].json();

                const eventosCertificados = new Set(
                    certificados.map(item => item.eventoId)
                );

                const disponiveis = ingressos.filter(item =>
                    item.checkInRealizado === true &&
                    item.status === 2 &&
                    !eventosCertificados.has(item.eventoId)
                );

                evento.replaceChildren(
                    new Option('Selecione um evento', '')
                );

                disponiveis.forEach(item => {
                    evento.add(
                        new Option(item.nomeEvento, item.eventoId)
                    );
                });

                if (!disponiveis.length) {
                    evento.replaceChildren(
                        new Option(
                            'Nenhum certificado disponível para emissão',
                            ''
                        )
                    );
                }

            } catch (erro) {
                evento.replaceChildren(
                    new Option('Erro ao carregar eventos', '')
                );

                mostrarMensagem(erro.message, true);

            } finally {
                ocupado = false;
                atualizarBotoes();
            }
        }

        formulario.addEventListener('submit', async function (e) {
            e.preventDefault();

            if (ocupado) return;

            const eventoId = Number(evento.value);

            if (!eventoId) {
                mostrarMensagem('Selecione um evento.', true);
                return;
            }

            ocupado = true;
            atualizarBotoes();

            botao.textContent = 'Emitindo certificado...';

            try {
                const resposta = await window.EventMaster.apiFetch(
                    '/api/Certificados',
                    {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/json'
                        },
                        body: JSON.stringify({
                            eventoId: eventoId
                        })
                    }
                );

                const certificado = await resposta.json();

                exibirCertificado(certificado);

                mostrarMensagem(
                    'Certificado emitido com sucesso!',
                    false
                );

                await carregarEventos();

                // Atualiza a listagem original do participante.
                window.setTimeout(function () {
                    window.location.hash = 'certificados';
                    window.location.reload();
                }, 4000);

            } catch (erro) {
                mostrarMensagem(
                    erro.message || 'Não foi possível emitir o certificado.',
                    true
                );

            } finally {
                ocupado = false;
                botao.textContent = 'Emitir certificado';
                atualizarBotoes();
            }
        });

        evento.addEventListener('change', atualizarBotoes);

        atualizar.addEventListener('click', carregarEventos);

        carregarEventos();
    });
})();