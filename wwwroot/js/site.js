// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Asegúrate de que este script se cargue en tu página

// 1. Obtiene la referencia al modal
var modalConfirmar = document.getElementById('modalConfirmarEliminar');

// 2. Escucha el evento 'show.bs.modal'
modalConfirmar.addEventListener('show.bs.modal', function (event) {

  // 3. Obtiene el botón que disparó el modal
  var boton = event.relatedTarget;

  // 4. Extrae los datos del botón
  var id = boton.getAttribute('data-id');
  var nombre = boton.getAttribute('data-nombre');

  // 5. Inserta los datos en el modal
  var textoNombre = modalConfirmar.querySelector('#nombreProductoModal');
  var inputId = modalConfirmar.querySelector('#idProductoModal');

  textoNombre.textContent = nombre;
  inputId.value = id;
});