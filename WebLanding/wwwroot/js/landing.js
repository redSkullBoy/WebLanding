(() => {
  'use strict';

  // Yandex.Metrika goals. If the counter is blocked or not loaded, nothing happens.
  const reachGoal = (goal) => {
    if (typeof window.ym === 'function') window.ym(114982206, 'reachGoal', goal);
  };

  const modal = document.getElementById('bookingModal');
  const form = document.getElementById('bookingForm');
  const success = document.getElementById('formSuccess');
  const menuToggle = document.querySelector('.menu-toggle');
  const mainNav = document.getElementById('mainNav');
  const toast = document.getElementById('toast');
  const lightbox = document.getElementById('lightbox');
  let lastFocusedElement = null;
  let toastTimer = null;

  const openModal = () => {
    if (!modal) return;
    if (form && success) {
      form.hidden = false;
      success.hidden = true;
    }
    lastFocusedElement = document.activeElement;
    modal.classList.add('is-open');
    modal.setAttribute('aria-hidden', 'false');
    document.body.classList.add('modal-open');
    reachGoal('modal_open');
    window.setTimeout(() => modal.querySelector('input[name="name"]')?.focus(), 80);
  };

  const closeModal = () => {
    if (!modal) return;
    modal.classList.remove('is-open');
    modal.setAttribute('aria-hidden', 'true');
    document.body.classList.remove('modal-open');
    lastFocusedElement?.focus?.();
  };

  const setService = (service) => {
    const select = form?.querySelector('select[name="service"]');
    if (!select) return;
    const match = [...select.options].find((option) => option.value === service);
    select.value = match ? match.value : '';
  };

  document.querySelectorAll('[data-open-modal], .js-open-modal').forEach((button) => {
    button.addEventListener('click', () => {
      setService(button.dataset.service);
      openModal();
    });
  });

  // Tiles look clickable, so they open the booking form with the service preselected.
  document.querySelectorAll('.service-tile[data-service]').forEach((tile) => {
    const bookService = () => {
      setService(tile.dataset.service);
      openModal();
    };
    tile.addEventListener('click', bookService);
    tile.addEventListener('keydown', (event) => {
      if (event.key === 'Enter' || event.key === ' ') {
        event.preventDefault();
        bookService();
      }
    });
  });
  document.querySelectorAll('[data-close-modal]').forEach((button) => {
    button.addEventListener('click', closeModal);
  });

  // Mobile navigation
  menuToggle?.addEventListener('click', () => {
    const expanded = menuToggle.getAttribute('aria-expanded') === 'true';
    menuToggle.setAttribute('aria-expanded', String(!expanded));
    menuToggle.setAttribute('aria-label', expanded ? 'Открыть меню' : 'Закрыть меню');
    mainNav?.classList.toggle('is-open', !expanded);
  });
  mainNav?.querySelectorAll('a').forEach((link) => {
    link.addEventListener('click', () => {
      mainNav.classList.remove('is-open');
      menuToggle?.setAttribute('aria-expanded', 'false');
      menuToggle?.setAttribute('aria-label', 'Открыть меню');
    });
  });

  // Phone input: Russian mask plus a check that the number is complete.
  const phoneInput = form?.querySelector('input[name="phone"]');
  const PHONE_ERROR = 'Введите номер полностью: +7 (___) ___-__-__';
  const phoneDigits = (value) => value.replace(/\D/g, '');
  const isValidPhone = (value) => phoneDigits(value).length === 11;

  const formatPhone = (value) => {
    let digits = phoneDigits(value);
    if (!digits) return '';
    if (digits.startsWith('8')) digits = `7${digits.slice(1)}`;
    if (!digits.startsWith('7')) digits = `7${digits}`;
    digits = digits.slice(0, 11);
    let result = '+7';
    if (digits.length > 1) result += ` (${digits.slice(1, 4)}`;
    if (digits.length >= 4) result += ')';
    if (digits.length > 4) result += ` ${digits.slice(4, 7)}`;
    if (digits.length > 7) result += `-${digits.slice(7, 9)}`;
    if (digits.length > 9) result += `-${digits.slice(9, 11)}`;
    return result;
  };

  phoneInput?.addEventListener('input', () => {
    phoneInput.value = formatPhone(phoneInput.value);
    phoneInput.setCustomValidity('');
  });

  phoneInput?.addEventListener('blur', () => {
    phoneInput.setCustomValidity(
      phoneInput.value && !isValidPhone(phoneInput.value) ? PHONE_ERROR : ''
    );
  });

  // Submit booking form to ASP.NET Core MVC backend
  form?.addEventListener('submit', async (event) => {
    event.preventDefault();
    if (phoneInput) {
      phoneInput.setCustomValidity(
        phoneInput.value && !isValidPhone(phoneInput.value) ? PHONE_ERROR : ''
      );
    }
    if (!form.reportValidity()) return;

    const submitButton = form.querySelector('.form-submit');
    const originalHtml = submitButton ? submitButton.innerHTML : '';
    if (submitButton) {
      submitButton.disabled = true;
      submitButton.textContent = 'Отправка...';
    }

    try {
      const formData = new FormData(form);
      // Checkbox sends "on" when checked; ASP.NET Core model binder expects "true"/"false"
      const consentCheckbox = form.querySelector('input[name="consent"]');
      formData.set('consent', consentCheckbox?.checked ? 'true' : 'false');

      const response = await fetch(form.action || '/api/booking', {
        method: 'POST',
        body: formData
      });

      const data = await response.json().catch(() => null);
      if (!response.ok || !data?.success) {
        showToast(data?.message || 'Не удалось отправить заявку. Попробуйте ещё раз.');
        return;
      }

      form.reset();
      closeModal();
      showToast('✓ Заявка успешно отправлена! Мы свяжемся с вами в ближайшее время.', 'success');
      reachGoal('form_submit');
    } catch {
      showToast('Ошибка соединения с сервером. Попробуйте позже.');
    } finally {
      if (submitButton) {
        submitButton.disabled = false;
        submitButton.innerHTML = originalHtml;
      }
    }
  });

  // FAQ: only one answer stays expanded at a time.
  const accordion = document.querySelector('[data-accordion]');
  accordion?.querySelectorAll('details').forEach((item) => {
    item.addEventListener('toggle', () => {
      if (!item.open) return;
      accordion.querySelectorAll('details[open]').forEach((other) => {
        if (other !== item) other.open = false;
      });
    });
  });

  // Gallery lightbox
  const closeLightbox = () => {
    if (!lightbox) return;
    lightbox.classList.remove('is-open');
    lightbox.setAttribute('aria-hidden', 'true');
    document.body.classList.remove('modal-open');
  };
  document.querySelectorAll('.gallery-item').forEach((item) => {
    item.addEventListener('click', () => {
      if (!lightbox) return;
      const image = lightbox.querySelector('img');
      image.src = item.dataset.image;
      image.alt = item.dataset.alt || '';
      lightbox.querySelector('.lightbox-caption').textContent = item.dataset.alt || '';
      lightbox.classList.add('is-open');
      lightbox.setAttribute('aria-hidden', 'false');
      document.body.classList.add('modal-open');
      lightbox.querySelector('.lightbox-close')?.focus();
    });
  });
  lightbox?.querySelector('.lightbox-close')?.addEventListener('click', closeLightbox);
  lightbox?.addEventListener('click', (event) => {
    if (event.target === lightbox) closeLightbox();
  });

  // Close overlays with Escape and keep keyboard navigation usable.
  document.addEventListener('keydown', (event) => {
    if (event.key === 'Escape') {
      closeModal();
      closeLightbox();
      mainNav?.classList.remove('is-open');
      menuToggle?.setAttribute('aria-expanded', 'false');
    }
    if (event.key === 'Tab' && modal?.classList.contains('is-open')) {
      const focusable = [...modal.querySelectorAll('button:not([disabled]), input:not([disabled]), select:not([disabled]), textarea:not([disabled]), a[href]')]
        .filter((element) => element.offsetParent !== null);
      if (!focusable.length) return;
      const first = focusable[0];
      const last = focusable[focusable.length - 1];
      if (event.shiftKey && document.activeElement === first) {
        event.preventDefault(); last.focus();
      } else if (!event.shiftKey && document.activeElement === last) {
        event.preventDefault(); first.focus();
      }
    }
  });

  // Privacy policy placeholder: link the real policy page before publishing.
  document.querySelectorAll('[data-privacy]').forEach((link) => {
    link.addEventListener('click', (event) => {
      event.preventDefault();
      showToast('Добавьте ссылку на опубликованную политику конфиденциальности.');
    });
  });

  // Track phone calls and outbound visits to the main site as Metrika goals.
  document.addEventListener('click', (event) => {
    const link = event.target.closest?.('a[href]');
    if (!link) return;
    const href = link.getAttribute('href') || '';
    if (href.startsWith('tel:')) {
      reachGoal('phone_click');
      return;
    }
    if (/^https?:\/\//i.test(href) && link.target === '_blank') {
      reachGoal('site_link_click');
    }
  });

  function showToast(message, variant = '') {
    if (!toast) return;
    toast.textContent = message;
    toast.classList.remove('is-success');
    if (variant === 'success') toast.classList.add('is-success');
    toast.classList.add('is-visible');
    window.clearTimeout(toastTimer);
    toastTimer = window.setTimeout(() => toast.classList.remove('is-visible', 'is-success'), 4500);
  }
})();
