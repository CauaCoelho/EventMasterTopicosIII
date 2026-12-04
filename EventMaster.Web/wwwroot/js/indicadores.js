(() => {
    document.addEventListener('DOMContentLoaded', () => {
        const panel = document.getElementById('indicadores');
        if (!panel) return;
        const button = panel.querySelector('button');
        const message = panel.querySelector('[role=status]');
        async function refresh() {
            button.disabled = true;
            message.textContent = 'Carregando indicadores...';
            try {
                const response = await window.EventMaster.apiFetch('/api/indicadores', { cache: 'no-store' });
                const data = await response.json();
                panel.querySelectorAll('[data-indicador]').forEach(el => {
                    el.textContent = Number(data[el.dataset.indicador]).toLocaleString('pt-BR');
                });
                message.textContent = 'Atualizado às ' + new Date().toLocaleTimeString('pt-BR');
            } catch (error) {
                panel.querySelectorAll('[data-indicador]').forEach(el => el.textContent = '—');
                message.textContent = error.message || 'Não foi possível consultar os indicadores.';
            } finally { button.disabled = false; }
        }
        button.addEventListener('click', refresh);
        refresh();
    });
})();