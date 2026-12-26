// Общие скрипты админ-панели (подключается в Views/Shared/_AdminLayout.cshtml).
(function () {
  'use strict';

  var uploadUrl = (document.currentScript && document.currentScript.dataset.uploadUrl) || '/AdminContent/UploadImage';

  // Подтверждение удаления: <form data-confirm="Текст вопроса?">
  document.addEventListener('submit', function (event) {
    var message = event.target && event.target.dataset ? event.target.dataset.confirm : null;
    if (message && !window.confirm(message)) {
      event.preventDefault();
    }
  });

  // Показ/скрытие полей приоритетной услуги при переключении галочки «Приоритетная».
  document.addEventListener('change', function (event) {
    var toggle = event.target;
    if (!toggle || !toggle.matches('[data-featured-toggle]')) return;
    var card = toggle.closest('.content-item');
    var block = card && card.querySelector('[data-featured-fields]');
    if (block) {
      block.hidden = !toggle.checked;
    }
  });

  // Показ/скрытие паролей и токенов в настройках по кнопке [data-toggle-password].
  document.addEventListener('click', function (event) {
    var btn = event.target && event.target.closest ? event.target.closest('[data-toggle-password]') : null;
    if (!btn) return;
    var input = btn.parentElement && btn.parentElement.querySelector('input');
    if (!input) return;

    if (input.hasAttribute('data-token-input')) {
      var isMasked = input.classList.toggle('is-masked');
      btn.textContent = isMasked ? 'Показать' : 'Скрыть';
      return;
    }

    var isHidden = input.type === 'password';
    input.type = isHidden ? 'text' : 'password';
    btn.textContent = isHidden ? 'Скрыть' : 'Показать';
  });

  // Загрузка фото по кнопке «Загрузить»: файл сохраняется в wwwroot/uploads
  // и путь сразу пишется в базу (см. AdminContentController.UploadImage).
  (function initUploads() {
    var tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');

    document.querySelectorAll('.upload-box').forEach(function (box) {
      var fileInput = box.querySelector('[data-upload-file]');
      var button = box.querySelector('[data-upload-button]');
      var status = box.querySelector('[data-upload-status]');
      if (!fileInput || !button) return;

      function setStatus(text, kind) {
        if (!status) return;
        status.textContent = text;
        status.className = 'upload-status' + (kind ? ' is-' + kind : '');
      }

      button.addEventListener('click', async function () {
        var file = fileInput.files[0];
        if (!file) { setStatus('Сначала выберите файл.', 'error'); return; }

        var fd = new FormData();
        fd.append('__RequestVerificationToken', tokenInput ? tokenInput.value : '');
        fd.append('target', box.dataset.uploadTarget);
        fd.append('id', box.dataset.uploadId || '0');
        fd.append('file', file);
        box.querySelectorAll('[data-upload-field]').forEach(function (field) {
          fd.append(field.dataset.uploadField, field.value);
        });

        button.disabled = true;
        setStatus('Загружаю…');
        try {
          var resp = await fetch(uploadUrl, { method: 'POST', body: fd });
          var data = null;
          try { data = await resp.json(); } catch (e) { /* ответ не JSON */ }

          if (!resp.ok || !data || !data.ok) {
            setStatus((data && data.message) || ('Ошибка загрузки (код ' + resp.status + ').'), 'error');
            return;
          }
          if (data.reload) {
            if (window.__adminSaveScroll) window.__adminSaveScroll();
            window.location.reload();
            return;
          }

          var holder = box.querySelector('[data-upload-preview]')
            || (box.closest('.content-item') && box.closest('.content-item').querySelector('[data-upload-preview]'));
          if (holder) { holder.src = data.path; holder.hidden = false; }
          fileInput.value = '';
          setStatus('Готово ✓ Фото загружено и сохранено.', 'ok');
        } catch (e) {
          setStatus('Нет связи с сервером.', 'error');
        } finally {
          button.disabled = false;
        }
      });
    });
  })();

  // Выпадающий список разделов контента в шапке админки
  (function initAdminDropdown() {
    var dropdowns = document.querySelectorAll('[data-admin-dropdown]');
    if (!dropdowns.length) return;

    function closeAll(except) {
      dropdowns.forEach(function (dd) {
        if (dd === except) return;
        dd.classList.remove('is-open');
        var btn = dd.querySelector('[data-dropdown-toggle]');
        var menu = dd.querySelector('[data-dropdown-menu]');
        if (btn) btn.setAttribute('aria-expanded', 'false');
        if (menu) menu.hidden = true;
      });
    }

    dropdowns.forEach(function (dd) {
      var btn = dd.querySelector('[data-dropdown-toggle]');
      var menu = dd.querySelector('[data-dropdown-menu]');
      if (!btn || !menu) return;

      btn.addEventListener('click', function (e) {
        e.stopPropagation();
        var isOpen = dd.classList.contains('is-open');
        closeAll(dd);
        if (isOpen) {
          dd.classList.remove('is-open');
          btn.setAttribute('aria-expanded', 'false');
          menu.hidden = true;
        } else {
          dd.classList.add('is-open');
          btn.setAttribute('aria-expanded', 'true');
          menu.hidden = false;
        }
      });
    });

    document.addEventListener('click', function (e) {
      if (!e.target.closest('[data-admin-dropdown]')) {
        closeAll(null);
      }
    });

    document.addEventListener('keydown', function (e) {
      if (e.key === 'Escape') {
        closeAll(null);
      }
    });
  })();

  // Сообщения после POST: показываем поверх страницы, чтобы они были видны
  // при восстановлении прокрутки к сохранённому элементу.
  (function initAdminFlash() {
    var alerts = document.querySelectorAll('.admin-main .alert');
    alerts.forEach(function (alert) {
      var isError = alert.classList.contains('alert-danger');
      alert.classList.add('admin-flash');
      alert.setAttribute('role', isError ? 'alert' : 'status');

      var close = document.createElement('button');
      close.type = 'button';
      close.className = 'admin-flash-close';
      close.setAttribute('aria-label', 'Закрыть уведомление');
      close.textContent = '×';
      close.addEventListener('click', function () { alert.remove(); });
      alert.appendChild(close);

      if (!isError) {
        window.setTimeout(function () {
          alert.classList.add('is-leaving');
          window.setTimeout(function () { alert.remove(); }, 250);
        }, 6000);
      }
    });
  })();

  // После POST возвращаемся на то же место страницы (длинные списки услуг/отзывов и т. п.).
  (function initAdminScrollRestore() {
    var pageKey = 'wl-admin-scroll:' + location.pathname;
    var stored = sessionStorage.getItem(pageKey);
    if (stored !== null) {
      sessionStorage.removeItem(pageKey);
      var top = parseInt(stored, 10);
      if (!isNaN(top) && top > 0) {
        window.requestAnimationFrame(function () { window.scrollTo(0, top); });
      }
    }

    window.__adminSaveScroll = function () {
      sessionStorage.setItem(pageKey, String(window.scrollY));
    };

    document.addEventListener('submit', function (event) {
      if (event.defaultPrevented) return;
      var form = event.target;
      if (!form || !form.closest || !form.closest('.admin-main')) return;
      window.__adminSaveScroll();
    });
  })();

  // Предупреждение о несохранённых изменениях перед уходом со страницы.
  (function initDirtyGuard() {
    var dirtyForms = new Set();

    function markDirty(event) {
      var el = event.target;
      if (!el || !el.closest || !el.closest('.admin-main')) return;
      if (el.matches('[data-upload-file]')) return;
      if (el.form) dirtyForms.add(el.form);
    }

    document.addEventListener('input', markDirty);
    document.addEventListener('change', markDirty);

    document.addEventListener('submit', function (event) {
      if (event.defaultPrevented) return;
      if (event.target && dirtyForms.has(event.target)) dirtyForms.delete(event.target);
    });

    window.addEventListener('beforeunload', function (event) {
      if (!dirtyForms.size) return;
      event.preventDefault();
      event.returnValue = '';
    });
  })();

  // Проверка совпадения нового пароля до отправки формы.
  (function initPasswordConfirm() {
    var newPassword = document.getElementById('NewPassword');
    var confirmPassword = document.getElementById('ConfirmPassword');
    if (!newPassword || !confirmPassword) return;

    function checkMatch() {
      var message = confirmPassword.value && confirmPassword.value !== newPassword.value
        ? 'Пароли не совпадают.'
        : '';
      confirmPassword.setCustomValidity(message);
    }

    newPassword.addEventListener('input', checkMatch);
    confirmPassword.addEventListener('input', checkMatch);
  })();
})();
