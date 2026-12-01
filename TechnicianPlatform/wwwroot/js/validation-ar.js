// Arabic texts for the browser-side validation library (jquery.validate).
// These are its built-in messages (for example from type="number", min and step); loaded only when the interface is Arabic.
(function ($) {
    if (!$ || !$.validator) return;
    $.extend($.validator.messages, {
        required: "هذا الحقل مطلوب.",
        remote: "من فضلك صحّح هذا الحقل.",
        email: "البريد الإلكتروني غير صالح.",
        url: "الرابط غير صالح.",
        date: "التاريخ غير صالح.",
        dateISO: "التاريخ غير صالح.",
        number: "من فضلك أدخل رقمًا صحيحًا.",
        digits: "من فضلك أدخل أرقامًا فقط.",
        equalTo: "القيمتان غير متطابقتين.",
        maxlength: $.validator.format("يجب ألا يزيد عن {0} حرف."),
        minlength: $.validator.format("يجب ألا يقل عن {0} حرف."),
        rangelength: $.validator.format("يجب أن يكون بين {0} و {1} حرف."),
        range: $.validator.format("من فضلك أدخل قيمة بين {0} و {1}."),
        max: $.validator.format("من فضلك أدخل قيمة أقل من أو تساوي {0}."),
        min: $.validator.format("من فضلك أدخل قيمة أكبر من أو تساوي {0}."),
        step: $.validator.format("من فضلك أدخل قيمة من مضاعفات {0}.")
    });
})(window.jQuery);
