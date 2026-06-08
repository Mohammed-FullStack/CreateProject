// Muestra un mensaje
function showMessage(message, callback) {
    bootbox.alert({
        message: message,
        buttons: {
            'ok': {
                label: txtBtnOk,
                className: 'btn btn-md blue'
            }
        },
        callback: function () {
            if ((typeof callback != "undefined") && (callback != null)) {
                callback();
            }
        }
    });
}

// Muestra una ventana con un mensaje de confirmación
function showConfirm(message, callback) {
    bootbox.confirm({
        message: message,
        buttons: {
            'cancel': {
                label: txtBtnCancel,
                className: 'btn btn-md primary'
            },
            'confirm': {
                label: txtBtnOk,
                className: 'btn btn-md blue'
            }
        },
        callback: function (e) {
            if (e && ((typeof callback != "undefined") && (callback != null))) {
                callback();
            }
        }
    });
}

// Confirmación de borrado de un elemento
function confirmDelete(element, message) {
    var action = $(element).attr('href');
    if (!action) action = $(element).attr('rel');
    showConfirm(message, function () {
        $(location).attr('href', action);
    });
}


// Confirmación de borrado de un elemento y recarga de contenido
function confirmDeleteLoad(element, message, eLoad, eUrl, callback) {
    var action = $(element).attr('href');
    if (!action) action = $(element).attr('rel');
    showConfirm(message, function () {
        $.ajax({
            url: action,
            complete: function() {
                $(eLoad).load(eUrl, function() {
                });
                if ((typeof callback != 'undefined') && (callback != null) && (callback != '')) {
                    callback();
                }
            }
        });
    });
}

// Confirmación de borrado de un elemento y recarga de contenido
function confirmDeleteLoadActivos(urlActualizarResumen, element, message, eLoad, eUrl, callback) {
    var action = $(element).attr('href');
    if (!action) action = $(element).attr('rel');
    showConfirm(message, function () {
        $.ajax({
            url: action,
            async: false,
            dataType: "json",
            primary: function (data) {
                //alert(data.primary);
                if (data.primary == "False")
                {
                    showMessage(data.Message);
                }
            },
            complete: function () {
                $(eLoad).load(eUrl, function () {
                    $.ajax({
                        type: "POST",
                        url: urlActualizarResumen,
                        contentType: false,
                        processData: false,
                        primary: function (result) {
                            $("#ResumenActivo").html('');
                            $("#ResumenActivo").html(result);
                        },
                        error: function () {
                            alert('error');
                        }
                    });
                });
                if ((typeof callback != 'undefined') && (callback != null) && (callback != '')) {
                    callback();
                }                
            }            
        });
    });
}



// Confirmación doble para el borrado de un elemento y posible recarga de contenido
function doubleConfirmDeleteLoad(element, message1, message2, eLoad, eUrl) {
    showConfirm(message1, function () {
        var action = ($(element).attr('href')) ? $(element).attr('href') : $(element).attr('rel');
        showConfirm(message2, function () {
            $.ajax({
                url: action,
                complete: function () {
                    if (typeof eLoad != "undefined" && eLoad != null) {
                        $(eLoad).load(eUrl, function () {
                        });
                    }
                }
            });
        });
    });
}


// Confirmación de borrado de un elemento
// Se ejecutará un ajax tras la confirmación y de este ajax se espera un ok para pedir una nueva confirmación o false para ejecutar
function confirmDeleteRelations(element) {
    var href = $(element).attr('href');
    openLoading();
    $.ajax({
        url: href,
        dataType: 'json',
        primary: function (data) {
            closeLoading();
            showConfirm(formatMessageText(data.messages), function () {
                $(location).attr('href', rootJS + data.url);
            });
        }
    });
}

// Establece el href de un elemento asignándole el action que recibe como parámetros
function GoToAction(action) {
    if ($.trim(action) != '') {
        $(location).attr('href', action);
    }
}

// Mostrar/Ocultar buscador del que se recibe el elemento que lo activa
function toggleSearch(element, sibling) {
    $(element).parents('.widget-header').siblings(sibling).toggle('slow');
}

// Se abre el fancybox ajax
function openActionPopup(urlAction, eLoad, eUrl, callback) {
    $.ajax({
        type: 'POST',
        url: rootJS + "Account/SessionIsActive/",
        async: false,
        dataType: "json",
        primary: function (result) {
            if (!result.isActive) {
                window.location.href = rootJS + result.action;
            } else {
                $.fancybox({
                    type: 'ajax',
                    href: urlAction,
                    modal: false,
                    autoSize: true,
                    minWidth: 300,
                    padding: 0,
                    scrolling: 'auto',
                    helpers: {
                        title: null
                    },
                    beforeShow: function () {
                        // Se asigna la acción del submit al formulario
                        $('.form-popup').submit(function (mevent) {
                            mevent.preventDefault();
                            sendActionPopup(this, callback);
                        });
                        //Autocomplete
                        $('.form-autocomplete').each(function () {
                            $(this).listAutocomplete();
                        });
                    },
                    afterClose: function () {
                        // Se hace la recarga
                        if ((typeof eLoad !== "undefined") && (eLoad!=null)) {
                            $(eLoad).load(eUrl, function () {
                            });
                        }
                    }
                });
            }
        }
    });
}

// Se abre el fancybox ajax Gestion Activos - Refresh Resumen
function openActionPopupActivo(urlActualizarResumen,urlAction, eLoad, eUrl, callback) {
    $.ajax({
        type: 'POST',
        url: rootJS + "Account/SessionIsActive/",
        async: false,
        dataType: "json",
        primary: function (result) {
            if (!result.isActive) {
                window.location.href = rootJS + result.action;
            } else {
                $.fancybox({
                    type: 'ajax',
                    href: urlAction,
                    modal: false,
                    autoSize: true,
                    minWidth: 300,
                    padding: 0,
                    scrolling: 'auto',
                    helpers: {
                        title: null
                    },
                    beforeShow: function () {
                        // Se asigna la acción del submit al formulario
                        $('.form-popup').submit(function (mevent) {
                            mevent.preventDefault();
                            sendActionPopup(this, callback);
                        });
                        //Autocomplete
                        $('.form-autocomplete').each(function () {
                            $(this).listAutocomplete();
                        });
                    },
                    afterClose: function () {
                        // Se hace la recarga
                        if ((typeof eLoad !== "undefined") && (eLoad != null)) {
                            $(eLoad).load(eUrl, function () {
                                $.ajax({
                                    type: "POST",
                                    url: urlActualizarResumen,
                                    contentType: false,
                                    processData: false,
                                    primary: function (result) {
                                        $("#ResumenActivo").html('');
                                        $("#ResumenActivo").html(result);
                                    },
                                    error: function () {
                                        alert('error');
                                    }
                                });
                            });
                        }
                    }
                });                
            }            
        }
    });
}


// Se cierrar el fancybox
function closeActionPopup() {
    $.fancybox.close();
}

// Envío del formulario abierto en un popup con fancybox
function sendActionPopup(eform, callback) {
    var data = $(eform).serialize();
    var urlAction = $(eform).attr('action');
    openLoading();
    $.ajax({
        contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
        type: 'POST',
        dataType: 'json',
        url: urlAction,
        data: data,
        primary: function (sdata) {
            if (sdata.primary) {
                $.fancybox.close();
                if (sdata.messages != null && sdata.messages !== '' && typeof sdata.messages !== 'undefined')
                    showMessage(formatMessageText(sdata.messages), callback);
                else {
                    if (typeof callback != "undefined" && callback != null) callback();
                }
            } else {
                if (typeof sdata.messageType != "undefined" && sdata.messageType != null && sdata.messageType.toLowerCase() === "keys") {
                    // Cuando se tiene la variable messageType y esta tiene valor keys, lo que se recibe en sdata.messages es la lista de campos con errores
                    if (typeof sdata.messages !== 'undefined' && sdata.messages != null && sdata.messages !== '') {
                        hideMessageErrorsWithKey(eform); // Primero se ocultan todos los anteriores
                        showMessageErrorsWithKey(eform, sdata.messages); // Y luego se muestran los nuevos
                    }
                } else {
                    if ($('.popup-error').length > 0) {
                        $('.popup-error').html(formatMessageText(sdata.messages)).show();
                    } else {
                        showMessage(formatMessageText(sdata.messages));
                    }
                }
                $.fancybox.update();
            }
        },
        complete: function () {
            closeLoading();
        }
    });
}

// Función que muestra los mensajes de error asociados a una clave
function showMessageErrorsWithKey(eform, messages) {
    for (var i = 0; i < messages.length; i++) {
        if (messages[i].message != null && messages[i].message !== '' && typeof messages[i].message !== 'undefined') {
            var container = $(eform).find("[data-valmsg-for='" + messages[i].key + "']");

            container.removeClass('field-validation-valid').addClass('field-validation-error').html(messages[i].message);

            // Al padre del mensaje de error se le añade la clase has-error
            container.parent().addClass('has-error');
        }
    }
    // Se muestra, si hay, el mensaje general de aviso de errores
    $('.dialog-error').removeClass('hide').show();
}

// Función que oculta todos los mensajes de error de un formulario
function hideMessageErrorsWithKey(eform) {
    $(eform).find('.field-validation-error').each(function() {
        $(this).removeClass('field-validation-error').html('');
        $(this).parent().removeClass('has-error');
    });
    // Se oculta, si hay, el mensaje general de aviso de errores
    $('.dialog-error').hide();
}

// Función que transforma un array de strings en una cadena formateada
function formatMessageText(messages) {
    if ((typeof messages == 'undefined') || (messages == null))
        return '';

    var formatMessage = '';
    for (var i = 0; i < messages.length; i++) {
        if (i > 0) {
            formatMessage += '<br>';
        }
        formatMessage += messages[i].message;
    }
    return formatMessage;
}

function loadSelectTwo(element, reload, action, defaultSelected,secondParam) {
    var itemSelect = $(reload).children('option:first');
    var optionSelected = $(reload).val();
    var uniqueSelected = false;
    console.log(secondParam);
    if ($(reload).next('.sel-helper').length > 0) optionSelected = $(reload).next('.sel-helper').val();

    emptySelect(reload);
    //$(reload).append(itemSelect);
    $.getJSON(action + "?id=" + $(element).val() + secondParam,
        function (data) {
            if (data) {
                if (typeof data[0] != "undefined" && typeof data[0].optiongroup != "undefined" && data[0].optiongroup !== null) {
                    var groupPrevious = '';
                    var group = '';
                    var i = 0;
                    while (i < data.length) {
                        var optgroup = $('<optgroup>');
                        optgroup.attr('label', data[i].optiongroup.name);
                        group = data[i].optiongroup.name;
                        if (i === 0) groupPrevious = group;
                        while (i < data.length && groupPrevious === group) {
                            optgroup.append("<option value='" + data[i].key + "'>" + data[i].value + "</option>");
                            i++;
                            if (i < data.length)
                                group = data[i].optiongroup.name;
                        }
                        $(reload).append(optgroup);
                        groupPrevious = group;
                    }
                } else {
                    $.each(data, function (index, item) {
                        if (defaultSelected == 1 && data.length == 1) {
                            $(reload).append("<option value='" + item.key + "' selected>" + item.value + "</option>");
                            uniqueSelected = true;
                        } else {
                            $(reload).append("<option value='" + item.key + "'>" + item.value + "</option>");
                        }

                    });
                }
            }
        })
        .done(function () {
            if (uniqueSelected == false) {
                $(reload).val(optionSelected);
                $(reload).prop('disabled', false);
            } else {
                $(reload).prop('disabled', 'disable');
            }
            if ($(reload).hasClass('select-multiple') || $(reload).hasClass('select2me')) $(reload).trigger('change');

        });
}
// Carga el selector reload con los datos obtenidos de la acción action sobre el valor seleccionado en la lista element
// El parámetro defaultSelected seleccionará el resultado siempre que sea único y deshabilitará el control
function loadSelect(element, reload, action, defaultSelected) {
    var itemSelect = $(reload).children('option:first');
    var optionSelected = $(reload).val();
    var uniqueSelected = false;

    if ($(reload).next('.sel-helper').length>0) optionSelected = $(reload).next('.sel-helper').val();

    emptySelect(reload);
    //$(reload).append(itemSelect);
    $.getJSON(action + "/" + $(element).val(),
                function (data) {
                    if (data) {
                        if (typeof data[0] != "undefined" && typeof data[0].optiongroup != "undefined" && data[0].optiongroup !== null) {
                            var groupPrevious = '';
                            var group = '';
                            var i = 0;
                            while (i < data.length) {
                                var optgroup = $('<optgroup>');
                                optgroup.attr('label', data[i].optiongroup.name);
                                group = data[i].optiongroup.name;
                                if (i === 0) groupPrevious = group;
                                while (i < data.length && groupPrevious === group) {
                                    optgroup.append("<option value='" + data[i].key + "'>" + data[i].value + "</option>");
                                    i++;
                                    if (i < data.length)
                                        group = data[i].optiongroup.name;
                                }
                                $(reload).append(optgroup);
                                groupPrevious = group;
                            }
                        } else {
                            $.each(data, function (index, item) {
                                if (defaultSelected == 1 && data.length == 1) {
                                    $(reload).append("<option value='" + item.key + "' selected>" + item.value + "</option>");
                                    uniqueSelected = true;
                                } else {
                                    $(reload).append("<option value='" + item.key + "'>" + item.value + "</option>");
                                }
                                
                            });
                        }
                    }
                })
    .done(function () {
        if (uniqueSelected == false) {
            $(reload).val(optionSelected);
            $(reload).prop('disabled', false);
        } else {
            $(reload).prop('disabled', 'disable');
        }
        if ($(reload).hasClass('select-multiple') || $(reload).hasClass('select2me')) $(reload).trigger('change');

    });
}



// Carga el selector reload con los datos obtenidos de la acción action sobre el valor seleccionado en la lista element
// El parámetro defaultSelected seleccionará el resultado siempre que sea único y deshabilitará el control
function loadSelectStringId(element, reload, action, defaultSelected, nameId) {
    var itemSelect = $(reload).children('option:first');
    var optionSelected = $(reload).val();
    var uniqueSelected = false;

    if ($(reload).next('.sel-helper').length > 0) optionSelected = $(reload).next('.sel-helper').val();

    emptySelect(reload);
    //$(reload).append(itemSelect);
    $.getJSON(action + "?id=" + $(element).val(),
                function (data) {
                    if (data) {
                        if (typeof data[0] != "undefined" && typeof data[0].optiongroup != "undefined" && data[0].optiongroup !== null) {
                            var groupPrevious = '';
                            var group = '';
                            var i = 0;
                            while (i < data.length) {
                                var optgroup = $('<optgroup>');
                                optgroup.attr('label', data[i].optiongroup.name);
                                group = data[i].optiongroup.name;
                                if (i === 0) groupPrevious = group;
                                while (i < data.length && groupPrevious === group) {
                                    optgroup.append("<option value='" + data[i].key + "'>" + data[i].value + "</option>");
                                    i++;
                                    if (i < data.length)
                                        group = data[i].optiongroup.name;
                                }
                                $(reload).append(optgroup);
                                groupPrevious = group;
                            }
                        } else {
                            $.each(data, function (index, item) {
                                if (defaultSelected == 1 && data.length == 1) {
                                    $(reload).append("<option value='" + item.key + "' selected>" + item.value + "</option>");
                                    uniqueSelected = true;
                                } else {
                                    $(reload).append("<option value='" + item.key + "'>" + item.value + "</option>");
                                }

                            });
                        }
                    }
                })
    .done(function () {
        if (uniqueSelected == false) {
            $(reload).val(optionSelected);
            $(reload).prop('disabled', false);
        } else {
            $(reload).prop('disabled', 'disable');
        }
        if ($(reload).hasClass('select-multiple') || $(reload).hasClass('select2me')) $(reload).trigger('change');

    });
}





// Recarga una vista parcial en un elemento dado
// se usa para la subrogacion procesal
function loadPartial(element, reload, action) {
    var url = action  + $(element).val();
    
    $.ajax({
        type: 'POST',
        url: rootJS + "Account/SessionIsActive/",
        async: false,
        dataType: "json",
        primary: function (result) {
            if (!result.isActive) {
                window.location.href = rootJS + result.action;
            } else {
                openLoading(reload);
                $.ajax({
                    type: 'POST',
                    url: url,
                    primary: function (sdata) {
                        $(reload).html(sdata);
                    }
                });
            }
        }
    });

}
// Elimina las opciones de un select dejando sólo la primera que correspondería al texto Seleccione
function emptySelect(select) {
    var itemSelect = $(select).children('option:first');
    $(select).empty();
    if (!$(select).hasClass('no-first')) {
        $(select).append(itemSelect);
    }
    if ($(select).hasClass('select2me')) $(select).trigger('change');
}

// Función para mostrar/ocultar campos dependiendo del tipo de persona física/jurídica
//function isIndividualOrLegal(element, urlAction, label1, label2, fields) {
//    var action = urlAction + '/' + $(element).val();
//    $.ajax({
//        dataType: 'json',
//        url: action,
//        primary: function(data) {
//            if (data.type === 1) {
//                $(label1).removeClass('lbl-hide');
//                $(label2).addClass('lbl-hide');
//                $(fields).css('display', 'block');
//            } else if (data.type === 2) {
//                $(label1).addClass('lbl-hide');
//                $(label2).removeClass('lbl-hide');
//                $(fields).css('display', 'none');
//            }
//        }
//    });
//}

/**
*Funcion que muestra o no un div si el selecionable 
*tiene coincide con el valor pasado
**/
function showDivByValue(element, value, div) {
    if ($(element).val() == value) {
        $(div).removeClass('hide');
        $(div).css('display', 'block');
    } else {
        $(div).addClass('hide');
        $(div).css('display', 'none');
    }
}

function isIndividualOrLegal(element, value, label1, label2, fields, fields2, fieldName) {
    
    if ($(element).val() == value) {

        $(label1).removeClass('hide');
        $(label2).addClass('hide');
        $(fields).css('display', 'block');
        $(fields).removeClass('hide');
        $(fields2).css('display', 'none');
        $(fields2).addClass('hide');

        $(fieldName).removeClass('col-md-6');
        $(fieldName).addClass('col-md-3');
        
        //Persona física
        $("#typeIdentityCard option[value=10]").removeClass('hide');
        $("#typeIdentityCard option[value=20]").removeClass('hide');
        $("#typeIdentityCard option[value=30]").addClass('hide');
        $("#typeIdentityCard option[value=40]").removeClass('hide');
        $("#typeIdentityCard option[value=50]").removeClass('hide');
        
    } else {
        $(label1).addClass('hide');
        $(label2).removeClass('hide');
        $(fields).css('display', 'none');
        $(fields).addClass('hide');
        $(fields2).removeClass('hide');
        $(fields2).css('display', 'block');

        $(fieldName).removeClass('col-md-3');
        $(fieldName).addClass('col-md-6');
        
        //Persona jurídica
        $("#typeIdentityCard option[value=10]").removeClass('hide');
        $("#typeIdentityCard option[value=20]").addClass('hide');
        $("#typeIdentityCard option[value=30]").addClass('hide');
        $("#typeIdentityCard option[value=40]").addClass('hide');
        $("#typeIdentityCard option[value=50]").addClass('hide');

        //No se selecciona nada en el desplegable de tipo de persona.
        if ($(element).val() == "") {
            $("#typeIdentityCard option[value=10]").addClass('hide');
            $("#typeIdentityCard option[value=20]").addClass('hide');
            $("#typeIdentityCard option[value=30]").addClass('hide');
            $("#typeIdentityCard option[value=40]").addClass('hide');
            $("#typeIdentityCard option[value=50]").addClass('hide');
        }
    }
}

// Muestra en ventana popup la acción asignada al elemento recibido como parámetro
function showActionPopup(element) {
    $.ajax({
        type: 'POST',
        url: rootJS + "Account/SessionIsActive/",
        async: false,
        dataType: "json",
        primary: function (result) {
            if (!result.isActive) {
                window.location.href = rootJS + result.action;
            } else {
                var urlAction = $(element).attr('rel');
                $.fancybox({
                    type: 'ajax',
                    href: urlAction,
                    close: true,
                    autoSize: false,
                    fitToWiew: false,
                    maxWidth: 800,
                    maxHeight: 600,
                    width: '90%',
                    height: '90%',
                    padding: 0,
                    helpers: {
                        title: null
                    }
                });
            }
        }
    });
}

// Autocomplete
$.fn.listAutocomplete = function () {
    var minCars = $(this).attr('mincars');
    var self = $(this);
    var action = $(this).attr('action');
    var dependentCode = $(this).attr('dependent');
    var tags = $(this).attr('tags');
    var actionDependent = $(this).attr('actionDependent') ? $(this).attr('actionDependent') : null;
    $(this).autocomplete({
        minLength: minCars,
        source: function (request, response) {
            $.ajax({
                url: action,
                type: 'POST',
                data: { 'text': encodeURIComponent(self.val()), 'mincars': minCars },
                dataType: 'json',
                primary: function (data) {
                    if (data) {
                        response(data);
                    }
                }
            });
        },
        select: function (event, ui) {
            $('#' + dependentCode).val((ui.item) ? ui.item.key : '');
            if (actionDependent) {
                var tmpFunc = new Function(actionDependent);
                tmpFunc();
            }
        },
        change: function(event, ui) {
            if (!ui.item) {
                $('#' + dependentCode).val('');
                self.val('');
            }
        }
    });
};

// Limpiar los campos de un formulario
$.fn.clearForm = function () {
    return this.each(function () {
        var type = this.type, tag = this.tagName.toLowerCase();
        if (tag === 'form')
            return $(':input', this).clearForm();
        if (type === 'text' || type === 'password' || tag === 'textarea' || type === 'number')
            this.value = '';
        else if (type === 'checkbox' || type === 'radio')
            this.checked = false;
        else if (tag === 'select') {
            if (type !== 'select-multiple') {
                this.selectedIndex = 0; // -1;
                if ($(this).hasClass('select2me')) $(this).trigger('change');
            } else {
                this.selectedIndex = -1;
                if ($(this).hasClass('select-multiple')) $(this).trigger('change');
            }
        }
    });
};

//Comprueba si el valor del elemento (element) está dentro de la lista de valores (values = array de enteros) y si lo está muestra el campo dependiente (dependent)
function showDependentField(element, dependent, values) {
    var valueSelected = parseInt($(element).val(), 10);
    var valueFound = false;
    for (var i = 0; i < values.length && !valueFound; i++) {
        valueFound = (valueSelected === values[i]);
    }
    $(dependent).removeClass('hide');
    if (valueFound) {
        $(dependent).show();
    } else {
        $(dependent).hide();
    }
}

//Desasignar usuario de la tarea
function desassignUserFromTask(id) {
    $("#" + id).hide();
    $("#values").val($("#values").val().replace("," + id, ""));
    $("#values").val($("#values").val().replace(id + ",", ""));
    $("#values").val($("#values").val().replace(id, ""));
}

//Cambia la visibilidad de un campo
function toogleFieldVisibility(element, dependent) {
    var valueSelected = $(element).val();
    $(dependent).removeClass('hide');
    if (valueSelected !== "") {
        $(dependent).show();
    } else {
        $(dependent).hide();
    }
}

//Cargar datos usuario
function AssignUser(fieldData, idUser, nameUser, action) {
    $(idUser).val('');
    $(nameUser).val('');
    if ($(fieldData).val().trim() !== '') {
        $.getJSON(action + "/" + $(fieldData).val(),
                    function (data) {
                        if (data) {
                            $(idUser).val(data.key);
                            $(nameUser).val(data.label);
                            $(nameUser).on("autocompletechange", function (event, ui) {
                                ui.item = data;
                            });
                        }
                    });
    }
}

// Cambio de idioma
function changeLanguage(element) {
    // Se recupera el idioma seleccionado
    var value = $(element).attr('rel');
    // Se llama a la acción de cambio de idioma
    $.post(rootJS + "Languages/Change",
        { lang: value },
        function () {
            // Se recarga la página para actualizar tras el cambio de idioma
            location.reload();
        });
}

// Se abre el fancybox ajax para formularios con envío de ficheros
function popupAjaxForm(element, eLoad, eUrl, callback) {
    $.ajax({
        type: 'POST',
        url: rootJS + "Account/SessionIsActive/",
        async: false,
        dataType: "json",
        primary: function (result) {
            if (!result.isActive) {
                window.location.href = rootJS + result.action;
            } else {
                var urlAction = ($(element).attr('href')) ? $(element).attr('href') : $(element).attr('rel');
                $.fancybox({
                    type: 'ajax',
                    href: urlAction,
                    modal: false,
                    autoSize: true,
                    minWidth: 300,
                    padding: 0,
                    scrolling: 'auto',
                    helpers: {
                        title: null
                    },
                    beforeShow: function () {
                        // Se asigna la acción del submit por ajax al formulario
                        $('.form-popup').each(function () {
                            sendActionPopupAjaxForm(this, callback);
                        });
                    },
                    afterClose: function () {
                        if ((typeof eLoad != "undefined") && (eLoad != null) && ($.trim(eLoad) !== "")) {
                            // Se recarga el listado
                            $(eLoad).load(eUrl, function () {
                                $('.photo-tooltip').tooltip('hide');
                                $('.btn-tooltip').tooltip('hide');
                            });
                        } else {
                            if ((typeof eUrl != "undefined") && (eUrl != null) && ($.trim(eUrl) !== "")) {
                                GoToAction(eUrl);
                            }
                        }
                    }
                });
            }
        }
    });
}

// Envío del formulario abierto en un popup con fancybox.
// Este formulario tendrá envío de ficheros y se enviará utilizando ajaxform
function sendActionPopupAjaxForm(eform, callback) {
    
    var urlAction = $(eform).attr('action');
   
    $('#' + $(eform).attr('id')).ajaxForm({
        type: 'POST',
        dataType: 'json',
        url: urlAction,
        beforeSubmit: function (formData, jqForm, options) {
            openLoading();
            for (var i = 0; i < formData.length; i++) {
                if (formData[i].type !== 'file') {
                    formData[i].value = encodeURIComponent(formData[i].value);
                }
            }
            return true;
        },
        primary: function (sdata) {
            if (sdata.primary) {
                $.fancybox.close();
                if (typeof callback != "undefined" && callback != null) callback();
            } else {
                if (typeof sdata.messageType != "undefined" && sdata.messageType.toLowerCase() === "keys") {
                    // Cuando se tiene la variable messageType y esta tiene valor key, lo que se recibe en sdata.message es la lista de campos con errores
                    // Se trata uno a uno para mostrarlos
                    for (var i = 0; i < sdata.messages.length; i++) {
                        var container = $(eform).find("[data-valmsg-for='" + sdata.messages[i].key + "']");

                        container.removeClass("field-validation-valid").addClass("field-validation-error").html(sdata.messages[i].message);
                    }

                } else {
                    $('.popup-error').html(formatMessageText(sdata.messages)).show();
                }
                $.fancybox.update();
            }
        },
        complete: function () {
            closeLoading();
        }
    });
}

//Histórico de precios
$.fn.priceHistory = function () {
    $(this).attr('rel', $(this).attr('href')).attr('href', '#');
    $(this).click(function (event) {
        event.preventDefault();
        showActionPopup(this);
    });
}

// Llama a la acción para cambiar la visibilidad de una foto y actualiza el icono
function changeVisibilityPhoto(element, iconVisibility, iconVisibilityNo) {
    var urlAction = $(element).attr('href');
    if (!urlAction) urlAction = $(element).attr('rel');
    $.ajax({
        url: urlAction,
        dataType: 'json',
        primary: function (data) {
            if (data.primary) {
                $(element).children('i').removeClass().addClass((data.visible) ? iconVisibility[0] : iconVisibilityNo[0]);
                $(element).attr('data-original-title', (data.visible) ? iconVisibility[1] : iconVisibilityNo[1]).tooltip('hide');
            }
        }
    });
}

// Reordenación de fotos
function sortPhotos(element, position, reload, action) {
    var urlAction = $(element).attr('href');
    $.ajax({
        url: urlAction,
        data: { position: encodeURIComponent(position) },
        primary: function () {
            $(reload).load(action, function () {
                $('.photo-tooltip').tooltip('hide');
                $('.btn-tooltip').tooltip('hide');
            });
        }
    });
}

// Muestra los input necesarios dependiendo del tipo de gestion comercial
function loadCMFieldByType(element) {
    if (element.value == 20) {
        $('#divFixedVisitDate').remove();
        $('#divVisitDate').css("display", "block");
        $('#divHourVisit').css("display", "block");
    } else {
        $('#divVisitDate').css("display", "none");
        $('#divHourVisit').css("display", "none");
    }
    if (element.value == 30) {
        $('#divAmountBid').css("display", "block");
    } else {
        $('#divAmountBid').css("display", "none");
    }
}

// Muestra los input para cambiar la fecha de visita
function changeVisitDate() {
    $('#divFixedVisitDate').remove();
    $('#visitDate').val("");
    $('#divVisitDate').css("display", "block");
    $('#divHourVisit').css("display", "block");
}

// Callback carga asincrona de google maps
function initialize() {
    var mapOptions = {
        zoom: 8,
        center: new google.maps.LatLng(40.4178286, -3.7065835)
    };
}

// Recarga el contenido de reload con la ejecución de la url que tenga element
// El parámetro parameters tiene que ser un vector donde cada posición del mismo es un objeto del tipo {'var': XXX, 'value': YYY}
function reloadData(element, reload, parameters, callback) {
    if (element == null) {
        emptyData(reload);
        return;
    }

    var url = $(element).attr('href') ? $(element).attr('href') : $(element).attr('rel');
    $.ajax({
        type: 'POST',
        url: rootJS + "Account/SessionIsActive/",
        async: false,
        dataType: "json",
        primary: function (result) {
            if (!result.isActive) {
                window.location.href = rootJS + result.action;
            } else {
                openLoading(reload);
                if (typeof parameters != "undefined" && parameters !== null) {
                    var listParameters = '';
                    for (var i = 0; i < parameters.length; i++) {
                        listParameters += ((listParameters === '') ? '?' : '&') + parameters[i]['var'] + '=' + parameters[i]['value'];
                    }
                    url += listParameters;
                }
                $.ajax({
                    type: 'POST',
                    url: url,
                    primary: function(sdata) {
                        $(reload).html(sdata);
                        if ((typeof callback != "undefined") && (callback != null) && ($.trim(callback) !== "")) {
                            callback();
                        }
                    }
                });
            }
        }
    });
}

// Se vacía el contenido de un elemento
function emptyData(element) {
    $(element).empty();
}

// Paginación por ajax
$.fn.ajaxPagination = function() {
    var parent = $(this).parents('.list-reload')[0];
    var link = $(this).find('a')[0];
    reloadData(link, '#' + $(parent).attr('id'));
};

// Búsqueda por ajax
$.fn.ajaxSearch = function(reload, url) {
    var urlAction = $(this).attr('action');
    console.log('ajaxSearch ' + urlAction);
    var data = $(this).serialize();
    $.ajax({
        type: 'POST',
        url: urlAction,
        data: data,
        primary: function(sdata) {
            if (typeof sdata.primary !== 'undefined' && sdata.primary) {
                $(reload).load(url);
            }
        }
    });
};

//Función que activa el menu y la tab que le llega por parámetro
function activeTab(menu, tab) {
    $(".nav-tabs li").each(function () {
        $(this).removeClass("active");
    });
    $(".tab-content div").each(function () {
        $(this).removeClass("active");
    });
    
    $(menu).addClass("active");
    $(tab).addClass("active");
}

//Función que activa el menu y la tab que le llega por parámetro. Segundo listado de tabs
function activeTabPills(menu, tab) {
    $(".nav-pills li").each(function () {
        $(this).removeClass("active");
    });
    $(".tab-content div").each(function () {
        $(this).removeClass("active");
    });

    $(menu).addClass("active");
    $(tab).addClass("active");
}

//Función que abre en una nueva ventana un link sin menu, barra de direcciones, etc.
function openInNewBasicWindow(link) {
    var w = window.open(link.href,
          link.target || "_blank",
          'menubar=no,toolbar=no,location=no,directories=no,status=no,scrollbars=yes,resizable=yes,dependent,width=800,height=950,left=0,top=0');

    return w ? false : true; 
}

// Función que muestra los campos de otro deudor o carga el selector de contactos de un deudor 
// según el deudor que se selecciona.
function showOtherDebtor(element, idDivOther, idDivReverse, action, idSelectReload) {
    var optionSelected = $(element).val();
    var divOther = $(idDivOther);
    var divReverse = $(idDivReverse);

    // Lo muestro si se selecciona el campo Otro que es value = -1
    if (optionSelected !== undefined && optionSelected != null && optionSelected === "-1" && divOther !== undefined && divOther != null) {
        divOther.removeClass("hide");
        
        // Si existe el elemento a ocultar al mostrar el anterior
        if (divReverse !== undefined && divReverse != null) {
            divReverse.addClass("hide");
        }
    }

    // Lo oculto si se selecciona cualquier otro campo del select
    if (optionSelected !== undefined && optionSelected != null && optionSelected !== "-1" && divOther !== undefined && divOther != null) {
        divOther.addClass("hide");

        // Si existe el elemento a mostrar al ocultar el anterior
        if (divReverse !== undefined && divReverse != null) {
            divReverse.removeClass("hide");

            // Hacemos la carga por ajax de la agenda del debtor seleccionado
            $(idSelectReload).val(""); // Elimino el elemento seleccionado ya que es Otro.
            loadSelect(element, idSelectReload, action);
        }
    }
}

// Función que muestra la parte del formulario que permite añadir un nuevo contacto a un Dedudor
function showContactDebtor(element, idDivContactDebtor) {
    var optionSelected = $(element).val();
    var divContactDebtor = $(idDivContactDebtor);
    
    // Lo muestro si se selecciona el campo Otro que es value = -1
    if (optionSelected !== undefined && optionSelected != null && optionSelected === "-1" && divContactDebtor !== undefined && divContactDebtor != null) {
        divContactDebtor.removeClass("hide");
    }

    // Lo oculto si se selecciona cualquier otro campo del select
    if (optionSelected !== undefined && optionSelected != null && optionSelected !== "-1" && divContactDebtor !== undefined && divContactDebtor != null) {
        divContactDebtor.addClass("hide");
    }
}

// Función que cierra la ventana de contactos de negociación.
function exitNegotiationContact() {
    window.close();
}


var ElementDraggable = function () {

    return {
        //main function to initiate the module
        init: function () {

            if (!jQuery().sortable) {
                return;
            }

            $("#list-portable").sortable({
                connectWith: ".portlet",
                items: ".portlet",
                opacity: 0.8,
                handle: '.title-sortable',
                coneHelperSize: true,
                placeholder: 'portlet-sortable-placeholder',
                forcePlaceholderSize: true,
                tolerance: "pointer",
                helper: "clone",
                tolerance: "pointer",
                forcePlaceholderSize: !0,
                helper: "clone",
                cancel: ".portlet-sortable-empty, .portlet-fullscreen", // cancel dragging if portlet is in fullscreen mode
                revert: 250, // animation in milliseconds
                update: function (event, ui) {
                    if (ui.item.prev().hasClass("portlet-sortable-empty")) {
                        ui.item.prev().before(ui.item);
                    }
                    var urlSort = ui.item.attr('rel');
                    if (typeof urlSort != "undefined" && urlSort != null) {
                        var newPosition = ui.item.prev().attr('position');
                        if (!newPosition) newPosition = ui.item.next().attr('position');
                        $.ajax({
                            url: urlSort,
                            data: { idPosition: newPosition },
                            primary: function (response) {
                                if (!response.primary) {
                                    showMessage(formatMessageText(response.message));
                                }
                            }
                        });
                    }
                }
            }).disableSelection();
        }
    };
}();

//Valores por los que ordenar la tabla
function valuesOrdenables(ordenable, id) {
    var ordenable = [ordenable];
    var targets = [];
    var totalCols = $(id + ' th').length;
    for (var i = 0; i < totalCols; i++) {
        if ($.inArray(i, ordenable) == -1) {
            targets.push(i);
        }
    }
    return targets;
}

//Función que copia el contenido de las cajas texto de dirección en las cajas de texto de dirección postal en Debtors.
function IsSameAddress(element) {

    if ($(element).is(':checked')) {
        $("#streetAddressPostalAddress").val($("#streetAddress").val());

        $("#idProvincePostalAddressSelected").val($("#idProvince option:selected").val());
        $("#idTownPostalAddressSelected").val($("#idTown option:selected").val());

        $("#idCountryPostalAddress").val($("#idCountry option:selected").val()).trigger('change');
        $("#idProvincePostalAddress").trigger('change');
        $("#idRoadTypePostalAddress").val($("#idRoadType option:selected").val()).change();

        $("#PostalZipCode").val($("#zipCode").val());
    }
}

//// Función que muestra la la caja de texto "Razon de devolución" al seleccionar estado Devuelta = 4 en Debtors -> HelloLetters.
function showRefundReason(element, idDivHelloLetter) {
    var optionSelected = $(element).val();
    var divHelloLetter = $(idDivHelloLetter);
    
    // Lo muestro si se selecciona el campo Otro que es value = -1
    if (optionSelected !== undefined && optionSelected != null && optionSelected === "4" && divHelloLetter !== undefined && divHelloLetter != null) {
        divHelloLetter.removeClass("hide");
    }

    // Lo oculto si se selecciona cualquier otro campo del select
    if (optionSelected !== undefined && optionSelected != null && optionSelected !== "4" && divHelloLetter !== undefined && divHelloLetter != null) {
        divHelloLetter.addClass("hide");
    }
}

// enivar un formulario por ajax
function sendFromSimpleList(a) {

    $(a).ajaxSubmit();
    closeActionPopup();
}

//Funcion que muestra los campos del tipo de interes en el formulario de alta de una amortización.
//InsertAmortization.cshtml
function showTypeInterest(element) {
    var optionSelect = $(element).val();

    if (optionSelect.toLowerCase() === "fijo") {
        $("#inputFixedInterestRate").removeClass("hide");
        $("#inputVariableInterestRate").addClass("hide");
        $("#inputMixedInterestRate").addClass("hide");
    }

    if (optionSelect.toLowerCase() === "variable") {
        $("#inputFixedInterestRate").addClass("hide");
        $("#inputVariableInterestRate").removeClass("hide");
        $("#inputMixedInterestRate").addClass("hide");
    }

    if (optionSelect.toLowerCase() === "mixto") {
        $("#inputFixedInterestRate").addClass("hide");
        $("#inputVariableInterestRate").addClass("hide");
        $("#inputMixedInterestRate").removeClass("hide");
    }
}

// Amortización.
// Muestra los campos correctos para los periodos según el tipo de interés
function showTypeInterestP1(element) {
    var optionSelect = $(element).val();

    if (optionSelect.toLowerCase() === "f") {
        $("#inputMixedInterestRateFixedP1").removeClass("hide");
        $("#inputMixedInterestRateVariableGroup1P1").addClass("hide");
        $("#inputMixedInterestRateVariableGroup2P1").addClass("hide");
    }

    if (optionSelect.toLowerCase() === "v") {
        $("#inputMixedInterestRateFixedP1").addClass("hide");
        $("#inputMixedInterestRateVariableGroup1P1").removeClass("hide");
        $("#inputMixedInterestRateVariableGroup2P1").removeClass("hide");
    }
}

function showTypeInterestP2(element) {
    var optionSelect = $(element).val();

    if (optionSelect.toLowerCase() === "f") {
        $("#inputMixedInterestRateFixedP2").removeClass("hide");
        $("#inputMixedInterestRateVariableGroup1P2").addClass("hide");
        $("#inputMixedInterestRateVariableGroup2P2").addClass("hide");
    }

    if (optionSelect.toLowerCase() === "v") {
        $("#inputMixedInterestRateFixedP2").addClass("hide");
        $("#inputMixedInterestRateVariableGroup1P2").removeClass("hide");
        $("#inputMixedInterestRateVariableGroup2P2").removeClass("hide");
    }
}

// Carga el imput Term con los datos de un workflow hay que pasarle el id de proceso y de subfasehijo
function loadTerm(element,reload, action, idProcess) {
    $.getJSON(action + "?idProcess=" + idProcess + "&idSubphaseChild=" + $(element).val(),
                function (data) {
                    if (data) {
                       $(reload).val(data);
                    }
                })
    .done(function () {
        
    });
}

// Modifica el valor de un campo para asignar el recibido antes de realizar el envío del formulario
// field -> campo a modificar su valor
// value -> valor a asignar al campo
function AssignValueBeforeSend(field, value) {
    $(field).val(value);
}


// Se pide confirmar el mensaje, se realiza la acción indicada en el elemento y tras ella se ejecuta el callback
function actionConfirmWithCallback(element, message, callback) {
    var action = $(element).attr('href');
    if (!action) action = $(element).attr('rel');
    showConfirm(message, function () {
        openLoading();
        $.ajax({
            url: action,
            dataType: 'json',
            primary: function (sdata) {
                closeLoading();
                if (sdata.primary) {
                    if (sdata.messages != null && sdata.messages !== '' && typeof sdata.messages !== 'undefined')
                        showMessage(formatMessageText(sdata.messages), callback);
                } else {
                    showMessage(formatMessageText(sdata.messages));
                }
            }
        });
    });
}

// Muestra o oculta el seletlist para seleccionar la base de cálculo de intereses
function showBasisCalculation(element) {
    var optionSelect = $(element).val();

    if (optionSelect.toLowerCase() === "cuotas constantes" || optionSelect.toLowerCase() === "libre postpagable") {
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

    if (optionSelect.toLowerCase() === "cuotas crecientes") {
        $("#EditProgression").removeClass("hide");
    } else {
        $("#EditProgression").addClass("hide");
    }
}

//Funcion que muestra o no un div en función de los valores seleccionados en dos desplegables.
//Se utiliza en el Add de las Novaciones de contrato.
function showDivBySelectorsValues(currentDropdown, secondaryDropdownValue) {

    $('#vendorDates').addClass('hide');
    $('#notaryDates').addClass('hide');
    $('#messageVendorNotary').addClass('hide');
    $('#messageVendor').addClass('hide');

    //Vaciamos los controles de request y response de notario y vendor:
    $('#dateNotaryRequest').removeAttr('value');
    $('#dateNotaryResponse').removeAttr('value');
    $('#dateVendorRequest').removeAttr('value');
    $('#dateVendorResponse').removeAttr('value');

    //Si se selecciona PENDIENTE en el desplegable Cop. Físi. Disp. con caracter ejecutivo y SI en el desplegable Copia Dig. en VDR con Caracter ejecutivo.
    if ($(currentDropdown).val() == 20 && $(secondaryDropdownValue).val() != "")
    {
        if ($(secondaryDropdownValue).val() == 'true') {
            $('#vendorDates').removeClass('hide');
            $('#messageVendor').removeClass('hide');

            $('#notaryDates').addClass('hide');
            $('#messageVendorNotary').addClass('hide');
        } else {
            $('#vendorDates').removeClass('hide');
            $('#messageVendor').addClass('hide');

            $('#notaryDates').removeClass('hide');
            $('#messageVendorNotary').removeClass('hide');
        }
    }

    //Cuando selecciono algo en el desplegable de Copia Dig. en VDR con Caracter ejecutivo y en el desplegable Cop. Físi. Disp. con caracter ejecutivo tengo PENDIENTE.
    if ($(currentDropdown).val() != "" && $(secondaryDropdownValue).val() == 20)
    {
        if ($(currentDropdown).val() == 'true') {
            $('#vendorDates').removeClass('hide');
            $('#messageVendor').removeClass('hide');
            
            $('#notaryDates').addClass('hide');
            $('#messageVendorNotary').addClass('hide');
        } else {
            $('#vendorDates').removeClass('hide');
            $('#messageVendor').addClass('hide');

            $('#notaryDates').removeClass('hide');
            $('#messageVendorNotary').removeClass('hide');
        }
    }
}

// Función para la descarga de ficheros exportados a csv
function exportToCsv(element) {
    openLoading();
    var urlToExport = $(element).attr('href');
    $.ajax({
        type: 'POST',
        url: sessionIsActive,
        async: false,
        dataType: "json",
        primary: function (result) {
            if (!result.isActive) {
                window.location.href = rootJS + result.action;
            } else {
                $.ajax({
                    url: urlToExport,
                    primary: function (response) {
                        var message = "";
                        if ((typeof response.message !== 'undefined') && (response.message !== '')) {
                            message += response.message;
                        }
                        if (response.primary) {
                            if ((typeof response.url !== 'undefined') && (response.url !== '')) {
                                message += ' <a href="' + rootJS + response.url + '" target="_blank">';
                                if ((typeof response.urlText !== 'undefined') && (response.urlText !== '')) {
                                    message += response.urlText;
                                } else if ((typeof response.filename !== 'undefined') && (response.filename !== '')) {
                                    message += response.filename;
                                }
                                message += '<\/a>';
                            }
                        }
                        showMessage(message);
                    },
                    complete: function () {
                        closeLoading();
                    }
                });
            }
        }
    });
}

// Función para la descarga de ficheros exportados a csv
function exportToPDF(element, callback) {
    openLoading();
    var urlToExport = $(element).attr('href');
    $.ajax({
        type: 'POST',
        url: sessionIsActive,
        async: false,
        dataType: "json",
        primary: function (result) {
            if (!result.isActive) {
                window.location.href = rootJS + result.action;
            } else {
                $.ajax({
                    url: urlToExport,
                    primary: function (response) {
                        var message = "";
                        if (!response.primary && response.messages != null && response.messages !== '' && typeof response.messages !== 'undefined')
                            message = formatMessageText(response.messages);
                        if (response.primary) {
                            if ((typeof response.url !== 'undefined') && (response.url !== '')) {
                                message += ' <a href="' + rootJS + response.url + '" target="_blank">';
                                if ((typeof response.messages !== 'undefined') && (response.messages !== '')) {
                                    message += formatMessageText(response.messages);
                                }
                                message += '<\/a>';
                            }
                        }
                        showMessage(message, callback);
                    },
                    complete: function () {
                        closeLoading();
                    }
                });
            }
        }
    });
}

// Función para la descarga de ficheros exportados a csv
function exportDocument(element, callback) {
    openLoading();
    var urlToExport = $(element).attr('href');
    $.ajax({
        type: 'POST',
        url: sessionIsActive,
        async: false,
        dataType: "json",
        primary: function (result) {
            if (!result.isActive) {
                window.location.href = rootJS + result.action;
            } else {
                $.ajax({
                    url: urlToExport,
                    primary: function (response) {
                        var message = "";
                        if (!response.primary && response.messages != null && response.messages !== '' && typeof response.messages !== 'undefined')
                            message = formatMessageText(response.messages);
                        if (response.primary) {
                            if ((typeof response.url !== 'undefined') && (response.url !== '')) {
                                for (var i = 0; i < (response.messages.length - 1) ; i++) {
                                    if (i > 0) {
                                        message += '<br>';
                                    }
                                    message += response.messages[i].message;
                                }
                                if (response.messages.length > 1) {
                                    message += '<br>';
                                }
                                message += ' <a href="' + rootJS + response.url + '" target="_blank">';
                                if ((typeof response.messages !== 'undefined') && (response.messages !== '')) {
                                    message += response.messages[response.messages.length - 1].message;
                                }
                                message += '<\/a>';
                            }
                        }
                        showMessage(message, callback);
                    },
                    complete: function () {
                        closeLoading();
                    }
                });
            }
        }
    });
}

// Aplica los filtros de alertas en función de lo seleccionado en el desplegable de Carteras y en el de categorías de alertas en el Dashboard de las alertas.
function loadAlertsFilters(portfoliosList, alertCategoriesList, reload, action) {

    var urlTag = "";

    if ($(portfoliosList).val() == "" && $(alertCategoriesList).val() == "") {
        urlTag = "idPortfolio=0" + "&idAlertCategory=0";
    }
    if ($(portfoliosList).val() != "" && $(alertCategoriesList).val() == "") {
        urlTag = "idPortfolio=" + $(portfoliosList).val();
    }
    if ($(portfoliosList).val() == "" && $(alertCategoriesList).val() != "") {
        urlTag = "idPortfolio=0" + "&idAlertCategory=" + $(alertCategoriesList).val();
    }

    if ($(portfoliosList).val() != "" && $(alertCategoriesList).val() != "") {
        urlTag = "idPortfolio=" + $(portfoliosList).val() + "&idAlertCategory=" + $(alertCategoriesList).val();
    }

    var url = action + urlTag;

    $.ajax({
        type: 'POST',
        url: rootJS + "Account/SessionIsActive/",
        async: false,
        dataType: "json",
        primary: function (result) {
            if (!result.isActive) {
                window.location.href = rootJS + result.action;
            } else {
                openLoading(reload);
                $.ajax({
                    type: 'POST',
                    url: url,
                    primary: function (sdata) {
                        $(reload).html(sdata);
                    }
                });
            }
        }
    });

}

function calculateOutlay(expensesId, totalExpensesId, totalAmountId, grantedCapitalId) {
    var totalExpenses = parseInt($("#" + expensesId + "_0__amount").val()) + parseInt($("#" + expensesId + "_1__amount").val())
        + parseInt($("#" + expensesId + "_2__amount").val()) + parseInt($("#" + expensesId + "_3__amount").val()) + parseInt($("#" + expensesId + "_4__amount").val());

    var grantedCapital = parseInt($("#" + grantedCapitalId).html().replace(".",""));

    $("#" + totalExpensesId).html(formatNumber(totalExpenses));
    $("#" + totalAmountId).html(formatNumber(grantedCapital - totalExpenses));
   
}

function formatNumber(num) {
    if (!num || num == 'NaN') return '-';
    if (num == 'Infinity') return '&#x221e;';
    num = num.toString().replace(/\$|\,/g, '');
    if (isNaN(num))
        num = "0";
    sign = (num == (num = Math.abs(num)));
    num = Math.floor(num * 100 + 0.50000000001);
    cents = num % 100;
    num = Math.floor(num / 100).toString();
    if (cents < 10)
        cents = "0" + cents;
    for (var i = 0; i < Math.floor((num.length - (1 + i)) / 3) ; i++)
        num = num.substring(0, num.length - (4 * i + 3)) + '.' + num.substring(num.length - (4 * i + 3));
    //return (((sign) ? '' : '-') + num + ',' + cents);
    return (((sign) ? '' : '-') + num);
}

function generateC34(idPayer, href) {
    openLoading();
    $.ajax({
        url: href,
        dataType: 'json',
        data: { 'idPayer': idPayer },
        primary: function (data) {
            closeLoading();
            if (data.messages != null && data.messages !== '' && typeof data.messages !== 'undefined')
                if (data.url != null && data.url !== '' && typeof data.url !== 'undefined')
                    openActionPopup(data.url, '#tab_1_1' );
                else {
                    showMessage(formatMessageText(data.messages));
                }
                
            else {
                $(location).attr('href', rootJS + data.url);
            }
               
        }
    });

}

function generateC34AddDelExp(idPayer, href) {
    openLoading();
    $.ajax({
        url: href,
        dataType: 'json',
        data: { 'idPayer': idPayer },
        primary: function (data) {
            closeLoading();
            if (data.messages != null && data.messages !== '' && typeof data.messages !== 'undefined')
                showMessage(formatMessageText(data.messages));
            else {
                $(location).attr('href', rootJS + data.url);
            }
        }
    });
}

function outlaysDiverter(diverter, optTrue, optFalse, argsFalse) {
    //Solo ejecutaremos si el usuario ha cargado importe para el campo de los gastos notario deudor
    if ($('#ContractOutlays_4__amount')[0].value != null && $('#ContractOutlays_4__amount')[0].value != 0) {
        openLoading();
        $.ajax({
            url: diverter,
            dataType: 'json',
            //data: { 'idPayer': idPayer },
            primary: function(data) {
                closeLoading();
                if (data.messages != null && data.messages !== '' && typeof data.messages !== 'undefined')
                    showMessage(formatMessageText(data.messages));
                else {
                    if (data.url == "true") {
                        optTrue();
                    } else {
                        optFalse.apply(this, argsFalse);

                    }
                }
            }
        });
    } else {
        optTrue();
    }
}

function originLifeCalculation(iniDate, endDate, originLife, fieldChanged) {
    var initialDateStr = $("#" + iniDate).val();
    var months = parseInt($("#" + originLife).val());

    if (initialDateStr.length == 10) {
        var initialDate = new Date(initialDateStr.substr(3, 2) + '/' + initialDateStr.substr(0, 2) + initialDateStr.substr(5, 5));

        if (fieldChanged == iniDate) {
            //Validación
            if (iniDate != null && months != null && !isNaN(months)) {
                //Calculo fecha fin
                finalDate = initialDate;
                finalDate.setMonth(initialDate.getMonth() + months -1);
                $("#" + endDate).val(formatDate(finalDate));

            }
        } else {
            //Validación
            if (initialDate != null && months != null && !isNaN(months)) {
                //Calculo fecha fin por cambio de meses
                finalDate = initialDate;
                finalDate.setMonth(initialDate.getMonth() + months - 1);
                $("#" + endDate).val(formatDate(finalDate));
            }
        }
    }
}

function formatDate(date) {
    //extraemos el día mes y año 
    var dia = date.getDate();
    var mes = parseInt(date.getMonth()) + 1;
    var ano = date.getFullYear();

    dia = String(dia).padStart(2, '0');
    mes = String(mes).padStart(2, '0');
    //escribimos la fecha en un formato legible 
    return dia + "/" + mes + "/" + ano;
}

// Muestra o oculta el select de Necesita copia sellada en documentos
function needSealedCopyViewManagement(element) {
    var optionSelect = $(element).val();

    if (optionSelect != null && optionSelect.toLowerCase() == 'true') {
        $("#ReturnSealedCopyForm").addClass('hide');
        $("#ReturnSealedCopy").prop('disabled', 'disabled');
        $("#DcM_Documents_ReturnSealedCopy").prop('disabled', 'disabled');
        $("#idDocumentOriginForm").removeClass('hide');
        $("#idDocumentOrigin").removeAttr('disabled');
        $("#DcM_Documents_idDocumentOrigin").removeAttr('disabled');
    } else {
        $("#ReturnSealedCopyForm").removeClass('hide');
        $("#ReturnSealedCopy").removeAttr('disabled');
        $("#DcM_Documents_ReturnSealedCopy").removeAttr('disabled');
        $("#idDocumentOriginForm").addClass('hide');
        $("#idDocumentOrigin").prop('disabled', 'disabled');
        $("#DcM_Documents_idDocumentOrigin").prop('disabled', 'disabled');
    }

}

//Función que habilita o deshabilita un control con un check.
function checkEnableElement(check, element) {
    if ($(check).is(':checked')) {
        $(element).removeAttr("disabled");
    } else {
        $(element).prop('disabled', true);
    }
}

function bidDetailsViewManagement(element) {
    var optionSelect = $(element).val();

    if (optionSelect != null && optionSelect == '20') {
        $("#CM_Attorneys_CompleteNameNumberNameCollege").removeAttr('disabled');
        $("#CM_Lawyers_CompleteNameNumberNameCollege").removeAttr('disabled');
        $("#funding").removeAttr('disabled');
    } else {
        $("#CM_Attorneys_CompleteNameNumberNameCollege").prop('disabled', 'disabled');
        $("#CM_Lawyers_CompleteNameNumberNameCollege").prop('disabled', 'disabled');
        $("#funding").prop('disabled', 'disabled');
    }

}