(() => {
  'use strict';

  // Yandex.Metrika goals (triggered only if window.ym and body[data-metrika-id] are configured).
  const metrikaId = Number(document.body?.dataset?.metrikaId || 0);
  const reachGoal = (goal) => {
    if (metrikaId && typeof window.ym === 'function') window.ym(metrikaId, 'reachGoal', goal);
  };

  const modal = document.getElementById('bookingModal');
  const form = document.getElementById('bookingForm');
  const success = document.getElementById('formSuccess');
  const menuToggle = document.querySelector('.menu-toggle');
  const mainNav = document.getElementById('mainNav');
  const toast = document.getElementById('toast');
  const lightbox = document.getElementById('lightbox');
  const backgroundRegions = [...document.querySelectorAll('.site-header, #main, .site-footer')];
  let lastFocusedElement = null;
  let lightboxLastFocusedElement = null;
  let toastTimer = null;

  const anyOverlayOpen = () => Boolean(
    modal?.classList.contains('is-open') || lightbox?.classList.contains('is-open')
  );

  const syncOverlayState = () => {
    const isOpen = anyOverlayOpen();
    document.body.classList.toggle('modal-open', isOpen);
    backgroundRegions.forEach((region) => region.toggleAttribute('inert', isOpen));
  };

  const openModal = () => {
    if (!modal) return;
    if (form && success) {
      form.hidden = false;
      success.hidden = true;
    }
    lastFocusedElement = document.activeElement;
    clearErrors();
    modal.classList.add('is-open');
    modal.setAttribute('aria-hidden', 'false');
    syncOverlayState();
    reachGoal('modal_open');
    window.setTimeout(() => modal.querySelector('input[name="name"]')?.focus(), 80);
  };

  const closeModal = () => {
    if (!modal || !modal.classList.contains('is-open')) return;
    modal.classList.remove('is-open');
    modal.setAttribute('aria-hidden', 'true');
    syncOverlayState();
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

  // Phone input: Russian mask plus inline validation of the booking form.
  const nameInput = form?.querySelector('input[name="name"]');
  const phoneInput = form?.querySelector('input[name="phone"]');
  const consentInput = form?.querySelector('input[name="consent"]');
  const nameError = document.getElementById('nameError');
  const phoneError = document.getElementById('phoneError');
  const consentError = document.getElementById('consentError');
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

  const setError = (input, errorEl, message) => {
    if (errorEl) {
      errorEl.textContent = message || '';
      errorEl.hidden = !message;
    }
    if (input) {
      input.setAttribute('aria-invalid', message ? 'true' : 'false');
      input.setCustomValidity(message || '');
    }
  };

  const validateName = () => {
    const message = nameInput && !nameInput.value.trim() ? 'Укажите имя.' : '';
    setError(nameInput, nameError, message);
    return !message;
  };

  const validatePhone = () => {
    let message = '';
    if (phoneInput) {
      const value = phoneInput.value.trim();
      if (!value) message = 'Укажите телефон.';
      else if (!isValidPhone(value)) message = PHONE_ERROR;
    }
    setError(phoneInput, phoneError, message);
    return !message;
  };

  const validateConsent = () => {
    const message = consentInput && !consentInput.checked
      ? 'Отметьте согласие на обработку персональных данных.'
      : '';
    setError(consentInput, consentError, message);
    return !message;
  };

  const clearErrors = () => {
    setError(nameInput, nameError, '');
    setError(phoneInput, phoneError, '');
    setError(consentInput, consentError, '');
  };

  const validateBooking = () => {
    const validName = validateName();
    const validPhone = validatePhone();
    const validConsent = validateConsent();
    return validName && validPhone && validConsent;
  };

  phoneInput?.addEventListener('input', () => {
    phoneInput.value = formatPhone(phoneInput.value);
    if (phoneInput.getAttribute('aria-invalid') === 'true') validatePhone();
  });
  phoneInput?.addEventListener('blur', validatePhone);
  nameInput?.addEventListener('blur', validateName);
  nameInput?.addEventListener('input', () => {
    if (nameInput.getAttribute('aria-invalid') === 'true') validateName();
  });
  consentInput?.addEventListener('change', validateConsent);

  // Submit booking form to ASP.NET Core MVC backend
  form?.addEventListener('submit', async (event) => {
    event.preventDefault();
    if (!validateBooking()) {
      const firstInvalid = [nameInput, phoneInput, consentInput]
        .find((input) => input?.getAttribute('aria-invalid') === 'true');
      firstInvalid?.focus();
      return;
    }

    const submitButton = form.querySelector('.form-submit');
    const originalHtml = submitButton ? submitButton.innerHTML : '';
    if (submitButton) {
      submitButton.disabled = true;
      submitButton.textContent = 'Отправка…';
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
      clearErrors();
      closeModal();
      const successMessage = form.dataset.successMessage?.trim()
        || '✓ Заявка успешно отправлена! Мы свяжемся с вами в ближайшее время.';
      showToast(successMessage, 'success');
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
    if (!lightbox || !lightbox.classList.contains('is-open')) return;
    lightbox.classList.remove('is-open');
    lightbox.setAttribute('aria-hidden', 'true');
    syncOverlayState();
    lightboxLastFocusedElement?.focus?.();
  };
  document.querySelectorAll('.gallery-item').forEach((item) => {
    item.addEventListener('click', () => {
      if (!lightbox) return;
      const image = lightbox.querySelector('img');
      image.src = item.dataset.image;
      image.alt = item.dataset.alt || '';
      lightbox.querySelector('.lightbox-caption').textContent = item.dataset.alt || '';
      lightboxLastFocusedElement = item;
      lightbox.classList.add('is-open');
      lightbox.setAttribute('aria-hidden', 'false');
      syncOverlayState();
      window.requestAnimationFrame(() => lightbox.querySelector('.lightbox-close')?.focus());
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
      if (mainNav?.classList.contains('is-open')) {
        mainNav.classList.remove('is-open');
        menuToggle?.setAttribute('aria-expanded', 'false');
        menuToggle?.setAttribute('aria-label', 'Открыть меню');
        menuToggle?.focus();
      }
    }
    if (event.key === 'Tab') {
      const activeOverlay = modal?.classList.contains('is-open')
        ? modal
        : (lightbox?.classList.contains('is-open') ? lightbox : null);
      if (!activeOverlay) return;
      const focusable = [...activeOverlay.querySelectorAll('button:not([disabled]), input:not([disabled]):not([type="hidden"]), select:not([disabled]), textarea:not([disabled]), a[href]')]
        .filter((element) => element.getClientRects().length > 0 && getComputedStyle(element).visibility !== 'hidden');
      if (!focusable.length) {
        event.preventDefault();
        return;
      }
      const first = focusable[0];
      const last = focusable[focusable.length - 1];
      const focusOutside = !activeOverlay.contains(document.activeElement);
      if (event.shiftKey && (document.activeElement === first || focusOutside)) {
        event.preventDefault(); last.focus();
      } else if (!event.shiftKey && (document.activeElement === last || focusOutside)) {
        event.preventDefault(); first.focus();
      }
    }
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
    toast.setAttribute('role', variant === 'success' ? 'status' : 'alert');
    toast.classList.remove('is-success');
    if (variant === 'success') toast.classList.add('is-success');
    toast.classList.add('is-visible');
    window.clearTimeout(toastTimer);
    toastTimer = window.setTimeout(() => toast.classList.remove('is-visible', 'is-success'), 4500);
  }
})();
