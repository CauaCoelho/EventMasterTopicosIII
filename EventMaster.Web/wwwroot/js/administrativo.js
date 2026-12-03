(function () {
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
    return Number.isNaN(parsed.getTime()) ? 'Data indisponível' : parsed.toLocaleDateString('pt-BR');
  }

  async function loadEvents() {
    var tableBody = document.getElementById('admin-event-rows');
    tableBody.replaceChildren();
    try {
      var response = await window.EventMaster.apiFetch('/api/eventos/meus');
      var events = await response.json();
      var categoriesResponse = await window.EventMaster.apiFetch('/api/categoriasevento');
      var categories = new Map((await categoriesResponse.json()).map(function (item) { return [item.id, item.nome]; }));
      var locationsResponse = await window.EventMaster.apiFetch('/api/locaisevento');
      var locations = new Map((await locationsResponse.json()).map(function (item) { return [item.id, item.nome + ' · ' + item.cidade + ', ' + item.estado]; }));
      updateCount('eventos', events.length);

      if (!events.length) {
        tableBody.appendChild(node('tr', '', ''));
        var emptyCell = node('td', 'px-lg py-md text-dark-on-surface-variant', 'Nenhum evento cadastrado.');
        emptyCell.colSpan = 5;
        tableBody.firstChild.appendChild(emptyCell);
        return;
      }

      events.forEach(function (event) {
        var row = node('tr', 'border-b border-dark-outline-variant');
        var nameCell = node('td', 'px-lg py-md');
        nameCell.appendChild(node('span', 'font-label text-label-lg text-dark-on-surface', event.nome));
        nameCell.appendChild(node('span', 'block font-mono text-mono-sm text-dark-on-surface-variant', date(event.dataInicio)));
        row.appendChild(nameCell);
        row.appendChild(node('td', 'px-lg py-md text-dark-primary', categories.get(event.categoriaEventoId) || 'Categoria não informada'));
        row.appendChild(node('td', 'px-lg py-md text-dark-on-surface-variant', locations.get(event.localEventoId) || 'Local não informado'));
        row.appendChild(node('td', 'px-lg py-md text-dark-on-surface-variant', event.status === 1 ? 'Rascunho' : event.status === 2 ? 'Publicado' : event.status === 3 ? 'Cancelado' : 'Encerrado'));
        row.appendChild(node('td', 'px-lg py-md text-right text-dark-on-surface-variant', 'ID ' + event.id));
        tableBody.appendChild(row);
      });
    } catch (error) {
      var row = node('tr');
      var cell = node('td', 'px-lg py-md text-dark-on-surface-variant', error.message || 'Não foi possível carregar os eventos.');
      cell.colSpan = 5;
      row.appendChild(cell);
      tableBody.appendChild(row);
    }
  }

  async function loadCollection(endpoint, panelId, countKey, mapItem) {
    var panel = document.getElementById(panelId);
    panel.replaceChildren(node('p', 'p-lg text-body-md text-dark-on-surface-variant', 'Carregando...'));
    try {
      var response = await window.EventMaster.apiFetch(endpoint);
      var values = await response.json();
      updateCount(countKey, values.length);
      if (!values.length) return errorState(panel, new Error('Nenhum registro cadastrado.'));
      panel.replaceChildren();
      values.forEach(function (value) {
        var article = node('article', 'rounded-lg bg-dark-surface-container-low border border-dark-outline-variant p-lg flex flex-col gap-xs');
        article.appendChild(node('h2', 'font-headline text-title-md text-dark-on-surface', mapItem.title(value)));
        article.appendChild(node('p', 'font-body text-body-sm text-dark-on-surface-variant', mapItem.detail(value)));
        panel.appendChild(article);
      });
    } catch (error) {
      errorState(panel, error);
    }
  }

  document.addEventListener('DOMContentLoaded', function () {
    loadEvents();
    loadCollection('/api/categoriasevento', 'a-panel-categorias', 'categorias', {
      title: function (item) { return item.nome; },
      detail: function (item) { return item.descricao || 'Sem descrição.'; }
    });
    loadCollection('/api/locaisevento', 'a-panel-locais', 'locais', {
      title: function (item) { return item.nome; },
      detail: function (item) { return item.cidade + ', ' + item.estado + ' · Capacidade: ' + item.capacidade; }
    });
    loadCollection('/api/organizadores', 'a-panel-organizadores', 'organizadores', {
      title: function (item) { return item.nome; },
      detail: function (item) { return item.email; }
    });
    loadCollection('/api/palestrantes', 'a-panel-palestrantes', 'palestrantes', {
      title: function (item) { return item.nome; },
      detail: function (item) { return item.especialidade || item.email; }
    });
  });
})();
