(function () {
  var events = [];
  var loaded = false;
  var categories = new Map();
  var locations = new Map();
  var searchInput = document.getElementById('event-search');
  var categoryFilter = document.getElementById('event-category-filter');
  var cityFilter = document.getElementById('event-city-filter');
  var sort = document.getElementById('event-sort');
  var pagination = document.getElementById('catalog-pagination');
  var prev = document.getElementById('catalog-prev');
  var next = document.getElementById('catalog-next');
  var page = 1, pageSize = 6;
  function normalize(value) { return String(value || '').normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLocaleLowerCase('pt-BR'); }
  function city(location) { return location ? [location.cidade, location.estado].filter(Boolean).join(' - ') : ''; }
  function options(select, values) { values.forEach(function (value) { var option = node('option', '', value[1]); option.value = value[0]; select.appendChild(option); }); }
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
    var query = normalize(searchInput.value.trim());
    var filtered = events.filter(function (event) {
      var location = locations.get(event.localEventoId);
      var category = categories.get(event.categoriaEventoId);
      var searchable = [event.nome, event.descricao, category && category.nome, location && location.nome, city(location)].filter(Boolean).join(' ');
      return (!query || normalize(searchable).includes(query)) &&
        (!categoryFilter.value || String(event.categoriaEventoId) === categoryFilter.value) &&
        (!cityFilter.value || city(location) === cityFilter.value);
    });
    filtered.sort(function(a,b) {
      if (sort.value === 'name') return a.nome.localeCompare(b.nome, 'pt-BR') || a.id-b.id;
      return (sort.value === 'latest' ? -1 : 1) * (new Date(a.dataInicio)-new Date(b.dataInicio)) || a.id-b.id;
    });
    var pages = Math.max(1, Math.ceil(filtered.length / pageSize));
    page = Math.max(1, Math.min(page, pages));
    var start = (page-1)*pageSize;
    list.replaceChildren();
    count.textContent = filtered.length ? 'Mostrando ' + (start+1) + '–' + Math.min(start+pageSize, filtered.length) + ' de ' + filtered.length + ' eventos' : '0 eventos encontrados';
    filtered.slice(start,start+pageSize).forEach(function(event) { list.appendChild(renderEvent(event,false)); });
    if (!filtered.length) list.appendChild(node('p','text-dark-on-surface-variant',events.length ? 'Nenhum evento corresponde aos filtros.' : 'Não há eventos publicados no momento.'));
    pagination.hidden = pages <= 1;
    pagination.style.display = pages <= 1 ? 'none' : '';
    prev.disabled = page === 1; next.disabled = page === pages;
    document.getElementById('catalog-page').textContent = 'Página ' + page + ' de ' + pages;
  }
  function resetPage() { page = 1; render(); }

  async function loadEvents() {
    list.replaceChildren();
    status.textContent = 'Carregando eventos publicados...';
    try {
      var responses = await Promise.all([
        fetch('/api/eventos', {cache:'no-store', signal:AbortSignal.timeout(15000)}),
        fetch('/api/categoriasevento', {cache:'no-store', signal:AbortSignal.timeout(15000)}),
        fetch('/api/locaisevento', {cache:'no-store', signal:AbortSignal.timeout(15000)})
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
      if (!Array.isArray(events) || !Array.isArray(results[1]) || !Array.isArray(results[2])) throw new Error('Não foi possível carregar o catálogo.');
      categories = new Map(results[1].map(function (item) { return [item.id, item]; }));
      locations = new Map(results[2].map(function (item) { return [item.id, item]; }));
      options(categoryFilter, Array.from(categories.values()).sort((a,b)=>a.nome.localeCompare(b.nome,'pt-BR')).map(x=>[String(x.id),x.nome]));
      options(cityFilter, Array.from(new Set(events.map(x=>city(locations.get(x.localEventoId))).filter(Boolean))).sort((a,b)=>a.localeCompare(b,'pt-BR')).map(x=>[x,x]));
      loaded = true;
      status.textContent = '';
      render();
    } catch (error) {
      console.error('Catálogo:', error);
      status.textContent = 'Não foi possível carregar os eventos. Atualize a página para tentar novamente.';
        list.replaceChildren();
      count.textContent = 'Catálogo indisponível';
    }
  }

  if (![searchInput,categoryFilter,cityFilter,sort,pagination,prev,next,list,count,status,document.getElementById('catalog-filters'),document.getElementById('clear-filters'),document.getElementById('catalog-page')].every(Boolean)) {
    if (status) status.textContent = 'Não foi possível iniciar o catálogo. Atualize a página.';
    console.error('Catálogo: elementos da página ausentes');
    return;
  }
  searchInput.addEventListener('input', resetPage);
  [categoryFilter,cityFilter,sort].forEach(x=>x.addEventListener('change',resetPage));
  document.getElementById('catalog-filters').addEventListener('submit',function(e){e.preventDefault();resetPage();});
  document.getElementById('clear-filters').addEventListener('click',function(){document.getElementById('catalog-filters').reset();resetPage();});
  prev.addEventListener('click',function(){page--;render();});
  next.addEventListener('click',function(){page++;render();});
  pagination.style.display = 'none';
  loadEvents();
})();
