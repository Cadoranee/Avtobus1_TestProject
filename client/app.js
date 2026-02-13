const API = '';
const tbody = document.getElementById('tbody');
const form = document.getElementById('form');
const inputUrl = document.getElementById('inputUrl');
const message = document.getElementById('message');
const editDialog = document.getElementById('editDialog');
const editUrl = document.getElementById('editUrl');
const editSave = document.getElementById('editSave');
const editCancel = document.getElementById('editCancel');

let editingId = null;
let links = [];

function showMsg(text, isError = false) {
  message.textContent = text;
  message.className = 'message' + (text ? (isError ? ' error' : ' ok') : '');
}

function formatDate(iso) {
  const d = new Date(iso);
  return d.toLocaleString('ru-RU');
}

async function load() {
  try {
    const r = await fetch(API + '/api/links');
  const list = r.ok ? await r.json() : [];
  links = list;
  if (list.length === 0) {
      tbody.innerHTML = '<tr><td colspan="5">Нет ссылок</td></tr>';
      tbody.classList.add('empty');
      return;
    }
  tbody.classList.remove('empty');
  tbody.innerHTML = list.map(item => `
    <tr data-id="${item.id}">
      <td><a href="${item.longUrl}" target="_blank" rel="noopener">${item.longUrl}</a></td>
      <td><a href="${item.shortUrl}" target="_blank" rel="noopener">${item.shortUrl}</a></td>
      <td>${formatDate(item.createdAt)}</td>
      <td>${item.clickCount}</td>
      <td>
        <div class="actions">
          <button type="button" class="edit" data-id="${item.id}">Редактировать</button>
          <button type="button" class="delete" data-id="${item.id}">Удалить</button>
        </div>
      </td>
    </tr>
  `).join('');
  tbody.querySelectorAll('.edit').forEach(btn => {
    btn.addEventListener('click', () => {
      const item = links.find(x => x.id === btn.dataset.id);
      if (item) openEdit(item.id, item.longUrl);
    });
  });
  tbody.querySelectorAll('.delete').forEach(btn => {
    btn.addEventListener('click', () => remove(btn.dataset.id));
  });
  } catch (e) {
    showMsg('Ошибка загрузки: ' + e.message, true);
  }
}

form.addEventListener('submit', async (e) => {
  e.preventDefault();
  const url = inputUrl.value.trim();
  if (!url) return;
  showMsg('');
  try {
    const r = await fetch(API + '/api/shorten', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ url })
    });
    const data = await r.json().catch(() => ({}));
    if (!r.ok) {
      showMsg(data.error || 'Ошибка создания', true);
      return;
    }
    showMsg('Ссылка создана');
    inputUrl.value = '';
    load();
  } catch (e) {
    showMsg('Ошибка: ' + e.message, true);
  }
});

function openEdit(id, url) {
  editingId = id;
  editUrl.value = url;
  editDialog.showModal();
}
editCancel.addEventListener('click', () => {
  editDialog.close();
  editingId = null;
});
editDialog.querySelector('form').addEventListener('submit', async (e) => {
  e.preventDefault();
  if (!editingId) return;
  const url = editUrl.value.trim();
  if (!url) return;
  try {
    const r = await fetch(API + '/api/links/' + editingId, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ url })
    });
    if (!r.ok) {
      const data = await r.json().catch(() => ({}));
      showMsg(data.error || 'Ошибка сохранения', true);
      return;
    }
    showMsg('Сохранено');
    editDialog.close();
    editingId = null;
    load();
  } catch (e) {
    showMsg('Ошибка: ' + e.message, true);
  }
});

async function remove(id) {
  if (!confirm('Удалить ссылку?')) return;
  try {
    const r = await fetch(API + '/api/links/' + id, { method: 'DELETE' });
    if (r.ok || r.status === 204) {
      showMsg('Удалено');
      load();
    } else {
      const data = await r.json().catch(() => ({}));
      showMsg(data.error || 'Ошибка удаления', true);
    }
  } catch (e) {
    showMsg('Ошибка: ' + e.message, true);
  }
}

const POLL_INTERVAL_MS = 5000;

load();
setInterval(load, POLL_INTERVAL_MS);
