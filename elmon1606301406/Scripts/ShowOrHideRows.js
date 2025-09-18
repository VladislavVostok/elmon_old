$.fn.dataTableExt.oSort['ruDate-asc'] = function (a, b) {
    a = a.split(/\D+/).reverse().join('');
    b = b.split(/\D+/).reverse().join('');
    return ((a < b) ? -1 : ((a > b) ? 1 : 0));
};
$.fn.dataTableExt.oSort['ruDate-desc'] = function (a, b) {
    a = a.split(/\D+/).reverse().join('');
    b = b.split(/\D+/).reverse().join('');
    return ((a > b) ? -1 : ((a < b) ? 1 : 0));
};

function ShowOrHide(id) {
    var vis = ($("#" + id).prop("checked")) ? "table-cell" : "none";
    $(".table th:nth-child(" + id + "), .table tr td:nth-child(" + id + ")").attr("style", "display:" + vis);
}

function HideProblems(id) {
    $(".table tbody tr:nth-child(" + id + ")").attr("style", "display: none");
}

function CorrectHidden(namechecked, namehidden) {
    var hide = ($('input[name="' + namechecked + '"]').prop("checked")) ? "False" : "True";
    $('input[name="' + namehidden + '"]').attr("value", hide);
}

$(document).ready(function () {
    var events_table = $('#events_table').DataTable({
       "aoColumns": [
				null,
				null,
				null,
				{
				    "sType": "ruDate",
                    "aTargets" : 4
				},
                null
       ],
        "order": [[4, "desc"]]
    });
});