function sendMessage(id) {
    var puskatel1_on 
    var puskatel1_off


    var state = document.getElementById('puskatel1').value;
    switch (state) {
        case 'on':
            var isAlert = confirm("Вы уверенны, что хотите включить нагрузку?");
            if (isAlert) {
                var name = "@Model.object_name";
                var myform = document.getElementById('post_form');
                myform.onsubmit = function () {
                    document.getElementById('pusk_id').value = 1;
                    document.getElementById('pusk_state').value = 1;
                    document.getElementById('object_name').value = name;
                    var myButton_on = document.getElementById('puskatel1_on');
                    myButton_on.disabled = true;
                    document.getElementById('puskatel1_form_on').value = 'true';
                    var myButton_off = document.getElementById('puskatel1_off');
                    myButton_off.disabled = false;
                    document.getElementById('puskatel1_form_off').value = 'false';
                    document.getElementById("message").innerHTML = "Подождите идёт включение устройства...";
                    myform.submit();
                };
            }
            break;
        case 'off':
            var isAlert = confirm("Вы уверены, что хотите отключить накрузку?");
            if (isAlert) {

                var myform = document.getElementById('post_form');
                myform.onsubmit = function () {
                    document.getElementById('pusk_id').value = 1;
                    document.getElementById('pusk_state').value = 0;
                    document.getElementById('object_name').value = "@Model.object_name";
                    var myButton_off = document.getElementById('puskatel1_off');
                    myButton_off.disabled = true;
                    document.getElementById('puskatel1_form_off').value = 'true';
                    var myButton_on = document.getElementById('puskatel1_on');
                    myButton_on.disabled = false;
                    document.getElementById('puskatel1_form_on').value = 'false';
                    document.getElementById("message").innerHTML = "Подождите идёт выключение устройства...";
                    myform.submit();
                };
            }
            break;
        case 'netral':
            var myform = document.getElementById('post_form');
            myform.onsubmit = function () {
                document.getElementById('pusk_id').value = -1;
                document.getElementById('object_name').value = "@Model.object_name";
                myform.submit();
            };
            break;
    }
}