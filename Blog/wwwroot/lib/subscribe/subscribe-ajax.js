// Відправка форм з атрибутом data-ajax="true" без перезавантаження сторінки.
// Працює так само, як jquery.unobtrusive-ajax для наших атрибутів:
//   data-ajax-update  — елемент, куди вставити відповідь сервера;
//   data-ajax-loading — елемент, який показується під час запиту.
// Обробник вішається один раз на document, тому повторне підключення скрипта не шкодить.
(function () {
    if (window.__subscribeAjaxReady) return;
    window.__subscribeAjaxReady = true;

    document.addEventListener('submit', async function (e) {
        const form = e.target;
        if (!(form instanceof HTMLFormElement) || form.dataset.ajax !== 'true') return;
        e.preventDefault();

        const update = form.dataset.ajaxUpdate ? document.querySelector(form.dataset.ajaxUpdate) : null;
        const loading = form.dataset.ajaxLoading ? document.querySelector(form.dataset.ajaxLoading) : null;
        const button = form.querySelector('[type="submit"]');

        if (loading) loading.style.display = '';
        if (button) button.disabled = true;

        try {
            const response = await fetch(form.action, {
                method: (form.method || 'post').toUpperCase(),
                body: new FormData(form), // містить і __RequestVerificationToken
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });
            const text = await response.text();
            if (update) update.textContent = response.ok ? text : 'Помилка ' + response.status + '. Спробуйте пізніше.';
            if (response.ok) form.reset();
        } catch (err) {
            if (update) update.textContent = 'Не вдалося зʼєднатися з сервером.';
        } finally {
            if (loading) loading.style.display = 'none';
            if (button) button.disabled = false;
        }
    });
})();
