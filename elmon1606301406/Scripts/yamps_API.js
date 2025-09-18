function show()
{
//заносим текст формы в переменную
    var t = $("input[name='our_object.address']").val();
//определяем координаты по адресу
ymaps.geocode(t,{results:1}).then(
function(res){  var MyGeoObj = res.geoObjects.get(0);

//извлечение координат
var GEO = MyGeoObj.geometry.getCoordinates()[0] + ', ' + MyGeoObj.geometry.getCoordinates()[1];
$("input[name='our_object.GEO']").val(GEO);

var myPlacemark = new ymaps.Placemark([MyGeoObj.geometry.getCoordinates()[0], MyGeoObj.geometry.getCoordinates()[1]]);
myMap.geoObjects.add(myPlacemark);
myMap.setCenter([MyGeoObj.geometry.getCoordinates()[0], MyGeoObj.geometry.getCoordinates()[1]], 17);

});
}

//function copy_address() {
  //      $('.ymaps-2-1-42-input__control').val($('input[name="our_object.address"]').val());

 //   $('input[name="our_object.address"]').change(function () {
   //     alert($('input[name="our_object.address"]').val());
        //$('input[name="our_object.address"]').val() = $('ymaps-2-1-42-input__control').val();
   // });
//}
