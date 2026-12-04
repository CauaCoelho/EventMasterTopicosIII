(function () {
    var certificatesByEvent = new Map();

    function node(tag, className, text) {
        var element = document.createElement(tag);
        if (className) element.className = className;
        if (text !== undefined) element.textContent = text;
        return element;
    }

    function formatDate(value) {
        var date = new Date(value);
        return Number.isNaN(date.getTime()) ? 'Data indisponível' : date.toLocaleString('pt-BR');
    }

    function state(container, message) {
        container.replaceChildren(node('p', 'col-span-2 text-body-md text-dark-on-surface-variant', message));
    }

    function showError(container, error) {
        state(container, error.message || 'Não foi possível carregar os dados.');
    }

    async function loadTickets() {
        var container = document.getElementById('p-panel-ingressos');
        var count = document.getElementById('p-tab-ingressos');
        state(container, 'Carregando seus ingressos...');
        try {
            var response = await window.EventMaster.apiFetch('/api/ingressos/meus');
            var tickets = await response.json();
            count.querySelector('[data-count]').textContent = tickets.length;
            if (!tickets.length) return state(container, 'Você ainda não possui ingressos.');

            container.replaceChildren();
            tickets.forEach(function (ticket) {
                var card = node('article', 'rounded-lg bg-dark-surface-container-low border border-dark-outline-variant shadow-xl shadow-black/35 p-lg flex flex-col justify-between gap-md');
                var details = node('div', 'flex flex-col gap-sm');
                var ticketStatus = ticket.checkInRealizado ? 'Check-in realizado' : ticket.status === 1 ? (new Date(ticket.dataFimEvento) < new Date() ? 'Evento finalizado — ingresso não utilizado' : 'Válido') : ticket.status === 2 ? 'Utilizado' : 'Cancelado';
                details.appendChild(node('span', 'px-md py-xs rounded-full bg-info-container text-on-info-container font-label text-label-md', ticketStatus));
                details.appendChild(node('h2', 'font-headline text-title-lg text-dark-on-surface', ticket.nomeEvento));
                details.appendChild(node('p', 'font-body text-body-md text-dark-on-surface-variant', formatDate(ticket.dataInicioEvento)));
                details.appendChild(node('p', 'font-mono text-mono-sm text-dark-on-surface-variant', 'Ingresso #' + ticket.id));

                if (ticket.codigo && ticket.status === 1 && !ticket.checkInRealizado && new Date(ticket.dataFimEvento) >= new Date()) {
                    details.appendChild(node('p', 'font-label text-label-md', 'Código do ingresso'));
                    var code = node('p', 'font-mono text-mono-sm break-all select-all', ticket.codigo);
                    details.appendChild(code);
                    var copy = node('button', 'text-dark-primary underline self-start', 'Copiar código');
                    copy.type = 'button';
                    copy.addEventListener('click', async function () {
                        try {
                            await navigator.clipboard.writeText(ticket.codigo);
                            copy.textContent = 'Código copiado!';
                        } catch (error) {
                            copy.textContent = 'Selecione e copie o código acima.';
                        }
                    });
                    details.appendChild(copy);
                }
                var footer = node('footer', 'flex flex-wrap items-center gap-sm pt-md border-t border-dark-outline-variant');
                var qrButton = node('button', 'inline-flex items-center gap-xs px-md py-sm min-h-[40px] rounded-full bg-dark-primary-container text-white border border-dark-primary/50 font-label text-label-md shadow-lg shadow-black/45', 'Baixar QR code');
                qrButton.type = 'button';
                qrButton.disabled = ticket.checkInRealizado || ticket.status !== 1 || new Date(ticket.dataFimEvento) < new Date();
                qrButton.addEventListener('click', async function () {
                    qrButton.disabled = true;
                    try {
                        var qrResponse = await window.EventMaster.apiFetch('/api/ingressos/' + ticket.id + '/qrcode');
                        var objectUrl = URL.createObjectURL(await qrResponse.blob());
                        var link = node('a');
                        link.href = objectUrl;
                        link.download = 'ingresso-' + ticket.id + '.png';
                        link.click();
                        window.setTimeout(function () { URL.revokeObjectURL(objectUrl); }, 1000);
                    } catch (error) {
                        window.alert(error.message);
                    } finally {
                        qrButton.disabled = ticket.checkInRealizado || ticket.status !== 1 || new Date(ticket.dataFimEvento) < new Date();
                    }
                });
                footer.appendChild(qrButton);
                if (ticket.checkInRealizado) {
                    var certificate = certificatesByEvent.get(ticket.eventoId);
                    if (certificate) {
                        var certificateLink = node('a', 'inline-flex items-center gap-xs px-md py-sm min-h-[40px] rounded-full border border-dark-outline-variant text-dark-on-surface font-label text-label-md', 'Ver certificado');
                        certificateLink.href = '#certificados';
                        certificateLink.addEventListener('click', function () {
                            if (typeof window.switchPartTab === 'function') window.switchPartTab('certificados');
                        });
                        footer.appendChild(certificateLink);
                    } else {
                        var certificateButton = node('button', 'inline-flex items-center gap-xs px-md py-sm min-h-[40px] rounded-full border border-dark-outline-variant text-dark-on-surface font-label text-label-md', 'Emitir certificado');
                        certificateButton.type = 'button';
                        certificateButton.addEventListener('click', async function () {
                            certificateButton.disabled = true;
                            try {
                                await window.EventMaster.apiFetch('/api/certificados', {
                                    method: 'POST',
                                    headers: { 'Content-Type': 'application/json' },
                                    body: JSON.stringify({ eventoId: ticket.eventoId })
                                });
                                await loadCertificates();
                                await loadTickets();
                            } catch (error) {
                                window.alert(error.message || 'Não foi possível emitir o certificado.');
                                certificateButton.disabled = false;
                            }
                        });
                        footer.appendChild(certificateButton);
                    }
                }
                card.append(details, footer);
                container.appendChild(card);
            });
        } catch (error) {
            showError(container, error);
        }
    }

    async function loadCertificates() {
        var container = document.getElementById('p-panel-certificados');
        var count = document.getElementById('p-tab-certificados');
        state(container, 'Carregando seus certificados...');
        try {
            var response = await window.EventMaster.apiFetch('/api/certificados/meus');
            var certificates = await response.json();
            certificatesByEvent = new Map(certificates.map(function (certificate) { return [certificate.eventoId, certificate]; }));
            count.querySelector('[data-count]').textContent = certificates.length;
            if (!certificates.length) return state(container, 'Você ainda não possui certificados.');

            container.replaceChildren();
            certificates.forEach(function (certificate) {
                var card = node('article', 'rounded-lg bg-dark-surface-container-low border border-dark-outline-variant p-lg flex flex-col gap-sm');
                card.appendChild(node('span', 'px-sm py-xs rounded-full bg-success-container text-on-success-container font-label text-label-md w-fit', 'Emitido em ' + formatDate(certificate.dataEmissao)));
                card.appendChild(node('h2', 'font-headline text-title-lg text-dark-on-surface', certificate.titulo));
                card.appendChild(node('p', 'font-body text-body-md text-dark-on-surface-variant', certificate.nomeEvento + ' · Participante: ' + certificate.nomeParticipante));
                card.appendChild(node('p', 'font-mono text-mono-sm text-dark-on-surface-variant break-all', 'Código de validação: ' + certificate.codigoValidacao));
                var validationLink = node('a', 'text-dark-primary underline font-label text-label-md', 'Validar certificado');
                validationLink.href = '/validarCertificado.html?codigo=' + encodeURIComponent(certificate.codigoValidacao);
                validationLink.target = '_blank';
                validationLink.rel = 'noopener';
                card.appendChild(validationLink);
                var printLink = node('a', 'text-dark-primary underline font-label text-label-md', 'Imprimir / salvar PDF');
                printLink.href = '/certificado.html?codigo=' + encodeURIComponent(certificate.codigoValidacao);
                printLink.target = '_blank'; printLink.rel = 'noopener'; card.appendChild(printLink);
                container.appendChild(card);
            });
        } catch (error) {
            showError(container, error);
        }
    }

    document.addEventListener('DOMContentLoaded', function () {
        loadCertificates().then(loadTickets);
    });
})();