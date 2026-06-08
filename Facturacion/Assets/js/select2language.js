/**
 * Select2 Spanish translation
 */
(function ($) {
    "use strict";

    $.fn.select2.locales['es'] = {
        formatNoMatches: function () { return txtNotFoundResults; },
        formatInputTooShort: function (input, min) { var n = min - input.length; return txtFormatInputTooShort + ' ' + n; },
        formatInputTooLong: function (input, max) { var n = input.length - max; return txtFormatInputTooLong + ' ' + n; },
        formatSelectionTooBig: function (limit) { return txtFormatSelectionTooBig + ' ' + limit; },
        formatLoadMore: function (pageNumber) { return txtFormatLoadMore; },
        formatSearching: function () { return txtFormatSearching; }
    };

    $.extend($.fn.select2.defaults, $.fn.select2.locales[txtLanguage]);
})(jQuery);
