

//function loadSelectStringId(element, reload, action, defaultSelected, nameId) {
//    var itemSelect = $(reload).children('option:first');
//    var optionSelected = $(reload).val();
//    var uniqueSelected = false;

//    if ($(reload).next('.sel-helper').length > 0) optionSelected = $(reload).next('.sel-helper').val();

//    emptySelect(reload);
//    //$(reload).append(itemSelect);
//    $.getJSON(action + "?id=" + $(element).val(),
//                function (data) {
//                    if (data) {
//                        if (typeof data[0] != "undefined" && typeof data[0].optiongroup != "undefined" && data[0].optiongroup !== null) {
//                            var groupPrevious = '';
//                            var group = '';
//                            var i = 0;
//                            while (i < data.length) {
//                                var optgroup = $('<optgroup>');
//                                optgroup.attr('label', data[i].optiongroup.name);
//                                group = data[i].optiongroup.name;
//                                if (i === 0) groupPrevious = group;
//                                while (i < data.length && groupPrevious === group) {
//                                    optgroup.append("<option value='" + data[i].key + "'>" + data[i].value + "</option>");
//                                    i++;
//                                    if (i < data.length)
//                                        group = data[i].optiongroup.name;
//                                }
//                                $(reload).append(optgroup);
//                                groupPrevious = group;
//                            }
//                        } else {
//                            $.each(data, function (index, item) {
//                                if (defaultSelected == 1 && data.length == 1) {
//                                    $(reload).append("<option value='" + item.key + "' selected>" + item.value + "</option>");
//                                    uniqueSelected = true;
//                                } else {
//                                    $(reload).append("<option value='" + item.key + "'>" + item.value + "</option>");
//                                }

//                            });
//                        }
//                    }
//                })
//    .done(function () {
//        if (uniqueSelected == false) {
//            $(reload).val(optionSelected);
//            $(reload).prop('disabled', false);
//        } else {
//            $(reload).prop('disabled', 'disable');
//        }
//        if ($(reload).hasClass('select-multiple') || $(reload).hasClass('select2me')) $(reload).trigger('change');

//    });
//}
