(function () {
    var eventId = new URLSearchParams(window.location.search).get('id');
    var eventContainer = document.getElementById('event-content');
    var lotList = document.getElementById('ticket-lots');
    var message = document.getElementById('event-message');
    var sessionKey = 'eventMasterSession';
    var currentEvent;

    function node(tag, className, text) {
        var element = document.createElement(tag);
        if (className) element.className = className;
        if (text !== undefined) element.textContent = text;
        return element;
    }

    function showMessage(text, isError) {
        message.textContent = text;
        message.classList.remove('hidden', 'bg-success-container', 'text-on-success-container', 'bg-dark-error-container', 'text-dark-on-error-container');
        message.classList.add(isError ? 'bg-dark-error-container' : 'bg-success-container');
        message.classList.add(isError ? 'text-dark-on-error-container' : 'text-on-success-container');
    }

    function hideMessage() {
        message.classList.add('hidden');
        message.textContent = '';
    }

    function formatDate(value) {
        var date = new Date(value);
        return Number.isNaN(date.getTime()) ? 'Data indisponível' : date.toLocaleString('pt-BR');
    }

    function money(value) {
        return Number(value).toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
    }

    function readSession() {
        try {
            var session = JSON.parse(localStorage.getItem(sessionKey));
            return session && session.token && session.usuario ? session : null;
        } catch (error) {
            return null;
        }
    }

    function renderEvent(event) {
        document.title = 'Event Master — ' + event.nome;
        document.getElementById('event-title').textContent = event.nome;
        document.getElementById('event-dates').textContent = formatDate(event.dataInicio) + ' – ' + formatDate(event.dataFim);
        document.getElementById('event-category').textContent = 'Carregando categoria...';
        document.getElementById('event-place').textContent = 'Carregando local...';
        document.getElementById('event-description').textContent = event.descricao || 'Este evento não possui descrição cadastrada.';
        document.getElementById('event-capacity').textContent = 'Capacidade: ' + event.capacidade + ' participantes';
        document.getElementById('event-id').textContent = 'Evento #' + event.id;
        eventContainer.classList.remove('hidden');
    }

    function renderLots(lots) {
        lotList.replaceChildren();
        var selectable = lots.filter(function (lot) { return lot.disponivelParaVenda; });
        if (!selectable.length) {
            document.getElementById('register-event').disabled = true;
            lotList.appendChild(node('p', 'text-body-md text-dark-on-surface-variant', lots.length
                ? 'Não há lotes disponíveis para venda neste momento.'
                : 'Este evento ainda não possui lotes de ingresso.'));
            return;
        }

        selectable.forEach(function (lot) {
            var item = node('label', 'flex items-start gap-sm rounded-md border border-dark-outline-variant bg-dark-surface-container-high p-md');
            var radio = document.createElement('input');
            radio.type = 'radio';
            radio.name = 'loteIngressoId';
            radio.value = lot.id;
            radio.required = true;
            radio.disabled = Number(lot.preco) !== 0;
            radio.className = 'mt-xs accent-dark-primary';
            var details = node('span', 'flex flex-col gap-xs');
            details.appendChild(node('span', 'font-label text-label-md text-dark-on-surface', lot.nome + ' · ' + money(lot.preco)));
            details.appendChild(node('span', 'font-body text-body-sm text-dark-on-surface-variant', lot.quantidadeRestante + ' ingresso(s) restante(s) · vendas até ' + formatDate(lot.dataFim)));
            if (Number(lot.preco) !== 0) {
                details.appendChild(node('span', 'font-body text-body-sm text-dark-on-surface-variant', 'A API aceita inscrições somente em lotes gratuitos; pagamento não está disponível.'));
            }
            item.append(radio, details);
            lotList.appendChild(item);
        });

        var registerButton = document.getElementById('register-event');
        registerButton.disabled = !selectable.some(function (lot) { return Number(lot.preco) === 0; });
        if (registerButton.disabled) {
            lotList.appendChild(node('p', 'text-body-sm text-dark-on-surface-variant', 'Não há lote gratuito disponível para inscrição pela API atual.'));
        }
    }

    async function loadEventMetadata(event) {
        var program = document.getElementById('event-program');
        try {
            var responses = await Promise.all([
                fetch('/api/categoriasevento/' + encodeURIComponent(event.categoriaEventoId)),
                fetch('/api/locaisevento/' + encodeURIComponent(event.localEventoId))
            ]);
            if (!responses[0].ok) throw new Error(await responseMessage(responses[0]));
            if (!responses[1].ok) throw new Error(await responseMessage(responses[1]));
            var values = await Promise.all(responses.map(function (response) { return response.json(); }));
            var location = values[1];
            document.getElementById('event-category').textContent = 'Categoria: ' + values[0].nome;
            document.getElementById('event-place').textContent = location.nome + ' · ' + location.logradouro + ', ' + location.numero + ' · ' + location.bairro + ', ' + location.cidade + ' - ' + location.estado;
        } catch (error) {
            document.getElementById('event-category').textContent = 'Categoria/local indisponível: ' + (error.message || 'falha na API');
            document.getElementById('event-place').textContent = '';
        }

        try {
            var speakersResponse = await fetch('/api/eventopalestrantes');
            if (!speakersResponse.ok) throw new Error(await responseMessage(speakersResponse));
            var associations = await speakersResponse.json();
            var sessions = associations.filter(function (association) { return association.eventoId === event.id; });
            sessions.sort(function (left, right) { return new Date(left.dataInicio) - new Date(right.dataInicio); });
            if (!sessions.length) {
                program.replaceChildren(node('p', 'text-body-md text-dark-on-surface-variant', 'Não há programação ou palestrantes associados a este evento.'));
                return;
            }
            program.replaceChildren();
            sessions.forEach(function (session) {
                var item = node('article', 'rounded-md bg-dark-surface-container-high border border-dark-outline-variant p-md flex flex-col gap-xs');
                item.appendChild(node('span', 'font-mono text-mono-sm text-dark-secondary', formatDate(session.dataInicio) + ' – ' + formatDate(session.dataFim)));
                item.appendChild(node('span', 'font-label text-label-md text-dark-on-surface', session.nomePalestrante));
                item.appendChild(node('span', 'text-body-sm text-dark-on-surface-variant', session.temaApresentacao || 'Tema não informado.'));
                program.appendChild(item);
            });
        } catch (error) {
            program.replaceChildren(node('p', 'text-body-md text-dark-on-surface-variant', error.message || 'Não foi possível carregar a programação.'));
        }
    }

    async function loadEvent() {
        if (!eventId || !/^\d+$/.test(eventId)) {
            showMessage('Identificador de evento ausente ou inválido. Volte ao catálogo e escolha um evento.', true);
            return;
        }

        eventContainer.classList.add('hidden');
        lotList.replaceChildren(node('p', 'text-body-md text-dark-on-surface-variant', 'Carregando lotes...'));
        try {
            var responses = await Promise.all([
                fetch('/api/eventos/' + encodeURIComponent(eventId)),
                fetch('/api/lotesingresso/evento/' + encodeURIComponent(eventId))
            ]);
            if (!responses[0].ok) throw new Error(await responseMessage(responses[0]));
            if (!responses[1].ok) throw new Error(await responseMessage(responses[1]));
            currentEvent = await responses[0].json();
            var lots = await responses[1].json();
            renderEvent(currentEvent);
            renderLots(lots);
            await loadEventMetadata(currentEvent);
        } catch (error) {
            showMessage(error.message || 'Não foi possível carregar os dados do evento.', true);
            lotList.replaceChildren();
        }
    }

    async function responseMessage(response) {
        try {
            var body = await response.json();
            return body.mensagem || body.title || 'Não foi possível carregar os dados do evento.';
        } catch (error) {
            return 'Não foi possível carregar os dados do evento.';
        }
    }

    async function register(event) {
        event.preventDefault();
        hideMessage();
        var selected = document.querySelector('input[name="loteIngressoId"]:checked');
        if (!selected) {
            showMessage('Selecione um lote gratuito disponível.', true);
            return;
        }

        var session = readSession();
        if (!session) {
            var returnUrl = window.location.pathname + window.location.search;
            window.location.assign('/login?returnUrl=' + encodeURIComponent(returnUrl));
            return;
        }
        if (session.usuario.perfil !== 'Participante') {
            showMessage('A inscrição é exclusiva para participantes. Saia desta conta e entre com um perfil Participante.', true);
            return;
        }

        var button = document.getElementById('register-event');
        button.disabled = true;
        try {
            var response = await window.EventMaster.apiFetch('/api/inscricoes', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ eventoId: currentEvent.id, loteIngressoId: Number(selected.value) })
            });
            var registration = await response.json();
            var ticket = registration.ingresso;
            showMessage(ticket
                ? 'Inscrição confirmada. Ingresso #' + ticket.id + ' emitido. Acesse sua área para consultar o QR Code.'
                : 'Inscrição confirmada. Acesse sua área para consultar o ingresso.', false);
            var link = node('a', 'inline-flex items-center justify-center px-lg py-sm min-h-[44px] rounded-full bg-dark-primary-container text-white font-label text-label-lg', 'Ir para meus ingressos');
            link.href = '/participante#ingressos';
            lotList.appendChild(link);
        } catch (error) {
            showMessage(error.message || 'Não foi possível concluir a inscrição.', true);
            button.disabled = false;
        }
    }

    document.getElementById('registration-form').addEventListener('submit', register);
    loadEvent();
})();