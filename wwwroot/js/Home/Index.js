$(document).ready(function () {
    const tabla = $('#productosTable');

    if (tabla.length) {
        tabla.DataTable({
            dom: 'Bfrtip',
            buttons: [
                {
                    extend: 'excelHtml5',
                    text: '<i class="bi bi-file-earmark-excel"></i> Descargar Excel',
                    className: 'btn btn-success me-2'
                },
                {
                    extend: 'pdfHtml5',
                    text: '<i class="bi bi-file-earmark-pdf"></i> Descargar PDF',
                    className: 'btn btn-danger'
                }
            ],
            paging: true,
            searching: true,
            pageLength: 10,
            lengthMenu: [5, 10, 25, 50, 100],
            language: {
                url: '//cdn.datatables.net/plug-ins/1.13.6/i18n/es-ES.json'
            }
        });
    }
});