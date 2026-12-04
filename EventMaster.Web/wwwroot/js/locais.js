(function () {
    document.addEventListener('DOMContentLoaded', function () {

        const obter = id => document.getElementById(id);

        const formulario = obter('local-form');
        if (!formulario) return;

        const lista = obter('local-lista');
        const mensagem = obter('local-mensagem');
        const mensagemCep = obter('local-cep-mensagem');
        const botaoCep = obter('local-buscar-cep');
        const botaoSalvar = obter('local-salvar');
        const botaoCancelar = obter('local-cancelar');
        const botaoAtualizar = obter('local-atualizar');

        let ocupado = false;
        let consultandoCep = false;

        function mostrarMensagem(elemento, texto, tipo) {
            elemento.textContent = texto;
            elemento.className = 'rounded-md p-3';

            if (tipo === 'erro') {
                elemento.classList.add(
                    'bg-red-900',
                    'text-red-200'
                );
            } else if (tipo === 'sucesso') {
                elemento.classList.add(
                    'bg-emerald-900',
                    'text-emerald-200'
                );
            } else {
                elemento.classList.add(
                    'bg-slate-800',
                    'text-slate-200'
                );
            }
        }

        function ocultarMensagem(elemento) {
            elemento.textContent = '';
            elemento.classList.add('hidden');
        }

        function atualizarBotoes() {
            botaoSalvar.disabled = ocupado || consultandoCep;
            botaoCep.disabled = ocupado || consultandoCep;
            botaoCancelar.disabled = ocupado || consultandoCep;
            botaoAtualizar.disabled = ocupado;
        }

        function valor(campo) {
            return obter('local-' + campo).value.trim();
        }

        function preencher(campo, conteudo) {
            obter('local-' + campo).value = conteudo ?? '';
        }

        function normalizarCep(cep) {
            const digitos = cep.replace(/\D/g, '');

            return digitos.slice(0, 5) +
                '-' + digitos.slice(5);
        }

        function limparFormulario() {
            formulario.reset();

            preencher('id', '');

            obter('local-titulo').textContent =
                'Cadastrar local de evento';

            botaoSalvar.textContent = 'Cadastrar local';

            botaoCancelar.classList.add('hidden');

            ocultarMensagem(mensagemCep);
        }

        async function consultarCep() {
            if (ocupado || consultandoCep) return;

            const cep = valor('cep');

            if (!/^\d{5}-?\d{3}$/.test(cep)) {
                mostrarMensagem(
                    mensagemCep,
                    'Informe um CEP válido de 8 dígitos.',
                    'erro'
                );
                return;
            }

            consultandoCep = true;
            atualizarBotoes();

            botaoCep.textContent = 'Buscando...';

            mostrarMensagem(
                mensagemCep,
                'Consultando endereço através do ViaCEP...',
                'info'
            );

            try {
                const resposta = await window.EventMaster.apiFetch(
                    '/api/Cep/' + cep.replace(/\D/g, '')
                );

                const endereco = await resposta.json();

                // Evita preencher dados de um CEP que foi alterado
                // enquanto a consulta estava em andamento.
                if (valor('cep').replace(/\D/g, '') !==
                    cep.replace(/\D/g, '')) {

                    mostrarMensagem(
                        mensagemCep,
                        'O CEP foi alterado. Realize uma nova consulta.',
                        'erro'
                    );

                    return;
                }

                preencher('cep', endereco.cep || normalizarCep(cep));
                preencher('logradouro', endereco.logradouro);
                preencher('complemento', endereco.complemento);
                preencher('bairro', endereco.bairro);
                preencher('cidade', endereco.cidade);
                preencher('estado', endereco.estado);

                mostrarMensagem(
                    mensagemCep,
                    'Endereço encontrado! Fonte: ' +
                    (endereco.fonte || 'ViaCEP') +
                    '. Complete o número e os demais campos.',
                    'sucesso'
                );

                obter('local-numero').focus();

            } catch (erro) {
                mostrarMensagem(
                    mensagemCep,
                    erro.message +
                    ' Você também pode preencher o endereço manualmente.',
                    'erro'
                );

            } finally {
                consultandoCep = false;
                botaoCep.textContent = 'Buscar CEP';
                atualizarBotoes();
            }
        }

        function criarElemento(tag, texto, classe) {
            const elemento = document.createElement(tag);

            if (texto !== undefined) {
                elemento.textContent = texto;
            }

            if (classe) {
                elemento.className = classe;
            }

            return elemento;
        }

        function editarLocal(local) {
            if (ocupado || consultandoCep) return;

            preencher('id', local.id);
            preencher('nome', local.nome);
            preencher('cep', local.cep);
            preencher('logradouro', local.logradouro);
            preencher('numero', local.numero);
            preencher('complemento', local.complemento);
            preencher('bairro', local.bairro);
            preencher('cidade', local.cidade);
            preencher('estado', local.estado);
            preencher('capacidade', local.capacidade);

            obter('local-titulo').textContent =
                'Editar local de evento';

            botaoSalvar.textContent = 'Salvar alterações';

            botaoCancelar.classList.remove('hidden');

            ocultarMensagem(mensagem);
            ocultarMensagem(mensagemCep);

            formulario.scrollIntoView({
                behavior: 'smooth',
                block: 'start'
            });

            obter('local-nome').focus();
        }

        async function excluirLocal(local) {
            if (ocupado || consultandoCep) return;

            const confirmado = window.confirm(
                'Deseja realmente excluir o local "' +
                local.nome + '"?'
            );

            if (!confirmado) return;

            ocupado = true;
            atualizarBotoes();

            try {
                await window.EventMaster.apiFetch(
                    '/api/LocaisEvento/' + local.id,
                    {
                        method: 'DELETE'
                    }
                );

                if (Number(valor('id')) === local.id) {
                    limparFormulario();
                }

                mostrarMensagem(
                    mensagem,
                    'Local excluído com sucesso!',
                    'sucesso'
                );

                await carregarLocais();

            } catch (erro) {
                mostrarMensagem(
                    mensagem,
                    erro.message,
                    'erro'
                );

            } finally {
                ocupado = false;
                atualizarBotoes();
            }
        }

        function criarCard(local) {
            const card = criarElemento(
                'article',
                undefined,
                'rounded-lg bg-dark-surface-container-low border border-dark-outline-variant p-lg flex flex-col gap-3'
            );

            card.append(
                criarElemento(
                    'h3',
                    local.nome,
                    'font-headline text-title-md text-dark-on-surface'
                ),
                criarElemento(
                    'p',
                    local.logradouro + ', ' + local.numero
                ),
                criarElemento(
                    'p',
                    local.bairro + ' - ' +
                    local.cidade + '/' + local.estado
                ),
                criarElemento(
                    'p',
                    'CEP: ' + local.cep,
                    'text-dark-on-surface-variant'
                ),
                criarElemento(
                    'p',
                    'Capacidade: ' +
                    local.capacidade + ' pessoas',
                    'font-semibold text-emerald-400'
                )
            );

            const acoes = criarElemento(
                'div',
                undefined,
                'flex flex-wrap gap-2'
            );

            const editar = criarElemento(
                'button',
                'Editar',
                'rounded-md bg-blue-600 hover:bg-blue-700 text-white px-4 py-2'
            );

            editar.type = 'button';

            editar.addEventListener('click', function () {
                editarLocal(local);
            });

            const excluir = criarElemento(
                'button',
                'Excluir',
                'rounded-md bg-red-700 hover:bg-red-800 text-white px-4 py-2'
            );

            excluir.type = 'button';

            excluir.addEventListener('click', function () {
                excluirLocal(local);
            });

            acoes.append(editar, excluir);
            card.appendChild(acoes);

            return card;
        }

        let consultaLista = 0;

        async function carregarLocais() {
            const consulta = ++consultaLista;

            lista.textContent = 'Carregando locais...';

            try {
                const resposta = await window.EventMaster.apiFetch(
                    '/api/LocaisEvento'
                );

                const locais = await resposta.json();

                if (consulta !== consultaLista) return;

                const contador = document.querySelector(
                    '[data-count="locais"]'
                );

                if (contador) {
                    contador.textContent = locais.length;
                }

                lista.replaceChildren();

                if (!locais.length) {
                    lista.textContent =
                        'Nenhum local cadastrado.';
                    return;
                }

                locais.forEach(function (local) {
                    lista.appendChild(criarCard(local));
                });

            } catch (erro) {
                if (consulta !== consultaLista) return;

                lista.textContent =
                    'Erro ao carregar locais: ' + erro.message;
            }
        }

        formulario.addEventListener('submit', async function (e) {
            e.preventDefault();

            if (ocupado || consultandoCep) return;

            if (!formulario.reportValidity()) return;

            const id = Number(valor('id'));

            const dados = {
                nome: valor('nome'),
                logradouro: valor('logradouro'),
                numero: valor('numero'),
                complemento: valor('complemento'),
                bairro: valor('bairro'),
                cidade: valor('cidade'),
                estado: valor('estado').toUpperCase(),
                cep: normalizarCep(valor('cep')),
                capacidade: Number(valor('capacidade'))
            };

            if (!Number.isInteger(dados.capacidade) ||
                dados.capacidade < 1 ||
                dados.capacidade > 100000) {

                mostrarMensagem(
                    mensagem,
                    'Informe uma capacidade válida.',
                    'erro'
                );

                return;
            }

            ocupado = true;
            atualizarBotoes();

            botaoSalvar.textContent = 'Salvando...';

            try {
                const endpoint = id
                    ? '/api/LocaisEvento/' + id
                    : '/api/LocaisEvento';

                await window.EventMaster.apiFetch(
                    endpoint,
                    {
                        method: id ? 'PUT' : 'POST',
                        headers: {
                            'Content-Type': 'application/json'
                        },
                        body: JSON.stringify(dados)
                    }
                );

                limparFormulario();

                mostrarMensagem(
                    mensagem,
                    id
                        ? 'Local atualizado com sucesso!'
                        : 'Local cadastrado com sucesso!',
                    'sucesso'
                );

                await carregarLocais();

            } catch (erro) {
                mostrarMensagem(
                    mensagem,
                    erro.message,
                    'erro'
                );

            } finally {
                ocupado = false;

                botaoSalvar.textContent = valor('id')
                    ? 'Salvar alterações'
                    : 'Cadastrar local';

                atualizarBotoes();
            }
        });

        botaoCep.addEventListener('click', consultarCep);

        botaoAtualizar.addEventListener(
            'click',
            carregarLocais
        );

        botaoCancelar.addEventListener('click', function () {
            limparFormulario();
            ocultarMensagem(mensagem);
        });

        obter('local-cep').addEventListener('input', function () {
            const digitos = this.value
                .replace(/\D/g, '')
                .slice(0, 8);

            this.value = digitos.length > 5
                ? digitos.slice(0, 5) + '-' + digitos.slice(5)
                : digitos;

            ocultarMensagem(mensagemCep);
        });

        carregarLocais();
    });
})();