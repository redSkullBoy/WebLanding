// Скрипты страницы «Заявки» (Views/Admin/Index.cshtml).
(function () {
  'use strict';

  // Подтверждение удаления: <form data-confirm="Текст вопроса?">
  document.addEventListener('submit', function (event) {
    var message = event.target && event.target.dataset ? event.target.dataset.confirm : null;
    if (message && !window.confirm(message)) {
      event.preventDefault();
    }
  });
})();
