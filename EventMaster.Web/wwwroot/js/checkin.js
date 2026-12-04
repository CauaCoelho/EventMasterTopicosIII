(function () {
    document.addEventListener('DOMContentLoaded', function () {

        const formulario = document.getElementById('checkin-form');
        const evento = document.getElementById('checkin-evento');
        const codigo = document.getElementById('checkin-codigo');
        const botao = document.getElementById('checkin-botao');
        const mensagem = document.getElementById('checkin-mensagem');
        const lista = document.getElementById('checkin-lista');
        const atualizar = document.getElementById('checkin-atualizar');

        if (!formulario) return;

        let registrando = false;
        let consultaAtual = 0;

        function mostrarMensagem(texto, tipo) {
            mensagem.textContent = texto;
            mensagem.className = 'rounded-md p-3';

            if (tipo === 'sucesso') {
                mensagem.classList.add(
                    'bg-emerald-900',
                    'text-emerald-200'
                );
            } else if (tipo === 'erro') {
                mensagem.classList.add(
                    'bg-red-900',
                    'text-red-200'
                );
            } else {
                mensagem.classList.add(
                    'bg-slate-800',
                    'text-slate-200'
                );
            }
        }

        function atualizarBotao() {
            botao.disabled = registrando || !evento.value;
        }

        async function carregarEventos() {
            evento.disabled = true;
            atualizarBotao();

            try {
                const resposta = await window.EventMaster.apiFetch(
                    '/api/Eventos/meus'
                );

                const eventos = await resposta.json();

                const publicados = eventos.filter(
                    item => item.status === 2
                );

                evento.replaceChildren(
                    new Option('Selecione um evento', '')
                );

                publicados.forEach(item => {
                    evento.add(
                        new Option(item.nome, item.id)
                    );
                });

                if (!publicados.length) {
                    mostrarMensagem(
                        'Nenhum evento publicado encontrado.',
                        'info'
                    );
                }

            } catch (erro) {
                evento.replaceChildren(
                    new Option('Erro ao carregar eventos', '')
                );

                mostrarMensagem(erro.message, 'erro');

            } finally {
                evento.disabled = false;
                atualizarBotao();
            }
        }

        async function carregarPresencas() {
            const idConsulta = ++consultaAtual;
            const eventoId = Number(evento.value);

            if (!eventoId) {
                lista.textContent = 'Selecione um evento.';
                return;
            }

            lista.textContent = 'Carregando presenças...';

            try {
                const resposta = await window.EventMaster.apiFetch(
                    '/api/CheckIn/evento/' + eventoId
                );

                const presencas = await resposta.json();

                if (idConsulta !== consultaAtual) return;

                lista.replaceChildren();

                if (!presencas.length) {
                    lista.textContent =
                        'Nenhuma presença registrada neste evento.';
                    return;
                }

                const total = document.createElement('p');

                total.className =
                    'font-semibold text-emerald-400';

                total.textContent =
                    'Total de presentes: ' + presencas.length;

                lista.appendChild(total);

                presencas.forEach(item => {
                    const card = document.createElement('article');

                    card.className =
                        'rounded-md bg-dark-surface-container-high p-4 flex flex-col gap-1';

                    const nome = document.createElement('strong');
                    nome.textContent = item.nomeParticipante;

                    const horario = document.createElement('p');

                    horario.textContent =
                        'Entrada: ' +
                        new Date(item.dataHoraEntrada)
                            .toLocaleString('pt-BR');

                    const responsavel = document.createElement('p');

                    responsavel.textContent =
                        'Responsável: ' +
                        (item.responsavel || 'Não informado');

                    const status = document.createElement('span');

                    status.className = 'text-emerald-400';
                    status.textContent = 'Presença confirmada';

                    card.append(
                        nome,
                        horario,
                        responsavel,
                        status
                    );

                    lista.appendChild(card);
                });

            } catch (erro) {
                if (idConsulta === consultaAtual) {
                    lista.textContent =
                        'Erro ao consultar presenças: ' +
                        erro.message;
                }
            }
        }

        formulario.addEventListener('submit', async function (e) {
            e.preventDefault();

            if (registrando) return;

            const eventoId = Number(evento.value);
            const codigoIngresso = codigo.value.trim().toUpperCase();

            if (!eventoId) {
                mostrarMensagem('Selecione um evento.', 'erro');
                return;
            }

            if (!/^[A-F0-9]{48}$/.test(codigoIngresso)) {
                mostrarMensagem(
                    'Informe um código de ingresso válido.',
                    'erro'
                );
                return;
            }

            registrando = true;
            evento.disabled = true;
            atualizarBotao();

            botao.textContent = 'Validando ingresso...';

            mostrarMensagem(
                'Verificando ingresso no sistema...',
                'info'
            );

            try {
                const resposta = await window.EventMaster.apiFetch(
                    '/api/CheckIn',
                    {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/json'
                        },
                        body: JSON.stringify({
                            eventoId: eventoId,
                            codigo: codigoIngresso
                        })
                    }
                );

                const resultado = await resposta.json();

                mostrarMensagem(
                    'Entrada confirmada! Participante: ' +
                    resultado.nomeParticipante,
                    'sucesso'
                );

                codigo.value = '';

                await carregarPresencas();

            } catch (erro) {
                mostrarMensagem(
                    erro.message || 'Não foi possível registrar a entrada.',
                    'erro'
                );

            } finally {
                registrando = false;
                evento.disabled = false;

                botao.textContent = 'Confirmar entrada';

                atualizarBotao();
                codigo.focus();
            }
        });

        evento.addEventListener('change', function () {
            mensagem.classList.add('hidden');
            atualizarBotao();
            carregarPresencas();
        });

        atualizar.addEventListener('click', carregarPresencas);

        carregarEventos();
    });
})();
