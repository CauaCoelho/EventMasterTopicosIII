(function () {
    var eventData = { categories: [], locations: [], organizers: [] };

    function node(tag, className, text) {
        var element = document.createElement(tag);
        if (className) element.className = className;
        if (text !== undefined) element.textContent = text;
        return element;
    }

    function updateCount(key, value) {
        var target = document.querySelector('[data-count="' + key + '"]');
        if (target) target.textContent = value;
    }

    function errorState(container, error) {
        container.replaceChildren(node('p', 'col-span-2 p-lg text-body-md text-dark-on-surface-variant', error.message || 'Não foi possível carregar os dados.'));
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

    function setMessage(element, message, isError) {
        element.textContent = message || '';
        element.classList.toggle('text-dark-error', !!isError);
        element.classList.toggle('text-success', !isError && !!message);
    }

    function fillSelect(select, items, placeholder, label) {
        select.replaceChildren(new Option(placeholder, ''));
        items.forEach(function (item) { select.appendChild(new Option(label(item), item.id)); });
    }

    function openEventForm(event) {
        var form = document.getElementById('admin-event-form');
        var dialog = document.getElementById('admin-event-dialog');
        form.reset();
        form.elements.id.value = event ? event.id : '';
        form.elements.nome.value = event ? event.nome : '';
        form.elements.descricao.value = event ? event.descricao : '';
        form.elements.dataInicio.value = event ? localDateTime(event.dataInicio) : '';
        form.elements.dataFim.value = event ? localDateTime(event.dataFim) : '';
        form.elements.capacidade.value = event ? event.capacidade : '';
        fillSelect(form.elements.organizadorId, eventData.organizers, 'Selecione um organizador', function (item) { return item.nome + ' · ' + item.email; });
        fillSelect(form.elements.localEventoId, eventData.locations, 'Selecione um local', function (item) { return item.nome + ' · ' + item.cidade; });
        fillSelect(form.elements.categoriaEventoId, eventData.categories, 'Selecione uma categoria', function (item) { return item.nome; });
        if (event) {
            form.elements.organizadorId.value = String(event.organizadorId);
            form.elements.localEventoId.value = String(event.localEventoId);
            form.elements.categoriaEventoId.value = String(event.categoriaEventoId);
        }
        document.getElementById('admin-event-form-title').textContent = event ? 'Editar evento' : 'Novo evento';
        setMessage(document.getElementById('admin-event-form-message'), '', false);
        dialog.showModal();
    }

    async function saveEvent(event) {
        event.preventDefault();
        var form = event.currentTarget;
        if (!form.reportValidity()) return;
        var id = form.elements.id.value;
        var payload = {
            nome: form.elements.nome.value.trim(),
            descricao: form.elements.descricao.value.trim(),
            dataInicio: form.elements.dataInicio.value,
            dataFim: form.elements.dataFim.value,
            capacidade: Number(form.elements.capacidade.value),
            organizadorId: Number(form.elements.organizadorId.value),
            localEventoId: Number(form.elements.localEventoId.value),
            categoriaEventoId: Number(form.elements.categoriaEventoId.value)
        };
        var button = form.querySelector('[type="submit"]');
        button.disabled = true;
        setMessage(document.getElementById('admin-event-form-message'), 'Salvando evento...', false);
        try {
            await window.EventMaster.apiFetch(id ? '/api/eventos/' + encodeURIComponent(id) : '/api/eventos', {
                method: id ? 'PUT' : 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });
            document.getElementById('admin-event-dialog').close();
            await loadEvents();
        } catch (error) {
            setMessage(document.getElementById('admin-event-form-message'), error.message || 'Não foi possível salvar o evento.', true);
        } finally {
            button.disabled = false;
        }
    }

    async function loadEvents() {
        var tableBody = document.getElementById('admin-event-rows');
        tableBody.replaceChildren(node('tr', '', ''));
        tableBody.firstChild.appendChild(node('td', 'px-lg py-md text-dark-on-surface-variant', 'Carregando eventos...'));
        tableBody.firstChild.firstChild.colSpan = 6;
        try {
            var responses = await Promise.all([
                window.EventMaster.apiFetch('/api/eventos/meus'),
                window.EventMaster.apiFetch('/api/categoriasevento'),
                window.EventMaster.apiFetch('/api/locaisevento'),
                window.EventMaster.apiFetch('/api/organizadores')
            ]);
            var values = await Promise.all(responses.map(function (response) { return response.json(); }));
            var events = values[0];
            eventData.categories = values[1];
            eventData.locations = values[2];
            eventData.organizers = values[3];
            var categories = new Map(eventData.categories.map(function (item) { return [item.id, item.nome]; }));
            var locations = new Map(eventData.locations.map(function (item) { return [item.id, item.nome + ' · ' + item.cidade + ', ' + item.estado]; }));
            updateCount('eventos', events.length);
            tableBody.replaceChildren();
            if (!events.length) {
                var emptyRow = node('tr');
                var emptyCell = node('td', 'px-lg py-md text-dark-on-surface-variant', 'Nenhum evento cadastrado. Use “Novo evento” para criar um rascunho.');
                emptyCell.colSpan = 6;
                emptyRow.appendChild(emptyCell);
                tableBody.appendChild(emptyRow);
                return;
            }
            events.forEach(function (item) {
                var row = node('tr', 'border-b border-dark-outline-variant');
                var nameCell = node('td', 'px-lg py-md');
                nameCell.appendChild(node('span', 'font-label text-label-lg text-dark-on-surface', item.nome));
                nameCell.appendChild(node('span', 'block font-mono text-mono-sm text-dark-on-surface-variant', date(item.dataInicio)));
                row.appendChild(nameCell);
                row.appendChild(node('td', 'px-lg py-md text-dark-primary', categories.get(item.categoriaEventoId) || 'Categoria não informada'));
                row.appendChild(node('td', 'px-lg py-md text-dark-on-surface-variant', locations.get(item.localEventoId) || 'Local não informado'));
                row.appendChild(node('td', 'px-lg py-md text-dark-on-surface-variant', item.status === 1 ? 'Rascunho' : item.status === 2 ? 'Publicado' : item.status === 3 ? 'Cancelado' : 'Encerrado'));
                row.appendChild(node('td', 'px-lg py-md text-right text-dark-on-surface-variant', 'ID ' + item.id));
                var actions = node('td', 'px-lg py-md');
                var lots = node('button', 'mr-sm px-md py-xs rounded-full border border-dark-outline', 'Lotes');
                lots.onclick = function () { window.openAdminLots(item.id); }; actions.appendChild(lots);
                if (item.status === 2 && new Date(item.dataInicio) > new Date()) {
                    var cancel = node('button', 'mr-sm px-md py-xs rounded-full border border-dark-outline', 'Cancelar');
                    cancel.onclick = async function () { if (!confirm('Cancelar evento preservando o histórico?')) return; try { await window.EventMaster.apiFetch('/api/eventos/' + item.id + '/cancelar', { method: 'PATCH' }); await loadEvents(); } catch (e) { alert(e.message); } }; actions.appendChild(cancel);
                }
                if (item.status === 2 && new Date(item.dataFim) <= new Date()) {
                    var finish = node('button', 'mr-sm px-md py-xs rounded-full border border-dark-outline', 'Encerrar');
                    finish.onclick = async function () { if (!confirm('Encerrar evento e preservar histórico?')) return; try { await window.EventMaster.apiFetch('/api/eventos/' + item.id + '/encerrar', { method: 'PATCH' }); await loadEvents(); } catch (e) { alert(e.message); } }; actions.appendChild(finish);
                }
                if (item.status === 1) {
                    var edit = node('button', 'mr-sm mb-xs px-md py-xs rounded-full border border-dark-outline text-sm', 'Editar');
                    edit.type = 'button';
                    edit.addEventListener('click', function () { openEventForm(item); });
                    actions.appendChild(edit);
                    var publish = node('button', 'mr-sm mb-xs px-md py-xs rounded-full bg-dark-primary-container text-white text-sm', 'Publicar');
                    publish.type = 'button';
                    publish.addEventListener('click', function () { publishEvent(item); });
                    actions.appendChild(publish);
                }
                var startsAt = new Date(item.dataInicio).getTime();
                var endedAt = new Date(item.dataFim).getTime();
                if (item.status === 1 ||
                    (Number.isFinite(startsAt) && startsAt > Date.now()) ||
                    (Number.isFinite(endedAt) && endedAt <= Date.now())) {
                    var remove = node('button', 'mb-xs px-md py-xs rounded-full border border-dark-outline text-sm', 'Excluir');
                    remove.type = 'button';
                    remove.addEventListener('click', function () { deleteEvent(item); });
                    actions.appendChild(remove);
                }
                row.appendChild(actions);
                tableBody.appendChild(row);
            });
        } catch (error) {
            var row = node('tr');
            var cell = node('td', 'px-lg py-md text-dark-on-surface-variant', error.message || 'Não foi possível carregar os eventos.');
            cell.colSpan = 6;
            row.appendChild(cell);
            tableBody.replaceChildren(row);
        }
    }

    async function publishEvent(item) {
        if (!window.confirm('Publicar “' + item.nome + '”? O evento precisa ter ao menos um lote ativo e válido.')) return;
        try {
            await window.EventMaster.apiFetch('/api/eventos/' + encodeURIComponent(item.id) + '/publicar', { method: 'PATCH' });
            await loadEvents();
        } catch (error) {
            window.alert(error.message || 'Não foi possível publicar o evento.');
        }
    }

    async function deleteEvent(item) {
        var message = 'Excluir o evento “' + item.nome + '”? Somente eventos sem histórico podem ser excluídos. As configurações sem vínculos serão removidas.';
        if (!window.confirm(message)) return;
        try {
            await window.EventMaster.apiFetch('/api/eventos/' + encodeURIComponent(item.id), { method: 'DELETE' });
            await loadEvents();
        } catch (error) {
            window.alert(error.message || 'Não foi possível excluir o evento.');
        }
    }

    function openSpeakerForm(speaker) {
        var form = document.getElementById('admin-speaker-form');
        form.reset();
        form.elements.id.value = speaker ? speaker.id : '';
        form.elements.nome.value = speaker ? speaker.nome : '';
        form.elements.email.value = speaker ? speaker.email : '';
        form.elements.especialidade.value = speaker ? speaker.especialidade : '';
        document.getElementById('admin-speaker-form-title').textContent = speaker ? 'Editar palestrante' : 'Cadastrar palestrante';
        setMessage(document.getElementById('admin-speaker-form-message'), '', false);
        document.getElementById('admin-speaker-dialog').showModal();
    }

    async function saveSpeaker(event) {
        event.preventDefault();
        var form = event.currentTarget;
        if (!form.reportValidity()) return;
        var id = form.elements.id.value;
        var payload = { nome: form.elements.nome.value.trim(), email: form.elements.email.value.trim(), especialidade: form.elements.especialidade.value.trim() };
        var button = form.querySelector('[type="submit"]');
        button.disabled = true;
        setMessage(document.getElementById('admin-speaker-form-message'), 'Salvando palestrante...', false);
        try {
            await window.EventMaster.apiFetch(id ? '/api/palestrantes/' + encodeURIComponent(id) : '/api/palestrantes', {
                method: id ? 'PUT' : 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });
            document.getElementById('admin-speaker-dialog').close();
            await loadSpeakers();
        } catch (error) {
            setMessage(document.getElementById('admin-speaker-form-message'), error.message || 'Não foi possível salvar o palestrante.', true);
        } finally {
            button.disabled = false;
        }
    }

    async function deleteSpeaker(speaker) {
        if (!window.confirm('Excluir o cadastro de “' + speaker.nome + '”?')) return;
        try {
            await window.EventMaster.apiFetch('/api/palestrantes/' + encodeURIComponent(speaker.id), { method: 'DELETE' });
            await loadSpeakers();
        } catch (error) {
            window.alert(error.message || 'Não foi possível excluir o palestrante.');
        }
    }

    async function loadSpeakers() {
        var panel = document.getElementById('a-panel-palestrantes');
        panel.replaceChildren(node('p', 'col-span-2 p-lg text-body-md text-dark-on-surface-variant', 'Carregando palestrantes...'));
        try {
            var response = await window.EventMaster.apiFetch('/api/palestrantes');
            var speakers = await response.json();
            updateCount('palestrantes', speakers.length);
            panel.replaceChildren();
            var add = node('button', 'col-span-2 justify-self-start px-lg py-sm min-h-[44px] rounded-full bg-dark-primary-container text-white font-label', 'Cadastrar palestrante');
            add.type = 'button';
            add.addEventListener('click', function () { openSpeakerForm(null); });
            panel.appendChild(add);
            if (!speakers.length) {
                panel.appendChild(node('p', 'col-span-2 p-lg text-body-md text-dark-on-surface-variant', 'Nenhum palestrante cadastrado.'));
                return;
            }
            speakers.forEach(function (speaker) {
                var article = node('article', 'rounded-lg bg-dark-surface-container-low border border-dark-outline-variant p-lg flex flex-col gap-xs');
                article.appendChild(node('h2', 'font-headline text-title-md text-dark-on-surface', speaker.nome));
                article.appendChild(node('p', 'font-body text-body-sm text-dark-on-surface-variant', speaker.email));
                article.appendChild(node('p', 'font-body text-body-sm text-dark-on-surface-variant', speaker.especialidade));
                var actions = node('div', 'flex flex-wrap gap-sm pt-xs');
                var edit = node('button', 'px-md py-xs rounded-full border border-dark-outline', 'Editar');
                edit.type = 'button';
                edit.addEventListener('click', function () { openSpeakerForm(speaker); });
                var remove = node('button', 'px-md py-xs rounded-full border border-dark-outline', 'Excluir');
                remove.type = 'button';
                remove.addEventListener('click', function () { deleteSpeaker(speaker); });
                actions.appendChild(edit);
                actions.appendChild(remove);
                article.appendChild(actions);
                panel.appendChild(article);
            });
        } catch (error) {
            errorState(panel, error);
        }
    }

    async function loadCollection(endpoint, panelId, countKey, mapItem) {
        var panel = document.getElementById(panelId);
        panel.replaceChildren(node('p', 'p-lg text-body-md text-dark-on-surface-variant', 'Carregando...'));
        try {
            var response = await window.EventMaster.apiFetch(endpoint);
            var values = await response.json();
            updateCount(countKey, values.length);
            panel.replaceChildren();
            var fields = countKey === 'categorias' ? [['nome', 'Nome', 'text', 80], ['descricao', 'Descrição', 'text', 500]] : [['nome', 'Nome', 'text', 120], ['email', 'E-mail', 'email', 150], ['telefone', 'Telefone', 'tel', 20]];
            function openRecord(item) {
                var dialog = node('dialog', 'w-[min(94vw,600px)] rounded-xl bg-dark-surface-container-low text-dark-on-surface p-lg');
                var form = node('form', 'flex flex-col gap-md'); dialog.appendChild(form);
                form.appendChild(node('h2', 'text-title-lg', item ? 'Editar registro' : 'Novo registro'));
                fields.concat(!item && countKey === 'organizadores' ? [['senha', 'Senha inicial (opcional; mínimo 8 caracteres)', 'password', 100]] : []).forEach(function (f) {
                    var label = node('label', 'flex flex-col gap-xs', f[1]); var input = node('input', 'rounded-md bg-dark-surface-container-high border border-dark-outline p-sm'); input.name = f[0]; input.type = f[2]; input.maxLength = f[3]; input.required = ['nome', 'email', 'telefone'].includes(f[0]); if (f[0] === 'nome') input.minLength = 3; if (f[0] === 'senha') input.minLength = 8; input.value = item?.[f[0]] || ''; label.appendChild(input); form.appendChild(label);
                });
                var msg = node('p', 'text-dark-error'); form.appendChild(msg);
                var save = node('button', 'rounded-full border p-sm', 'Salvar'); save.type = 'submit'; form.appendChild(save);
                var close = node('button', 'rounded-full border p-sm', 'Fechar'); close.type = 'button'; close.onclick = () => dialog.close(); form.appendChild(close);
                dialog.addEventListener('close', () => dialog.remove()); document.body.appendChild(dialog); dialog.showModal();
                form.onsubmit = async function (e) { e.preventDefault(); save.disabled = true; try { var data = Object.fromEntries(new FormData(form)); if (data.senha === '') delete data.senha; await window.EventMaster.apiFetch(endpoint + (item ? '/' + item.id : ''), { method: item ? 'PUT' : 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(data) }); dialog.close(); await loadCollection(endpoint, panelId, countKey, mapItem); await loadEvents(); } catch (err) { msg.textContent = err.message; } finally { save.disabled = false; } };
            }
            var add = node('button', 'col-span-2 justify-self-start rounded-full border px-lg py-sm', 'Cadastrar'); add.onclick = () => openRecord(null); panel.appendChild(add);
            if (!values.length) panel.appendChild(node('p', 'p-lg', 'Nenhum registro cadastrado.'));
            values.forEach(function (value) {
                var article = node('article', 'rounded-lg bg-dark-surface-container-low border border-dark-outline-variant p-lg flex flex-col gap-xs');
                article.appendChild(node('h2', 'font-headline text-title-md text-dark-on-surface', mapItem.title(value)));
                article.appendChild(node('p', 'font-body text-body-sm text-dark-on-surface-variant', mapItem.detail(value)));
                var edit = node('button', 'rounded-full border p-sm', 'Editar'); edit.onclick = () => openRecord(value); article.appendChild(edit);
                var del = node('button', 'rounded-full border p-sm', 'Excluir'); del.onclick = async () => { if (!confirm('Excluir ' + value.nome + '?')) return; del.disabled = true; try { await window.EventMaster.apiFetch(endpoint + '/' + value.id, { method: 'DELETE' }); await loadCollection(endpoint, panelId, countKey, mapItem); await loadEvents(); } catch (e) { alert(e.message); } finally { del.disabled = false; } }; article.appendChild(del);
                panel.appendChild(article);
            });
        } catch (error) {
            errorState(panel, error);
        }
    }

    async function lookupCep(event) {
        event.preventDefault();
        var input = document.getElementById('cep-input');
        var result = document.getElementById('cep-result');
        var button = document.getElementById('cep-submit');
        if (!input.reportValidity()) return;
        var cep = input.value.replace(/\D/g, '');
        button.disabled = true;
        result.textContent = 'Consultando CEP...';
        try {
            var response = await window.EventMaster.apiFetch('/api/cep/' + encodeURIComponent(cep));
            var address = await response.json();
            result.replaceChildren();
            result.appendChild(node('p', 'font-label text-label-md text-dark-on-surface', address.logradouro + (address.complemento ? ', ' + address.complemento : '')));
            result.appendChild(node('p', 'text-body-sm text-dark-on-surface-variant', [address.bairro, address.cidade, address.estado, address.cep].filter(Boolean).join(' · ')));
            result.appendChild(node('p', 'text-body-sm text-dark-on-surface-variant', 'Fonte: ' + address.fonte));
        } catch (error) {
            result.textContent = error.message || 'Não foi possível consultar o CEP.';
        } finally {
            button.disabled = false;
        }
    }

    document.addEventListener('DOMContentLoaded', function () {
        var cepForm = document.getElementById('cep-form');
        if (cepForm) cepForm.addEventListener('submit', lookupCep);
        document.getElementById('admin-new-event').addEventListener('click', function () { openEventForm(null); });
        document.getElementById('admin-event-form').addEventListener('submit', saveEvent);
        document.getElementById('admin-speaker-form').addEventListener('submit', saveSpeaker);
        document.querySelectorAll('[data-close-dialog]').forEach(function (button) {
            button.addEventListener('click', function () { document.getElementById(button.dataset.closeDialog).close(); });
        });
        loadEvents();
        loadCollection('/api/categoriasevento', 'a-panel-categorias', 'categorias', {
            title: function (item) { return item.nome; },
            detail: function (item) { return item.descricao || 'Sem descrição.'; }
        });
        loadCollection('/api/organizadores', 'a-panel-organizadores', 'organizadores', {
            title: function (item) { return item.nome; },
            detail: function (item) { return item.email; }
        });
        loadSpeakers();
    });
})();