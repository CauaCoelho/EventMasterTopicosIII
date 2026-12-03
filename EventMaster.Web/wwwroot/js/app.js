(function () {
  var sessionKey = 'eventMasterSession';
  var destinations = {
    Participante: '/participante',
    Organizador: '/organizador',
    Administrador: '/administrativo'
  };

  function readSession() {
    try {
      var session = JSON.parse(localStorage.getItem(sessionKey));
      if (!session || !session.token || !session.usuario) return null;

      var payload = session.token.split('.')[1];
      var base64 = payload.replace(/-/g, '+').replace(/_/g, '/');
      var bytes = Uint8Array.from(atob(base64), function (character) {
        return character.charCodeAt(0);
      });
      var claims = JSON.parse(new TextDecoder().decode(bytes));
      if (claims.exp && claims.exp * 1000 <= Date.now()) {
        localStorage.removeItem(sessionKey);
        return null;
      }

      return session;
    } catch (error) {
      localStorage.removeItem(sessionKey);
      return null;
    }
  }

  function redirectToLogin() {
    var returnUrl = window.location.pathname + window.location.search + window.location.hash;
    window.location.replace('/login?returnUrl=' + encodeURIComponent(returnUrl));
  }

  function redirectForRole(profile) {
    window.location.replace(destinations[profile] || '/catalogo');
  }

  function setSession(response) {
    localStorage.setItem(sessionKey, JSON.stringify({
      token: response.token,
      usuario: response.usuario
    }));
  }

  function showMessage(element, message, isError) {
    element.textContent = message;
    element.classList.remove('hidden', 'bg-dark-error-container', 'text-dark-on-error-container', 'bg-success-container', 'text-on-success-container');
    element.classList.add(isError ? 'bg-dark-error-container' : 'bg-success-container');
    element.classList.add(isError ? 'text-dark-on-error-container' : 'text-on-success-container');
  }

  async function responseMessage(response) {
    try {
      var body = await response.json();
      return body.mensagem || body.title || 'Não foi possível concluir a solicitação.';
    } catch (error) {
      return 'Não foi possível concluir a solicitação.';
    }
  }

  async function login(email, senha) {
    var response = await fetch('/api/autenticacao/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email: email, senha: senha })
    });

    if (!response.ok) throw new Error(await responseMessage(response));

    var result = await response.json();
    setSession(result);
    return result.usuario;
  }

  function setupAuthenticationForms() {
    var loginForm = document.getElementById('panel-login');
    var registerForm = document.getElementById('panel-cadastro');
    var message = document.getElementById('auth-message');

    if (!message || (!loginForm && !registerForm)) return;

    if (loginForm) {
      loginForm.addEventListener('submit', async function (event) {
        event.preventDefault();
        if (!loginForm.reportValidity()) return;
        var submitButton = loginForm.querySelector('[type="submit"]');
        submitButton.disabled = true;

        try {
          var user = await login(
            loginForm.elements.email.value.trim(),
            loginForm.elements.senha.value
          );
          redirectToReturnUrlOrRole(user);
        } catch (error) {
          showMessage(message, error.message, true);
        } finally {
          submitButton.disabled = false;
        }
      });
    }

    if (registerForm) {
      registerForm.addEventListener('submit', async function (event) {
        event.preventDefault();
        if (!registerForm.reportValidity()) return;
        var submitButton = registerForm.querySelector('[type="submit"]');
        submitButton.disabled = true;

        var name = registerForm.elements.nome.value.trim();
        var email = registerForm.elements.email.value.trim();
        var password = registerForm.elements.senha.value;

        try {
          var response = await fetch('/api/autenticacao/cadastro', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ nome: name, email: email, senha: password })
          });
          if (!response.ok) throw new Error(await responseMessage(response));

          showMessage(message, 'Cadastro realizado. Entrando na plataforma...', false);
          var user = await login(email, password);
          redirectForRole(user.perfil);
        } catch (error) {
          showMessage(message, error.message, true);
        } finally {
          submitButton.disabled = false;
        }
      });
    }
  }

  function applyIdentity(user) {
    document.querySelectorAll('[data-user-name]').forEach(function (element) {
      element.textContent = user.nome || user.email;
    });
    document.querySelectorAll('[data-user-email]').forEach(function (element) {
      element.textContent = user.email || '';
    });
    document.querySelectorAll('[data-user-profile]').forEach(function (element) {
      element.textContent = user.perfil || '';
    });

    document.querySelectorAll('[data-user-home]').forEach(function (element) {
      element.href = destinations[user.perfil] || '/catalogo';
    });
    document.querySelectorAll('[data-guest-only]').forEach(function (element) {
      element.classList.add('hidden');
    });
    document.querySelectorAll('[data-auth-only]').forEach(function (element) {
      element.classList.remove('hidden');
      element.classList.add('flex');
    });
  }

  function redirectToReturnUrlOrRole(user) {
    var returnUrl = new URLSearchParams(window.location.search).get('returnUrl');
    try {
      var destination = returnUrl ? new URL(returnUrl, window.location.origin) : null;
      if (destination && destination.origin === window.location.origin && destination.pathname !== '/login') {
        window.location.replace(destination.pathname + destination.search + destination.hash);
        return;
      }
    } catch (error) {
      // Ignore invalid return URLs and use the user's dashboard.
    }

    redirectForRole(user.perfil);
  }

  document.addEventListener('DOMContentLoaded', function () {
    var session = readSession();
    if (session) applyIdentity(session.usuario);
    setupAuthenticationForms();
    if (session && document.getElementById('panel-login')) {
      redirectToReturnUrlOrRole(session.usuario);
    }

    document.querySelectorAll('[data-require-role]').forEach(function (element) {
      var required = element.getAttribute('data-require-role').split(',');
      if (!session) {
        redirectToLogin();
      } else if (required.indexOf(session.usuario.perfil) === -1) {
        redirectForRole(session.usuario.perfil);
      }
    });

    document.querySelectorAll('[data-logout]').forEach(function (button) {
      button.addEventListener('click', function () {
        localStorage.removeItem(sessionKey);
        window.location.replace('/catalogo');
      });
    });
  });

  window.EventMaster = {
    apiFetch: async function (url, options) {
      var session = readSession();
      if (!session) {
        redirectToLogin();
        throw new Error('Sua sessão expirou. Entre novamente.');
      }

      var requestOptions = options || {};
      requestOptions.headers = Object.assign({}, requestOptions.headers || {}, {
        Authorization: 'Bearer ' + session.token
      });
      var response = await fetch(url, requestOptions);
      if (response.status === 401) {
        localStorage.removeItem(sessionKey);
        redirectToLogin();
        throw new Error('Sua sessão expirou. Entre novamente.');
      }
      if (!response.ok) throw new Error(await responseMessage(response));
      return response;
    }
  };
})();
