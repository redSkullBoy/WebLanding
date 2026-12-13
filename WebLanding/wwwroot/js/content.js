// Скрипты страницы «Контент сайта» (Views/Admin/Content.cshtml).
// Подключается через @section Scripts; адрес загрузки передаётся атрибутом data-upload-url на теге <script>.
(function () {
  'use strict';

  var uploadUrl = (document.currentScript && document.currentScript.dataset.uploadUrl) || '/Admin/UploadImage';

  // ---------------------------------------------------------------------------
  // Подтверждение удаления: <form data-confirm="Текст вопроса?">
  // ---------------------------------------------------------------------------
  document.addEventListener('submit', function (event) {
    var message = event.target && event.target.dataset ? event.target.dataset.confirm : null;
    if (message && !window.confirm(message)) {
      event.preventDefault();
    }
  });

  // ---------------------------------------------------------------------------
  // Показ/скрытие полей приоритетной услуги при переключении галочки «Приоритетная».
  // ---------------------------------------------------------------------------
  document.addEventListener('change', function (event) {
    var toggle = event.target;
    if (!toggle || !toggle.matches('[data-featured-toggle]')) return;
    var card = toggle.closest('.content-item');
    var block = card && card.querySelector('[data-featured-fields]');
    if (block) {
      block.hidden = !toggle.checked;
    }
  });

  // ---------------------------------------------------------------------------
  // Аккордеон: открыта только одна панель, выбор запоминается на время сессии.
  // ---------------------------------------------------------------------------
  (function initAccordion() {
    var STORAGE_KEY = 'weblanding.admin.content.accordion';
    var cards = Array.from(document.querySelectorAll('.accordion-card'));
    if (!cards.length) return;

    function openCard(targetCard) {
      cards.forEach(function (card) {
        var isTarget = card === targetCard;
        card.classList.toggle('is-open', isTarget);
        var btn = card.querySelector('.accordion-trigger');
        if (btn) btn.setAttribute('aria-expanded', isTarget ? 'true' : 'false');
      });
      if (targetCard && targetCard.dataset.accordionId) {
        sessionStorage.setItem(STORAGE_KEY, targetCard.dataset.accordionId);
      } else {
        sessionStorage.removeItem(STORAGE_KEY);
      }
    }

    var savedId = sessionStorage.getItem(STORAGE_KEY);
    if (savedId) {
      var savedCard = cards.find(function (c) { return c.dataset.accordionId === savedId; });
      if (savedCard) openCard(savedCard);
    }

    cards.forEach(function (card) {
      var trigger = card.querySelector('.accordion-trigger');
      if (!trigger) return;
      trigger.addEventListener('click', function () {
        var wasOpen = card.classList.contains('is-open');
        openCard(wasOpen ? null : card);
      });
    });
  })();

  // ---------------------------------------------------------------------------
  // Загрузка фото по кнопке «Загрузить»: файл сохраняется в wwwroot/uploads
  // и путь сразу пишется в базу (см. AdminController.UploadImage).
  // ---------------------------------------------------------------------------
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
          if (data.reload) { window.location.reload(); return; }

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
})();
