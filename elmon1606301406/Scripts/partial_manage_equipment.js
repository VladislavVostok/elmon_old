/*$('#send_button').click(function () {
    var testData =
        {   
            'TestStr1': $("#ajaxTesStr3-1").val(),
            'TestStr2': $("#ajaxTesStr3-2").val(),
            'TestStr3': $("#ajaxTesStr3-3").val(),
            'TestStr4': $("#ajaxTesStr3-4").val()
        };

    $.ajax({
        type: "POST",
        url: "/Home/AjaxTest3",
        data: JSON.stringify(testData),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: successFunc,
        error: errorFunc
    });
});*/



function send_form() {

       var myform = $('#manage_equipment_bunker_s');

        myform.submit();

}