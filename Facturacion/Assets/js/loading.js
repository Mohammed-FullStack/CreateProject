// Se abre una capa para indicar que se esta realizando una acción
function openLoading(element) {
    if ((typeof element === "undefined") || (element == null)) {
        $('<div id="box-loading" class="box-loader"></div>').appendTo('body');
    }
    else {
        $('<div class="box-loader"></div>').appendTo(element);
    }
}

// Se cierra una capa para indicar que se esta realizando una acción
function closeLoading() {
    $('#box-loading').remove();
}


if (typeof jQuery !== "undefined") {
    $(document).ready(function() {
        // Loading entre páginas
        openLoading();
        $(window).load(function() {
            closeLoading();
        });
        $(window).on('beforeunload', function() {
            openLoading();
        });

    });
}