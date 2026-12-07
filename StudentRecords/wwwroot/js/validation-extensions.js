// Розширення клієнтської валідації (jQuery Validation + Unobtrusive).
// Підключається у _ValidationScriptsPartial.cshtml ПІСЛЯ бібліотек валідації.
(function ($) {
    if (!$ || !$.validator || !$.validator.unobtrusive) return;

    // Українські повідомлення стандартних правил jQuery Validation
    // (використовуються, коли сервер не передав власного тексту в data-val-*)
    $.extend($.validator.messages, {
        required: "Це поле обов'язкове.",
        email: "Введіть коректну адресу електронної пошти.",
        url: "Введіть коректну URL-адресу.",
        date: "Введіть коректну дату.",
        number: "Введіть число.",
        digits: "Введіть лише цифри.",
        equalTo: "Значення не збігаються.",
        maxlength: $.validator.format("Не більше {0} символів."),
        minlength: $.validator.format("Не менше {0} символів."),
        rangelength: $.validator.format("Від {0} до {1} символів."),
        range: $.validator.format("Значення від {0} до {1}."),
        max: $.validator.format("Значення не більше {0}."),
        min: $.validator.format("Значення не менше {0}."),
        step: $.validator.format("Введіть значення з кроком {0}.")
    });

    // Правило «дата не в майбутньому» для власного атрибута [NotInFuture]
    // (сервер генерує data-val-notinfuture="текст помилки" через IClientModelValidator)
    $.validator.addMethod("notinfuture", function (value, element) {
        if (this.optional(element)) return true;
        // Значення input type="date" має формат yyyy-MM-dd
        var parts = value.split("-");
        if (parts.length !== 3) return false;
        var date = new Date(+parts[0], +parts[1] - 1, +parts[2]);
        var today = new Date();
        today.setHours(0, 0, 0, 0);
        return date <= today;
    });
    $.validator.unobtrusive.adapters.addBool("notinfuture");
})(window.jQuery);
