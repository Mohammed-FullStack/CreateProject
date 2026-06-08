var infoEstates;

$(document).ready(function () {
    // Geolocalización por dirección
    //$('#fSearchGeolocation').submit(function(event) {
    //    event.preventDefault();

    //    getCoordinates($('#addressForGeolocation').val());
    //});

    // Mapa de localización
    $('.location-map').each(function () {
        infoEstates = null;
        if (($('.coordinates').length > 0) && ($(".coordinates").html()!="")) {
            infoEstates = JSON.parse($(".coordinates").html());
        }
        initializeMap(infoEstates);
    });

    // Mapa de la ficha del inmueble
    //$('.details-map').each(function() {
    //    var  location = {
    //        Latitude: $('#latitude').html(),
    //        Longitude: $('#longitude').html()
    //    };
    //    initilizeDetailMap(location);
    //});
    
});
