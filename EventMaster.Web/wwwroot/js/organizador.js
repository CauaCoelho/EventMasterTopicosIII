(function () {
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

  async function loadEvents() {
    var container = document.getElementById('organizer-events');
    try {
      var responses = await Promise.all([
        window.EventMaster.apiFetch('/api/eventos/meus'),
        window.EventMaster.apiFetch('/api/categoriasevento'),
        window.EventMaster.apiFetch('/api/locaisevento')
      ]);
      var results = await Promise.all(responses.map(function (response) { return response.json(); }));
      var events = results[0];
      var categories = new Map(results[1].map(function (item) { return [item.id, item.nome]; }));
      var locations = new Map(results[2].map(function (item) { return [item.id, item.nome + ' · ' + item.cidade + ', ' + item.estado]; }));
      var title = document.getElementById('meus-eventos-title');
      title.textContent = 'Meus eventos (' + events.length + ')';

      if (!events.length) return state(container, 'Ainda não há eventos associados à sua conta.');
      container.replaceChildren();
      events.forEach(function (event) {
        var card = node('article', 'rounded-lg bg-dark-surface-container-low border border-dark-outline-variant shadow-xl shadow-black/30 p-lg flex flex-col gap-md');
        var details = node('div', 'flex flex-col gap-xs');
        var status = event.status === 2 ? 'Publicado' : event.status === 1 ? 'Rascunho' : event.status === 3 ? 'Cancelado' : 'Encerrado';
        details.appendChild(node('span', 'px-md py-xs rounded-full bg-info-container text-on-info-container font-label text-label-sm w-fit', status));
        details.appendChild(node('h3', 'font-headline text-title-lg text-dark-on-surface', event.nome));
        details.appendChild(node('p', 'font-body text-body-sm text-dark-on-surface-variant', date(event.dataInicio)));
        details.appendChild(node('p', 'font-body text-body-sm text-dark-on-surface-variant', (categories.get(event.categoriaEventoId) || 'Categoria não informada') + ' · ' + (locations.get(event.localEventoId) || 'Local não informado')));
        card.appendChild(details);
        container.appendChild(card);
      });
    } catch (error) {
      state(container, error.message || 'Não foi possível carregar os eventos.');
    }
  }

  async function loadSpeakers() {
    var list = document.getElementById('organizer-speakers');
    try {
      var response = await window.EventMaster.apiFetch('/api/palestrantes');
      var speakers = await response.json();
      if (!speakers.length) {
        list.replaceChildren(node('li', 'text-body-sm text-dark-on-surface-variant', 'Nenhum palestrante cadastrado.'));
        return;
      }
      list.replaceChildren();
      speakers.forEach(function (speaker) {
        var item = node('li', 'p-sm rounded-md bg-dark-surface-container-high flex flex-col gap-xs');
        item.appendChild(node('span', 'font-label text-label-md text-dark-on-surface', speaker.nome));
        item.appendChild(node('span', 'font-body text-body-sm text-dark-on-surface-variant', speaker.especialidade || speaker.email));
        list.appendChild(item);
      });
    } catch (error) {
      list.replaceChildren(node('li', 'text-body-sm text-dark-on-surface-variant', error.message || 'Não foi possível carregar os palestrantes.'));
    }
  }

  document.addEventListener('DOMContentLoaded', function () {
    loadEvents();
    loadSpeakers();
  });
})();
