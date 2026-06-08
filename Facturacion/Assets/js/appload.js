if (typeof jQuery !== "undefined") {
    $(document).ready(function() {
        // Quitar cache
        $.ajaxSetup({ cache: false });

        //Vaciar formulario
        $('.ap-btn-reset').on('click', function(mevent) {
            mevent.preventDefault();
            $(this).parents('form').clearForm();
        });

        //Se oculta la capa para mostrar los errores en las pantallas popup
        $('.popup-error').hide();

        //Autocomplete
        $('.form-autocomplete').each(function() {
            $(this).listAutocomplete();
        });

        //Asignar a rel lo que hay en href
        $('.btn-to-rel').each(function() {
            $(this).attr('rel', $(this).attr('href')).removeAttr('href');
        });

        //Para que los formulario que tenga esta clase se muestren ocultos al cargar la página
        $('.form-hide').each(function() {
            $(this).css('display', 'none');
        });

        //Forzar la ejecución del onchange asociado a un elemento cuando se carga la página
        $('.exe-change').each(function() {
            $(this).trigger('change');
        });

        //Datepicker
        $.fn.datepicker.dates['es'] = {
            days: txtDaysOfWeek,
            daysShort: txtDaysOfWeekMin,
            daysMin: txtDaysOfWeekMin,
            months: txtMonths,
            monthsShort: txtMonthsMin,
            today: txtToday,
            clear: txtClear,
            format: "dd/mm/yyyy",
            titleFormat: "MM yyyy",
            weekStart: 1
        };
        $('.date-picker').each(function() {
            $(this).parent().attr('id', 'p' + $(this).attr('id'));
            $(this).datepicker({
                format: 'dd/mm/yyyy',
                language: 'es',
                container: '#' + $(this).parent().attr('id'),
                autoclose: true,
                orientation: "left"
            });
        });

        // se usa en las tablas para que no hagan scroll  y este siempre visible
        $('.overflow-date-picker').datepicker({
            rtl: Metronic.isRTL(),
            autoclose: true,
            format: 'dd/mm/yyyy',
            language: 'es',
        });

        // se usa en las tablas para que no hagan scroll  y este siempre visible
        $('.bottom-date-picker').each(function () {
            $(this).parent().attr('id', 'p' + $(this).attr('id'));
            $(this).datepicker({
                format: 'dd/mm/yyyy',
                language: 'es',
                container: '#' + $(this).parent().attr('id'),
                autoclose: true,
                orientation: "left top"
            });
        });


        // Timepicker
        // 24 horas
        $('.timepicker-24').timepicker({
            autoclose: true,
            minuteStep: 5,
            showSeconds: false,
            showMeridian: false
        });
        // Botón que acompaña
        $('.timepicker-button').parent('.input-group').on('click', '.input-group-btn', function (e) {
            e.preventDefault();
            $(this).parent('.input-group').find('.timepicker-button').timepicker('showWidget');
        });
        // Fecha y hora
        $('.timepicker').each(function () {
            $(this).parent().attr('id', 'p' + $(this).attr('id'));
            $(this).timepicker({
                format: 'dd/mm/yyyy',
                language: 'es',
                container: '#' + $(this).parent().attr('id'),
                autoclose: true,
                showMeridian: false,
                minuteStep: 1
            });
        });

        $.fn.datetimepicker.dates['es'] = {
            days: txtDaysOfWeek,
            daysShort: txtDaysOfWeekMin,
            daysMin: txtDaysOfWeekMin,
            months: txtMonths,
            monthsShort: txtMonthsMin,
            today: txtToday,
            clear: txtClear,
            format: "dd/mm/yyyy",
            titleFormat: "MM yyyy",
            weekStart: 1,
            meridiem: []
        };
        $('.datetimepicker').each(function () {
            $(this).parent().attr('id', 'p' + $(this).attr('id'));
            $(this).datetimepicker({
                format: 'dd/mm/yyyy hh:ii',
                container: '#' + $(this).parent().attr('id'),
                autoclose: true,
                orientation: "left",
                language: 'es'
            });
        });

        // Selectores
        $('.select-multiple').select2({
            placeholder: txtSelected,
            allowClear: true,
            language: 'es'
        });

        // Paginación con ajax
        $('#_ListCountries .page-ajax').off('click').on('click', function(mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });
        $('#_ListProvinces .page-ajax').off('click').on('click', function(mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });

        $('#_ListTowns .page-ajax').off('click').on('click', function(mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });

        $('#_ListBorrowers .page-ajax').off('click').on('click', function(mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });

        $('#_ListAssingmentBorrowers .page-ajax').off('click').on('click', function (mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });
        
        $('#_ListPropertyRegistrations .page-ajax').off('click').on('click', function (mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });
        $('#_ListTableHistoricalValues .page-ajax').off('click').on('click', function (mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });
        
        $('#_ListTablePromotions .page-ajax').off('click').on('click', function (mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });

        $('#_ListTableUsers .page-ajax').off('click').on('click', function (mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });

        $('#listTable .page-ajax').off('click').on('click', function (mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });

        $('#_ListTableWarranitesREForPortfolio .page-ajax').off('click').on('click', function (mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });

        $('#incomesWithoutChargeAmortization .page-ajax').off('click').on('click', function (mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });

        $('#incomesChargeAmortizationWithoutTypology .page-ajax').off('click').on('click', function (mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });

        $('#incomesWithTypology .page-ajax').off('click').on('click', function (mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });

        $('#incomesNotApply .page-ajax').off('click').on('click', function (mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });

        $('#micromanagement-pending .page-ajax').off('click').on('click', function (mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });

        $('#micromanagement-completed .page-ajax').off('click').on('click', function (mevent) {
            mevent.preventDefault();
            $(this).ajaxPagination();
        });

        // Buscador por ajax
        $('#ajax-search').off('submit').submit(function(event) {
            event.preventDefault();
            var reload = $('#search-country-reload').val();
            var url = $('#search-country-url').val();
            $(this).ajaxSearch(reload, url);
        });

        $('#ajax-search-provinces').off('submit').submit(function (event) {
            event.preventDefault();
            var reload = $('#search-provinces-reload').val();
            var url = $('#search-provinces-url').val();
            $(this).ajaxSearch(reload, url);
        });

        $('#ajax-search-towns').off('submit').submit(function (event) {
            event.preventDefault();
            var reload = $('#search-towns-reload').val();
            var url = $('#search-towns-url').val();
            $(this).ajaxSearch(reload, url);
        });

        // Títulos de cajas que muestran/ocultan
        $('.title-expand').on('click', function (event) {
            event.preventDefault();
            $($($(this).parent()).siblings('.tools')[0]).find('a.action-expand').trigger('click');
        });

        $('#typePerson').each(function () {
            var selected = $(this).val();
            if (selected === '10') {
                $("#typeIdentityCard option[value=10]").removeClass('hide');
                $("#typeIdentityCard option[value=20]").removeClass('hide');
                $("#typeIdentityCard option[value=30]").addClass('hide');
                $("#typeIdentityCard option[value=40]").removeClass('hide');
                $("#typeIdentityCard option[value=50]").removeClass('hide');
            } else {
                $("#typeIdentityCard option[value=10]").addClass('hide');
                $("#typeIdentityCard option[value=20]").addClass('hide');
                $("#typeIdentityCard option[value=30]").addClass('hide');
                $("#typeIdentityCard option[value=40]").addClass('hide');
                $("#typeIdentityCard option[value=50]").addClass('hide');
            }
        });

        // Mensaje confirmación de la realización del borrado
        $('.info-delete').each(function () {
            var message = $(this).html();
            $(this).remove();
            showMessage(message);
        });

        // initiate layout and plugins (metronic)
        Metronic.init(); // init metronic core components
        Layout.init(); // init current layout
        Demo.init(); // init demo features

        // Nuevo contacto de negociación
        //
        // Mostramos el campo otro contactado si se ha seleccionado
        // 'Otro' en Contactado
        var debtorSelectList = $("#idDebtor");
        var debtorContactSelectList = $("#idDebtorContacts");

        if (debtorSelectList !== undefined && debtorSelectList != null && debtorSelectList.val() === "-1") {
            $("#contactDebtor").addClass("hide");
            $("#otherContacted").removeClass("hide");
        }

        // Activamos el cambio si está seleccionado algún deudor.
        if (debtorSelectList !== undefined && debtorSelectList != null && parseInt(debtorSelectList.val()) > 0 &&
            debtorContactSelectList !== undefined && debtorContactSelectList != null && parseInt(debtorContactSelectList.val()) != -1) {
            $("#idDebtor").change();
        }

        // Activamos el cambio si está seleccionado algún contacto de deudor.
        if (debtorContactSelectList !== undefined && debtorContactSelectList != null /*&& parseInt(debtorContactSelectList.val()) > 0*/) {
            debtorContactSelectList.change();
        }

        $('.del-countries').off('click').on('click', function(e) {
            e.preventDefault();
            var msgConfirm = $(this).attr('data-question');
            var idCountry = $(this).attr('data-id');
            confirmDeleteLoad(this, msgConfirm, '#list-countries', rootJS + 'Locations/_ListCountries/' + idCountry, function() {
                $('#list-provinces').html('');
                $('#list-towns').html('');
            });
        });

        $('.del-provinces').off('click').on('click', function(e) {
            e.preventDefault();
            var msgConfirm = $(this).attr('data-question');
            var idProvince = $(this).attr('data-id');
            confirmDeleteLoad(this, msgConfirm, '#list-provinces', rootJS + 'Locations/_ListProvinces/' + idProvince, function() {
                $('#list-towns').html('');
            });
        });

        // Desactivar en un formulario que se haga submit al hacer enter en un campo
        $('.fnoenter').off('keyup keypress').on('keyup keypress', function (e) {
            var keyCode = e.keyCode || e.which;
            if (keyCode === 13) {
                e.preventDefault();
                return false;
            }
        });

        // Carga del formulario correcta para el sistema de amortización.
        var amortizationSystemSelectList = $('#amortizationSystem');

        if (amortizationSystemSelectList !== undefined && amortizationSystemSelectList != null && amortizationSystemSelectList.val() !== undefined &&
           (amortizationSystemSelectList.val().toLowerCase() === "cuotas constantes" || amortizationSystemSelectList.val().toLowerCase() === "libre postpagable")) {

            $("#editorBasisCalculation").removeClass("hide");
            $("#editorBasisCalculation .form-control").removeAttr("disabled");

            $("#dropDownListBasisCalculation").addClass("hide");
            $("#dropDownListBasisCalculation .form-control").prop('disabled', true);
        } else {
            $("#dropDownListBasisCalculation").removeClass("hide");
            $("#dropDownListBasisCalculation .form-control").removeAttr("disabled");

            $("#editorBasisCalculation").addClass("hide");
            $("#editorBasisCalculation .form-control").prop('disabled', true);
        }

        if (amortizationSystemSelectList !== undefined && amortizationSystemSelectList != null && amortizationSystemSelectList.val() !== undefined &&
           (amortizationSystemSelectList.val().toLowerCase() === "cuotas crecientes")) {

            $("#EditProgression").removeClass("hide");
        } else {
            $("#EditProgression").addClass("hide");
        }
    });

    // Exportación
    $('.btn-toexport').click(function (event) {
        event.preventDefault();
        exportToCsv(this);
    });

    //Elimina el disabled de todos los elementos de un formulario con la clase disababble
    $("#disabableForm").submit(function (event) {
        $('.disababble').each(function () {
            $(this).prop("disabled", false);
        });

    });
}