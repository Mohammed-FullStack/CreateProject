var map;

function initMap() {
    if (document.getElementById('locationmap')) {
        map = new google.maps.Map(document.getElementById('locationmap'), {
            center: { lat: 40.4391355, lng: -3.7234434 },
            zoom: 14,
            mapTypeControl: true,
            mapTypeControlOptions: {
                style: google.maps.MapTypeControlStyle.DROPDOWN_MENU,
                mapTypeIds: [
                  google.maps.MapTypeId.ROADMAP,
                  google.maps.MapTypeId.TERRAIN,
                  google.maps.MapTypeId.SATELLITE
                ]
            },
        });
    }
}

function refreshLocationByAddress() {
    // limpio las coordenadas
    document.getElementById('latitude').value = "";
    document.getElementById('longitude').value = "";
    // pinto el mapa otra vez
    var geocoder = new google.maps.Geocoder();

    var province = document.getElementById('idProvince');
    var strProvince = "";

    if (province != null && province != undefined) {
        var item = province.item(province.selectedIndex);
        if (item != null && item != undefined) {
            strProvince = item.text;
        }
    }
    
    var town = document.getElementById('idTown');
    var strTown = "";

    if (town != null && town != undefined) {
        var item = town.item(town.selectedIndex);
        if (item != null && item != undefined) {
            strTown = item.text;
        }
    }

    initMap();
    var addressForGeolocation = document.getElementById('streetAddress').value + " " + document.getElementById('numberAddress').value + " " + strTown + " " + strProvince;
    document.getElementById('addressForGeolocation').value = addressForGeolocation;
    if (addressForGeolocation != '' ) {
        geocoder.geocode({ 'address': addressForGeolocation }, geocodeMySuscess);
    }
}

function refreshLocation() {
    // pinto el mapa otra vez con las nuevas coordenadas
    var latitude = document.getElementById('latitude').value;
    var longitude = document.getElementById('longitude').value;

    
    var fLatitude = 0;
    var fLongitude = 0;

    if (latitude != "") {
        fLatitude = latitude.toString().replace(",", ".");
    }
    
    if (longitude != "") {
        fLongitude = longitude.toString().replace(",", ".");
    }
    
    initMap();
    map.setZoom(18);
    map.setCenter(new google.maps.LatLng(parseFloat(fLatitude), parseFloat(fLongitude)));
    var marker = new google.maps.Marker({
        position: new google.maps.LatLng(parseFloat(fLatitude), parseFloat(fLongitude)),
        map: map
    });
    var image = 'Assets/images/beachflag.png';
    var infowindow = new google.maps.InfoWindow({
        content: "<div id='content'><b>" + latitude.replace(",", ".") + "," + longitude.replace(",", ".") + "</b></div>",
        icon: image
    });

    marker.addListener('click', function () {
        infowindow.open(marker.get('map'), marker);
    });
}

function initializeMap(infoEstates) {

    var myOptions = {
        zoom: 14,
        center: { lat: 40.4391355, lng: -3.7234434 },
        mapTypeControl: true,
        mapTypeControlOptions: {
            style: google.maps.MapTypeControlStyle.DROPDOWN_MENU,
            mapTypeIds: [
              google.maps.MapTypeId.ROADMAP,
              google.maps.MapTypeId.TERRAIN,
              google.maps.MapTypeId.SATELLITE
            ]
        },
        navigationControl: true,
        scrollwheel: true,
        streetViewControl: true
    };

    //inicializa el mapa
    map = new google.maps.Map(document.getElementById('locationmap'), myOptions);
 
    var input = document.getElementById('addressForGeolocation');
    var options = {
        componentRestrictions: { country: "es" },
    };
    var autocomplete = new google.maps.places.Autocomplete(input, options);

    var geocoder = new google.maps.Geocoder();

    var latitude = document.getElementById('latitude').value;
    var longitude = document.getElementById('longitude').value;

    var existInputAddressForGeolocation = document.getElementById('') !== undefined &&
                                          document.getElementById('addressForGeolocation') !== null && (latitude == 0 || longitude == 0); // si no hay coordenadas guardadas

    // si no tiene coordenadas guardadas las busca con la  direccion
    if (existInputAddressForGeolocation) {
        var addressForGeolocation = document.getElementById('addressForGeolocation').value;
        
        if (addressForGeolocation != '' && (latitude == 0 || longitude == 0)) {
            geocoder.geocode({ 'address': addressForGeolocation }, geocodeMySuscess);
        }
    }

    // se pintan en el mapa con las coordenadas almacenadas en la base de datos
    var existEstates = typeof infoEstates !== "undefined" && infoEstates != null;

    var drawMarker = (existEstates && !existInputAddressForGeolocation);
    if (drawMarker) {
        
        var i;

        for (i = 0; i < infoEstates.length; i += 1) {
            map.setZoom(18);
            map.setCenter(new google.maps.LatLng(parseFloat(infoEstates[i].Latitude), parseFloat(infoEstates[i].Longitude)));
            var marker = new google.maps.Marker({
                position: new google.maps.LatLng(parseFloat(infoEstates[i].Latitude), parseFloat(infoEstates[i].Longitude)),
                map: map
            });

            marker.setIcon('//maps.google.com/mapfiles/ms/icons/blue-dot.png');

         
            attachMyMessage(marker, infoEstates[i]);
        }
        
    }


}


function attachMyMessage(marker, estate) {
 
    var image = 'Assets/images/beachflag.png';
    var infowindow = new google.maps.InfoWindow({
        content: "<div id='content'><b>" + estate.StreetName +" "+ estate.Town + '(' + estate.Province + ')' + "</b></div>",
        icon: image
    });

    marker.addListener('click', function () {
        infowindow.open(marker.get('map'), marker);
    });
}

function geocodeMySuscess(results, status) {
    if (status === google.maps.GeocoderStatus.OK) {
        if (typeof infoEstates !== "undefined" && infoEstates != null) {
            map.setCenter(results[0].geometry.location);
            map.setZoom(18);

          
            var i;
            for (i = 0; i < infoEstates.length; i += 1) {
                // si no hay latitud o longitud metida se guardan las que 
                // calcula por la direccion
                var latitude = document.getElementById('latitude').value;
                var longitude = document.getElementById('longitude').value;
                if (latitude == 0) {
                    var strLat = results[0].geometry.location.lat();
                    document.getElementById('latitude').value = strLat.toString().replace(".", ",");
                    infoEstates[i].Latitude = results[0].geometry.location.lat();
                }

                if (longitude == 0) {
                    var strlong = results[0].geometry.location.lng();
                    document.getElementById('longitude').value = strlong.toString().replace(".", ",");
                    infoEstates[i].Longitude = results[0].geometry.location.lng();
                }
            }
            
            var markerPosition = new google.maps.Marker({
                map: map,
                position: results[0].geometry.location
            });

            var image = 'Assets/images/beachflag.png';
            var infowindow = new google.maps.InfoWindow({
                content: "<div id='content'><b>" + document.getElementById('addressForGeolocation').value + "</b></div>",
                icon: image
            });

            markerPosition.addListener('click', function() {
                infowindow.open(markerPosition.get('map'), markerPosition);
            });


        } else {
            map.setCenter(results[0].geometry.location);
            map.setZoom(18);

            // si no hay latitud o longitud metida se guardan las que 
            // calcula por la direccion
            var latitude = document.getElementById('latitude').value;
            var longitude = document.getElementById('longitude').value;
            if (latitude == 0) {
                var strLat = results[0].geometry.location.lat();
                document.getElementById('latitude').value = strLat.toString().replace(".", ",");
            }

            if (longitude == 0) {
                var strlong = results[0].geometry.location.lng();
                document.getElementById('longitude').value = strlong.toString().replace(".", ",");
            }

            var markerPosition = new google.maps.Marker({
                map: map,
                position: results[0].geometry.location
            });

            var image = 'Assets/images/beachflag.png';
            var infowindow = new google.maps.InfoWindow({
                content: "<div id='content'><b>" + document.getElementById('addressForGeolocation').value + "</b></div>",
                icon: image
            });

            markerPosition.addListener('click', function () {
                infowindow.open(markerPosition.get('map'), markerPosition);
            });
        }
    } else {
        putErrorMap();
    }
}


function getCoordinates(address) {
    var geocoder = new google.maps.Geocoder();
    geocoder.geocode({ 'address': address }, submitFormGeolocation);
}

function submitFormGeolocation(results, status) {
    if (status === google.maps.GeocoderStatus.OK) {
        var longitude = results[0].geometry.location.lng();
        var latitude = results[0].geometry.location.lat();

        $("#longitudeGeolocation").val(longitude);
        $("#latitudeGeolocation").val(latitude);

        //$("form#fSearchGeolocation").submit();
        $("form#fSearchGeolocation").off('submit').submit();
    }
    else {
        //putErrorMap();
    }
}

//function putErrorMap() {
//    $("#addressForGeolocation").removeClass("form-control"");
//    $("#addressForGeolocation").removeClass("text-box");
//    $("#addressForGeolocation").removeClass("single-line");
//    $("#addressForGeolocation").removeClass("valid");

//    $(".form-group").addClass("has-error");
//    $("#addressForGeolocation").addClass("input-validation-error");
//    $("#addressForGeolocation").addClass("form-control"");
//    $("#addressForGeolocation").addClass("text-box");
//    $("#addressForGeolocation").addClass("single-line");
//    $("#addressForGeolocation").attr("aria-invalid", true);


//    var validator = $("#fSearchGeolocation").validate();
//    var txtErr = $("#textErrorMap").text();
//    validator.showErrors({ "addressForGeolocation": txtErr });

//    $("#addressForGeolocation-error").addClass("field-validation-error");
//    $("#addressForGeolocation-error").addClass("text-danger");
//    $("#addressForGeolocation-error").attr("data-valmsg-for", "name");
//    $("#addressForGeolocation-error").attr("data-valmsg-replace", true);
//}