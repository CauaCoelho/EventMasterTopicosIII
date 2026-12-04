(function () {
    var events = [];
    var speakers = [];
    var registrationRequest = 0;
    var checkingIn = false;

    function node(tag, className, text) {
        var element = document.createElement(tag);
        if (className) element.className = className;
        if (text !== undefined) element.textContent = text;
        return element;
    }

    function state(container, message) {
        container.replaceChildren(node('p', 'text-body-md text-dark-on-surface-variant', message));
    }

    function date(value) {
        var parsed = new Date(value);
        return Number.isNaN(parsed.getTime()) ? 'Data indisponível' : parsed.toLocaleString('pt-BR');
    }

    function localDateTime(value) {
        var parsed = new Date(value);
        if (Number.isNaN(parsed.getTime())) return '';
        return new Date(parsed.getTime() - parsed.getTimezoneOffset() * 60000).toISOString().slice(0, 16);
    }

    function showScheduleMessage(text, isError) {
        var message = document.getElementById('schedule-message');
        message.textContent = text || '';
        message.classList.toggle('text-dark-error', !!isError);
        message.classList.toggle('text-success', !isError && !!text);
    }

    function showCheckinMessage(text, isError) {
        var message = document.getElementById('checkin-message');
        message.textContent = text;
        message.classList.remove('hidden', 'bg-success-container', 'text-on-success-container', 'bg-dark-error-container', 'text-dark-on-error-container');
        message.classList.add(isError ? 'bg-dark-error-container' : 'bg-success-container');
        message.classList.add(isError ? 'text-dark-on-error-container' : 'text-on-success-container');
    }

    function draftEvent() {
        var id = Number(document.getElementById('schedule-event').value);
        return events.find(function (item) { return item.id === id && item.status === 1; });
    }

    function resetScheduleForm() {
        var form = document.getElementById('schedule-form');
        form.reset();
        form.elements.id.value = '';
        form.elements.palestranteId.disabled = !draftEvent() || speakers.length === 0;
        document.getElementById('schedule-save').textContent = 'Adicionar apresentação';
        document.getElementById('schedule-cancel').classList.add('hidden');
        var selected = draftEvent();
        if (selected) {
            form.elements.dataInicio.min = localDateTime(selected.dataInicio);
            form.elements.dataInicio.max = localDateTime(selected.dataFim);
            form.elements.dataFim.min = localDateTime(selected.dataInicio);
            form.elements.dataFim.max = localDateTime(selected.dataFim);
        }
    }

    async function loadEvents() {
        var container = document.getElementById('organizer-events');
        try {
            var responses = await Promise.all([
                window.EventMaster.apiFetch('/api/eventos/meus'),
                window.EventMaster.apiFetch('/api/categoriasevento'),
                window.EventMaster.apiFetch('/api/locaisevento')
            ]);
            var results = await Promise.all(responses.map(function (response) { return response.json(); }));
            events = results[0];
            var categories = new Map(results[1].map(function (item) { return [item.id, item.nome]; }));
            var locations = new Map(results[2].map(function (item) { return [item.id, item.nome + ' · ' + item.cidade + ', ' + item.estado]; }));
            var title = document.getElementById('meus-eventos-title');
            var eventSelect = document.getElementById('checkin-event');
            title.textContent = 'Meus eventos (' + events.length + ')';
            var previousEvent = eventSelect.value;
            eventSelect.replaceChildren(new Option(events.length ? 'Selecione um evento' : 'Nenhum evento disponível', ''));
            events.forEach(function (item) { eventSelect.appendChild(new Option(item.nome, item.id)); });
            if (events.length) {
                eventSelect.value = events.some(x => String(x.id) === previousEvent) ? previousEvent : String(events[0].id);
                await loadRegistrations(eventSelect.value);
            } else {
                await loadRegistrations('');
            }
            container.replaceChildren();
            if (!events.length) state(container, 'Ainda não há eventos associados à sua conta.');
            if (events.length) events.forEach(function (item) {
                var card = node('article', 'rounded-lg bg-dark-surface-container-low border border-dark-outline-variant shadow-xl shadow-black/30 p-lg flex flex-col gap-md');
                var details = node('div', 'flex flex-col gap-xs');
                var status = item.status === 2 ? 'Publicado' : item.status === 1 ? 'Rascunho' : item.status === 3 ? 'Cancelado' : 'Encerrado';
                details.appendChild(node('span', 'px-md py-xs rounded-full bg-info-container text-on-info-container font-label text-label-sm w-fit', status));
                details.appendChild(node('h3', 'font-headline text-title-lg text-dark-on-surface', item.nome));
                details.appendChild(node('p', 'font-body text-body-sm text-dark-on-surface-variant', date(item.dataInicio)));
                details.appendChild(node('p', 'font-body text-body-sm text-dark-on-surface-variant', (categories.get(item.categoriaEventoId) || 'Categoria não informada') + ' · ' + (locations.get(item.localEventoId) || 'Local não informado')));
                card.appendChild(details);
                container.appendChild(card);
            });
            var scheduleSelect = document.getElementById('schedule-event');
            var drafts = events.filter(function (item) { return item.status === 1; });
            scheduleSelect.replaceChildren(new Option(drafts.length ? 'Selecione um rascunho' : 'Nenhum rascunho disponível', ''));
            drafts.forEach(function (item) { scheduleSelect.appendChild(new Option(item.nome, item.id)); });
            if (drafts.length) scheduleSelect.value = String(drafts[0].id);
            updateScheduleAvailability();
        } catch (error) {
            state(container, error.message || 'Não foi possível carregar os eventos.');
            document.getElementById('checkin-event').replaceChildren(new Option('Não foi possível carregar eventos', ''));
            document.getElementById('schedule-event').replaceChildren(new Option('Não foi possível carregar rascunhos', ''));
        }
    }

    function updateScheduleAvailability() {
        var available = !!draftEvent() && speakers.length > 0;
        var form = document.getElementById('schedule-form');
        Array.prototype.forEach.call(form.elements, function (control) {
            if (control.type !== 'hidden') control.disabled = !available;
        });
        var cancel = document.getElementById('schedule-cancel');
        if (!available) {
            if (!draftEvent()) showScheduleMessage('Não há rascunhos disponíveis. A programação só pode ser alterada enquanto o evento estiver em rascunho.', false);
            else showScheduleMessage('Não há palestrantes cadastrados. Solicite ao administrador que cadastre palestrantes.', false);
            state(document.getElementById('schedule-presentations'), 'Selecione um rascunho para visualizar a programação.');
            cancel.classList.add('hidden');
            loadPresentations('');
            return;
        }
        showScheduleMessage('', false);
        document.getElementById('schedule-save').disabled = false;
        loadPresentations(document.getElementById('schedule-event').value);
        resetScheduleForm();
    }

    async function loadPresentations(eventId) {
        var container = document.getElementById('schedule-presentations');
        if (!eventId) {
            state(container, 'Selecione um rascunho para visualizar a programação.');
            return;
        }
        state(container, 'Carregando programação...');
        try {
            var response = await window.EventMaster.apiFetch('/api/eventopalestrantes');
            var all = await response.json();
            var presentations = all.filter(function (item) { return Number(item.eventoId) === Number(eventId); });
            container.replaceChildren();
            if (!presentations.length) {
                state(container, 'Ainda não há apresentações neste rascunho.');
                return;
            }
            presentations.forEach(function (presentation) {
                var card = node('article', 'rounded-md bg-dark-surface-container-high border border-dark-outline-variant p-md flex flex-col gap-xs');
                card.appendChild(node('h3', 'font-label text-label-md text-dark-on-surface', presentation.temaApresentacao));
                card.appendChild(node('p', 'text-body-sm text-dark-on-surface-variant', presentation.nomePalestrante));
                card.appendChild(node('p', 'text-body-sm text-dark-on-surface-variant', date(presentation.dataInicio) + ' – ' + date(presentation.dataFim)));
                var actions = node('div', 'flex flex-wrap gap-sm pt-xs');
                var edit = node('button', 'px-md py-xs rounded-full border border-dark-outline', 'Editar');
                edit.type = 'button';
                edit.addEventListener('click', function () { editPresentation(presentation); });
                var remove = node('button', 'px-md py-xs rounded-full border border-dark-outline', 'Remover');
                remove.type = 'button';
                remove.addEventListener('click', function () { deletePresentation(presentation); });
                actions.appendChild(edit);
                actions.appendChild(remove);
                card.appendChild(actions);
                container.appendChild(card);
            });
        } catch (error) {
            state(container, error.message || 'Não foi possível carregar a programação.');
        }
    }

    function editPresentation(presentation) {
        var form = document.getElementById('schedule-form');
        form.elements.id.value = presentation.id;
        form.elements.palestranteId.value = String(presentation.palestranteId);
        form.elements.palestranteId.disabled = true;
        form.elements.temaApresentacao.value = presentation.temaApresentacao;
        form.elements.dataInicio.value = localDateTime(presentation.dataInicio);
        form.elements.dataFim.value = localDateTime(presentation.dataFim);
        document.getElementById('schedule-save').textContent = 'Salvar alterações';
        document.getElementById('schedule-cancel').classList.remove('hidden');
        form.scrollIntoView({ behavior: 'smooth', block: 'center' });
    }

    async function savePresentation(event) {
        event.preventDefault();
        var form = event.currentTarget;
        var selectedEvent = draftEvent();
        if (!selectedEvent) {
            showScheduleMessage('Selecione um evento em rascunho.', true);
            return;
        }
        if (!form.reportValidity()) return;
        var id = form.elements.id.value;
        var payload = {
            temaApresentacao: form.elements.temaApresentacao.value.trim(),
            dataInicio: form.elements.dataInicio.value,
            dataFim: form.elements.dataFim.value
        };
        if (!id) {
            payload.eventoId = selectedEvent.id;
            payload.palestranteId = Number(form.elements.palestranteId.value);
        }
        var button = document.getElementById('schedule-save');
        button.disabled = true;
        showScheduleMessage('Salvando apresentação...', false);
        try {
            await window.EventMaster.apiFetch(id ? '/api/eventopalestrantes/' + encodeURIComponent(id) : '/api/eventopalestrantes', {
                method: id ? 'PUT' : 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });
            resetScheduleForm();
            showScheduleMessage('Apresentação salva.', false);
            await loadPresentations(selectedEvent.id);
        } catch (error) {
            showScheduleMessage(error.message || 'Não foi possível salvar a apresentação.', true);
        } finally {
            button.disabled = false;
        }
    }

    async function deletePresentation(presentation) {
        if (!window.confirm('Remover a apresentação “' + presentation.temaApresentacao + '”?')) return;
        try {
            await window.EventMaster.apiFetch('/api/eventopalestrantes/' + encodeURIComponent(presentation.id), { method: 'DELETE' });
            showScheduleMessage('Apresentação removida.', false);
            await loadPresentations(presentation.eventoId);
        } catch (error) {
            showScheduleMessage(error.message || 'Não foi possível remover a apresentação.', true);
        }
    }

    async function loadSpeakers() {
        var list = document.getElementById('organizer-speakers');
        var select = document.querySelector('#schedule-form [name="palestranteId"]');
        try {
            var response = await window.EventMaster.apiFetch('/api/palestrantes');
            speakers = await response.json();
            select.replaceChildren(new Option(speakers.length ? 'Selecione um palestrante' : 'Nenhum palestrante cadastrado', ''));
            speakers.forEach(function (speaker) { select.appendChild(new Option(speaker.nome + ' · ' + (speaker.especialidade || speaker.email), speaker.id)); });
            if (!speakers.length) {
                list.replaceChildren(node('li', 'text-body-sm text-dark-on-surface-variant', 'Nenhum palestrante cadastrado. Solicite ao administrador um cadastro.'));
            } else {
                list.replaceChildren();
                speakers.forEach(function (speaker) {
                    var item = node('li', 'p-sm rounded-md bg-dark-surface-container-high flex flex-col gap-xs');
                    item.appendChild(node('span', 'font-label text-label-md text-dark-on-surface', speaker.nome));
                    item.appendChild(node('span', 'font-body text-body-sm text-dark-on-surface-variant', speaker.especialidade || speaker.email));
                    list.appendChild(item);
                });
            }
        } catch (error) {
            list.replaceChildren(node('li', 'text-body-sm text-dark-on-surface-variant', error.message || 'Não foi possível carregar os palestrantes.'));
            select.replaceChildren(new Option('Não foi possível carregar palestrantes', ''));
        }
        updateScheduleAvailability();
    }

    async function loadRegistrations(eventId) {
        var request = ++registrationRequest;
        var container = document.getElementById('organizer-registrations');
        container.replaceChildren(node('p', 'text-body-md text-dark-on-surface-variant', 'Carregando participantes...'));
        if (!eventId) {
            container.replaceChildren(node('p', 'text-body-md text-dark-on-surface-variant', 'Selecione um evento para consultar participantes.'));
            return;
        }
        try {
            var response = await window.EventMaster.apiFetch('/api/inscricoes/evento/' + encodeURIComponent(eventId));
            var registrations = await response.json();
            if (request !== registrationRequest) return;
            if (!registrations.length) {
                container.replaceChildren(node('p', 'text-body-md text-dark-on-surface-variant', 'Nenhuma inscrição encontrada para este evento.'));
                return;
            }
            container.replaceChildren();
            registrations.forEach(function (registration) {
                var ticket = registration.ingresso;
                var card = node('article', 'rounded-md bg-dark-surface-container-high border border-dark-outline-variant p-md flex flex-col gap-xs');
                card.appendChild(node('span', 'font-label text-label-md text-dark-on-surface', registration.nomeParticipante));
                card.appendChild(node('span', 'font-body text-body-sm text-dark-on-surface-variant', registration.nomeLote + ' · Ingresso ' + (ticket ? '#' + ticket.id : 'não emitido')));
                card.appendChild(node('span', 'font-body text-body-sm ' + (ticket && ticket.checkInRealizado ? 'text-success' : 'text-dark-on-surface-variant'), registration.status === 2 ? 'Inscrição cancelada' : ticket && ticket.checkInRealizado ? 'Check-in realizado' : 'Aguardando check-in'));
                container.appendChild(card);
            });
        } catch (error) {
            if (request === registrationRequest) container.replaceChildren(node('p', 'text-body-md text-dark-on-surface-variant', error.message || 'Não foi possível carregar as inscrições.'));
        }
    }

    async function registerCheckin(event) {
        event.preventDefault();
        if (checkingIn) return;
        var form = event.currentTarget;
        if (!form.reportValidity()) return;
        var eventId = document.getElementById('checkin-event').value;
        if (!eventId) {
            showCheckinMessage('Selecione o evento antes de registrar a entrada.', true);
            return;
        }
        var button = document.getElementById('checkin-submit');
        var select = document.getElementById('checkin-event');
        checkingIn = true;
        select.disabled = true;
        button.disabled = true;
        try {
            var response = await window.EventMaster.apiFetch('/api/checkin', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ eventoId: Number(eventId), codigo: document.getElementById('checkin-code').value.trim() })
            });
            var result = await response.json();
            showCheckinMessage(result.mensagem || 'Check-in registrado com sucesso.', false);
            document.getElementById('checkin-code').value = '';
            await loadRegistrations(eventId);
        } catch (error) {
            showCheckinMessage(error.message || 'Não foi possível registrar o check-in.', true);
        } finally {
            checkingIn = false;
            select.disabled = false;
            button.disabled = false;
        }
    }

    window.refreshOrganizerEvents = loadEvents;
    document.addEventListener('DOMContentLoaded', function () {
        var eventSelect = document.getElementById('checkin-event');
        eventSelect.addEventListener('change', function () { loadRegistrations(eventSelect.value); });
        document.getElementById('checkin-form').addEventListener('submit', registerCheckin);
        document.getElementById('schedule-event').addEventListener('change', function () {
            resetScheduleForm();
            updateScheduleAvailability();
        });
        document.getElementById('schedule-form').addEventListener('submit', savePresentation);
        document.getElementById('schedule-cancel').addEventListener('click', function () {
            resetScheduleForm();
            showScheduleMessage('', false);
        });
        loadEvents();
        loadSpeakers();
    });
})();