(function () {
  var events = [];
  var loaded = false;
  var categories = new Map();
  var locations = new Map();
  var searchInput = document.getElementById('event-search');
  var featured = document.getElementById('featured-event');
  var list = document.getElementById('upcoming-track');
  var count = document.getElementById('upcoming-counter');
  var status = document.getElementById('catalog-status');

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

  function detailLink(event, className, label) {
    var link = node('a', className, label);
    link.href = '/eventos/' + encodeURIComponent(event.id);
    return link;
  }

  function renderEvent(event, isFeatured) {
    var article = node('article', isFeatured
      ? 'rounded-lg bg-dark-surface-container-low border border-dark-outline-variant p-xl flex flex-col gap-md'
      : 'rounded-lg bg-dark-surface-container-low border border-dark-outline-variant p-lg flex flex-col gap-sm');
    var location = locations.get(event.localEventoId);
    var category = categories.get(event.categoriaEventoId);
    article.appendChild(node('p', 'font-mono text-mono-sm text-dark-on-surface-variant', formatDate(event.dataInicio) + ' – ' + formatDate(event.dataFim)));
    article.appendChild(node('h3', 'font-headline text-title-lg text-dark-on-surface', event.nome));
    article.appendChild(node('p', 'font-body text-body-md text-dark-on-surface-variant', event.descricao || 'Este evento não possui descrição cadastrada.'));
    article.appendChild(node('p', 'font-body text-body-sm text-dark-on-surface-variant', (category ? category.nome : 'Categoria não informada') + ' · ' + (location ? location.nome + ' · ' + location.cidade + ', ' + location.estado : 'Local não informado')));
    article.appendChild(node('p', 'font-body text-body-sm text-dark-on-surface-variant', 'Capacidade: ' + event.capacidade + ' participantes'));
    article.appendChild(detailLink(event, 'inline-flex items-center justify-center px-lg py-sm min-h-[44px] rounded-full bg-dark-primary-container text-white font-label text-label-lg', 'Ver detalhes e lotes'));
    return article;
  }

  function render() {
    if (!loaded) return;
    var query = (searchInput.value || '').trim().toLocaleLowerCase('pt-BR');
    var upcomingSection = list.closest('section');
    var carousel = list.parentElement;
    featured.classList.remove('hidden');
    upcomingSection.classList.remove('hidden');
    carousel.querySelectorAll('button').forEach(function (button) { button.remove(); });
    var dots = upcomingSection.querySelector('[aria-hidden="true"]');
    if (dots) dots.remove();
    list.className = 'grid grid-cols-1 md:grid-cols-2 gap-lg';
    var filtered = events.filter(function (event) {
      var location = locations.get(event.localEventoId);
      var category = categories.get(event.categoriaEventoId);
      var searchable = [event.nome, event.descricao, category && category.nome, location && location.nome, location && location.cidade, location && location.estado].filter(Boolean).join(' ');
      return !query || searchable.toLocaleLowerCase('pt-BR').includes(query);
    });
    count.textContent = filtered.length + ' evento(s) publicado(s)';
    featured.replaceChildren();
    list.replaceChildren();

    if (!filtered.length) {
      featured.appendChild(node('p', 'p-lg text-body-md text-dark-on-surface-variant', events.length ? 'Nenhum evento corresponde à busca.' : 'Não há eventos publicados no momento.'));
      return;
    }

    featured.appendChild(renderEvent(filtered[0], true));
    filtered.slice(1).forEach(function (event) {
      list.appendChild(renderEvent(event, false));
    });
    if (filtered.length === 1) {
      list.appendChild(node('p', 'text-body-md text-dark-on-surface-variant', 'Não há outros eventos publicados.'));
    }
  }

  async function loadEvents() {
    featured.replaceChildren();
    list.replaceChildren();
    status.textContent = 'Carregando eventos publicados...';
    try {
      var responses = await Promise.all([
        fetch('/api/eventos'),
        fetch('/api/categoriasevento'),
        fetch('/api/locaisevento')
      ]);
      for (var index = 0; index < responses.length; index += 1) {
        if (!responses[index].ok) {
          var body;
          try { body = await responses[index].json(); } catch (error) { body = null; }
          throw new Error(body && (body.mensagem || body.title) || 'Não foi possível carregar os dados do catálogo.');
        }
      }
      var results = await Promise.all(responses.map(function (response) { return response.json(); }));
      events = results[0];
      if (!Array.isArray(events) || !Array.isArray(results[1]) || !Array.isArray(results[2])) throw new Error('A API retornou dados de catálogo inválidos.');
      categories = new Map(results[1].map(function (item) { return [item.id, item]; }));
      locations = new Map(results[2].map(function (item) { return [item.id, item]; }));
      loaded = true;
      status.textContent = '';
      render();
    } catch (error) {
      status.textContent = error.message || 'Não foi possível carregar os eventos.';
      featured.replaceChildren();
      list.replaceChildren();
      count.textContent = 'Catálogo indisponível';
    }
  }

  searchInput.addEventListener('input', render);
  document.getElementById('filter-events').addEventListener('click', render);
  loadEvents();
})();
