const API_BASE = window.location.origin;
const $ = (selector) => document.querySelector(selector);

const registerAlert = $('#registerAlert');
const consultAlert = $('#consultAlert');
const result = $('#result');
const registerButton = $('#registerBtn');
const statusChip = $('#apiStatusChip');
const mainContent = document.querySelector('main');
const authView = $('#authView');
const radicarView = $('#radicarView');
const dashboardView = $('#dashboardView');
const loginButton = $('#loginButton');
const siteHeader = document.querySelector('.site-header');
const siteFooter = document.querySelector('footer');

function getSessionUser() {
  try { return JSON.parse(sessionStorage.getItem('pqrs-user')); } catch { return null; }
}

function updateSessionUi() {
  const user = getSessionUser();
  const inDashboard = !dashboardView.hidden;
  if (!user) {
    loginButton.textContent = 'Iniciar sesión';
  } else if (inDashboard) {
    loginButton.textContent = 'Inicio';
  } else {
    loginButton.textContent = 'Mi cuenta';
  }
}

function showView(view) {
  const user = getSessionUser();
  const target = view === 'radicar' && !user ? 'login' : view;
  mainContent.hidden = target !== 'home';
  authView.hidden = target !== 'login' && target !== 'register';
  radicarView.hidden = target !== 'radicar';
  dashboardView.hidden = target !== 'dashboard';
  siteHeader.hidden = target === 'dashboard';
  siteFooter.hidden = target === 'dashboard';
  $('#loginPanel').hidden = target !== 'login';
  $('#accountPanel').hidden = target !== 'register';
  sessionStorage.setItem('pqrs-view', target);
  updateSessionUi();

  if (target === 'radicar') {
    $('#solicitanteId').value = user?.usuarioId || user?.solicitanteId || 1;
    resetRadicarWizard();
  }
  if (target === 'dashboard') {
    loadDashboard();
    loadMyRequests();
  }
  window.scrollTo(0, 0);
}

function showPublicSection(hash) {
  showView('home');
  requestAnimationFrame(() => {
    const section = document.querySelector(hash);
    section?.scrollIntoView({ behavior: 'smooth', block: 'start' });
  });
}

function setAlert(element, type, message) {
  element.hidden = false;
  element.className = `alert ${type}`;
  element.textContent = message;
}

function clearAlert(element) {
  element.hidden = true;
  element.className = 'alert';
  element.textContent = '';
}

function setLoading(button, isLoading, text) {
  button.disabled = isLoading;
  button.dataset.originalText ||= button.innerHTML;
  button.innerHTML = isLoading ? text : button.dataset.originalText;
}

function errorMessage(data, fallback) {
  return data?.message || data?.details || fallback;
}

async function request(path, options = {}) {
  const response = await fetch(`${API_BASE}${path}`, options);
  const data = await response.json().catch(() => null);
  if (!response.ok) throw new Error(errorMessage(data, 'No fue posible completar la solicitud.'));
  return data;
}

async function registrarPQRS(payload) {
  return request('/api/PQRS/RegistrarPQRS', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });
}

async function consultarPQRS(codigo) {
  return request(`/api/PQRS/ConsultarPQRS/${encodeURIComponent(codigo)}`, {
    headers: { Accept: 'application/json' }
  });
}

function formatDate(value) {
  if (!value) return '—';
  return new Intl.DateTimeFormat('es-CO', { day: '2-digit', month: '2-digit', year: 'numeric' }).format(new Date(value));
}

function daysRemaining(value) {
  if (!value) return '—';
  return Math.ceil((new Date(value) - new Date()) / 86400000);
}

function statusClass(value) {
  const status = getStatusClass(value);
  return status || 'yellow';
}

async function loadDashboard() {
  const user = getSessionUser();
  if (!user) return;

  const firstName = (user.nombreCompleto || user.name || 'usuario').split(' ')[0];
  const initial = firstName.charAt(0).toUpperCase();
  $('#dashboardGreeting').textContent = `Bienvenida, ${user.nombreCompleto || user.name || 'usuario'}`;
  $('#sidebarName').textContent = user.nombreCompleto || user.name || 'Usuario';
  $('#dashboardAvatar').textContent = initial;
  $('#dashboardAvatarTop').textContent = initial;

  const rows = $('#dashboardRows');
  rows.innerHTML = '<tr><td colspan="7" class="table-loading">Cargando solicitudes asignadas…</td></tr>';
  try {
    const items = await request(`/api/PQRS/ObtenerPQRSFuncionario/${user.usuarioId || user.solicitanteId}`);
    const normalized = Array.isArray(items) ? items : [];
    const inProgress = normalized.filter((item) => getStatusClass(item.estado) === 'yellow').length;
    const answered = normalized.filter((item) => getStatusClass(item.estado) === 'green').length;
    const due = normalized.filter((item) => {
      const days = daysRemaining(item.fechaVencimiento);
      return typeof days === 'number' && days >= 0 && days <= 3 && getStatusClass(item.estado) !== 'green';
    }).length;
    $('#metricAssigned').textContent = normalized.length;
    $('#metricProgress').textContent = inProgress;
    $('#metricDue').textContent = due;
    $('#metricAnswered').textContent = answered;

    rows.innerHTML = normalized.length ? normalized.map((item) => {
      const days = daysRemaining(item.fechaVencimiento);
      const state = normalText(item.estado, 'En proceso');
      return `<tr><td>${normalText(item.codigoRadicado)}</td><td>${normalText(item.tipoPQRS)}</td><td>${normalText(item.asunto)}</td><td>${formatDate(item.fechaRadicacion)}</td><td><span class="table-status ${statusClass(state)}">${statusIcon(statusClass(state))}${state}</span></td><td>${days === '—' ? days : `${days} días`}</td><td><button class="table-action" title="Ver solicitud"><svg class="nav-icon" viewBox="0 0 24 24"><path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7-10-7-10-7Z"/><circle cx="12" cy="12" r="3"/></svg></button></td></tr>`;
    }).join('') : '<tr><td colspan="7" class="table-loading">No tienes PQRS asignadas en este momento.</td></tr>';
  } catch (error) {
    rows.innerHTML = `<tr><td colspan="7" class="table-loading">${error.message}</td></tr>`;
  }
}

async function loadMyRequests() {
  const user = getSessionUser();
  if (!user) return;

  const rows = $('#myRequestsRows');
  rows.innerHTML = '<tr><td colspan="6" class="table-loading">Cargando tus solicitudes…</td></tr>';
  try {
    const items = await request(`/api/PQRS/ObtenerPQRSSolicitante/${user.usuarioId || user.solicitanteId}`);
    const normalized = Array.isArray(items) ? items : [];

    rows.innerHTML = normalized.length ? normalized.map((item) => {
      const state = normalText(item.estado, 'En proceso');
      return `<tr><td>${normalText(item.codigoRadicado)}</td><td>${normalText(item.tipoPQRS)}</td><td>${normalText(item.asunto)}</td><td>${formatDate(item.fechaRadicacion)}</td><td><span class="table-status ${statusClass(state)}">${statusIcon(statusClass(state))}${state}</span></td><td>${normalText(item.respuestaFinal, 'Sin respuesta aún')}</td></tr>`;
    }).join('') : '<tr><td colspan="6" class="table-loading">Todavía no has radicado ninguna solicitud.</td></tr>';
  } catch (error) {
    rows.innerHTML = `<tr><td colspan="6" class="table-loading">${error.message}</td></tr>`;
  }
}

const STATUS_ICONS = {
  green: '<svg viewBox="0 0 24 24"><path d="M5 13l4 4L19 7"/></svg>',
  red: '<svg viewBox="0 0 24 24"><path d="M12 4 2 20h20L12 4Z"/><path d="M12 10v4M12 17v.01"/></svg>',
  yellow: '<svg viewBox="0 0 24 24"><circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/></svg>'
};

function statusIcon(cssClass) {
  return STATUS_ICONS[cssClass] || '';
}

function getStatusClass(value) {
  const status = (value || '').toLocaleLowerCase('es');
  if (status.includes('resuelt') || status.includes('cerrad')) return 'green';
  if (status.includes('venc') || status.includes('urgent')) return 'red';
  if (status.includes('proceso') || status.includes('asignad') || status.includes('gest')) return 'yellow';
  return '';
}

function normalText(value, fallback = '—') {
  return value === null || value === undefined || value === '' ? fallback : String(value);
}

function renderResult(dto) {
  $('#rCodigo').textContent = normalText(dto.codigoRadicado);
  $('#rTipo').textContent = normalText(dto.tipoPQRS);
  $('#rCiudad').textContent = normalText(dto.ciudad);
  $('#rAsunto').textContent = normalText(dto.asunto);
  $('#rDescripcion').textContent = normalText(dto.descripcion, 'No se registró una descripción adicional.');
  $('#rRespuesta').textContent = normalText(dto.respuestaFinal, 'Aún no hay una respuesta final para esta solicitud.');

  const badge = $('#rEstado');
  const statusClass = getStatusClass(dto.estado);
  badge.className = `status-badge ${statusClass}`;
  badge.textContent = normalText(dto.estado, 'Radicada');

  const isComplete = statusClass === 'green';
  $('#progressLine')?.classList.toggle('complete', isComplete);
  $('#progressEnd')?.classList.toggle('complete', isComplete);
  const progressLabel = $('#progressLabel');
  if (progressLabel) progressLabel.textContent = isComplete ? 'Resuelta' : 'En gestión';
}

async function pingApi() {
  try {
    const response = await fetch(`${API_BASE}/swagger/v1/swagger.json`);
    if (!response.ok) throw new Error();
    statusChip.className = 'api-status available';
    statusChip.textContent = '● Servicio disponible';
  } catch {
    statusChip.className = 'api-status offline';
    statusChip.textContent = '● Servicio no disponible';
  }
}

function bindCounter(input, counter) {
  const update = () => { counter.textContent = input.value.length; };
  input.addEventListener('input', update);
  update();
}

bindCounter($('#asunto'), $('#subjectCount'));
bindCounter($('#descripcion'), $('#descriptionCount'));

let radicarStep = 1;
const registerNextBtn = $('#registerNextBtn');
const registerBackBtn = $('#registerBackBtn');

function stepFields(step) {
  return step === 1 ? [$('#tipoPQRS'), $('#asunto'), $('#ciudad')] : [$('#descripcion')];
}

function validateRadicarStep(step) {
  return stepFields(step).every((field) => field.reportValidity());
}

function showRadicarStep(step) {
  radicarStep = step;
  document.querySelectorAll('.radicar-step').forEach((el) => {
    el.hidden = Number(el.dataset.step) !== step;
  });
  document.querySelectorAll('#radicarSteps li').forEach((li) => {
    li.classList.toggle('active', Number(li.dataset.step) === step);
  });
  registerBackBtn.hidden = step === 1;
  registerNextBtn.hidden = step === 3;
  registerButton.hidden = step !== 3;
  if (step === 3) {
    $('#summaryTipo').textContent = normalText($('#tipoPQRS').value.trim());
    $('#summaryCiudad').textContent = normalText($('#ciudad').value.trim());
    $('#summaryAsunto').textContent = normalText($('#asunto').value.trim());
    $('#summaryDescripcion').textContent = normalText($('#descripcion').value.trim(), 'Sin descripción adicional.');
  }
}

function resetRadicarWizard() {
  clearAlert(registerAlert);
  showRadicarStep(1);
}

registerNextBtn.addEventListener('click', () => {
  if (!validateRadicarStep(radicarStep)) return;
  showRadicarStep(radicarStep + 1);
});

registerBackBtn.addEventListener('click', () => {
  showRadicarStep(radicarStep - 1);
});

$('#registerForm').addEventListener('submit', async (event) => {
  event.preventDefault();
  const form = event.currentTarget;

  if (radicarStep !== 3) {
    if (validateRadicarStep(radicarStep)) showRadicarStep(radicarStep + 1);
    return;
  }

  clearAlert(registerAlert);

  const payload = {
    solicitanteId: Number($('#solicitanteId').value),
    tipoPQRS: $('#tipoPQRS').value.trim(),
    ciudad: $('#ciudad').value.trim(),
    asunto: $('#asunto').value.trim(),
    descripcion: $('#descripcion').value.trim() || null
  };

  try {
    setLoading(registerButton, true, 'Enviando…');
    const created = await registrarPQRS(payload);
    const code = created?.codigoRadicado;
    setAlert(registerAlert, 'ok', code
      ? `Tu solicitud fue radicada correctamente. Conserva el código ${code} para consultar su avance.`
      : 'Tu solicitud fue radicada correctamente.');
    form.reset();
    $('#subjectCount').textContent = '0';
    $('#descriptionCount').textContent = '0';
    showRadicarStep(1);
    if (code) {
      $('#codigoRadicado').value = code;
      $('#seguimiento').scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
  } catch (error) {
    setAlert(registerAlert, 'error', error.message);
  } finally {
    setLoading(registerButton, false);
  }
});

$('#consultBtn').addEventListener('click', async () => {
  clearAlert(consultAlert);
  result.hidden = true;
  const code = $('#codigoRadicado').value.trim();
  if (!code) {
    setAlert(consultAlert, 'error', 'Ingresa el código de radicado para continuar.');
    return;
  }

  try {
    const dto = await consultarPQRS(code);
    renderResult(dto);
    result.hidden = false;
  } catch (error) {
    setAlert(consultAlert, 'error', error.message);
  }
});

$('#codigoRadicado').addEventListener('keydown', (event) => {
  if (event.key === 'Enter') $('#consultBtn').click();
});

document.querySelectorAll('[data-go]').forEach((button) => {
  button.addEventListener('click', () => showView(button.dataset.go));
});

loginButton.addEventListener('click', () => {
  const user = getSessionUser();
  if (!user) {
    showView('login');
    return;
  }
  // Si ya estamos en el dashboard, ir al inicio; si no, ir al dashboard
  if (!dashboardView.hidden) {
    showView('home');
  } else {
    showView('dashboard');
  }
});

$('#loginForm').addEventListener('submit', async (event) => {
  event.preventDefault();
  if (!event.currentTarget.reportValidity()) return;
  const email = $('#loginEmail').value.trim();
  try {
    const profile = await request(`/api/usuarios/por-correo/${encodeURIComponent(email)}`);
    sessionStorage.setItem('pqrs-user', JSON.stringify(profile));
    updateSessionUi();
    showView('dashboard');
  } catch (error) {
    window.alert(error.message);
  }
});

$('#accountForm').addEventListener('submit', (event) => {
  event.preventDefault();
  if (!event.currentTarget.reportValidity()) return;
  sessionStorage.setItem('pqrs-user', JSON.stringify({
    name: $('#accountName').value.trim(),
    email: $('#accountEmail').value.trim(),
    solicitanteId: 1
  }));
  updateSessionUi();
  showView('dashboard');
});

$('#refreshDashboard').addEventListener('click', loadDashboard);
$('#refreshMyRequests').addEventListener('click', loadMyRequests);
$('#logoutButton').addEventListener('click', () => {
  sessionStorage.removeItem('pqrs-user');
  updateSessionUi();
  showView('home');
});

document.querySelectorAll('.main-nav a').forEach((link) => {
  link.addEventListener('click', (event) => {
    event.preventDefault();
    const target = link.getAttribute('href');
    if (target === '#radicar') {
      showView('radicar');
      return;
    }
    showPublicSection(target);
  });
});

document.querySelectorAll('.portal-view .brand[href="#inicio"]').forEach((link) => {
  link.addEventListener('click', (event) => {
    event.preventDefault();
    showPublicSection('#inicio');
  });
});

const savedView = sessionStorage.getItem('pqrs-view');
showView(savedView && savedView !== 'login' && savedView !== 'register' ? savedView : 'home');
pingApi();
