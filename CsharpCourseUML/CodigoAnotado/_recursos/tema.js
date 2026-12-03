// Tema claro/oscuro de las páginas de código anotado (mismos colores que pepecantu.com).
// Orden: 1) ?tema=claro|oscuro en la dirección (lo manda el portafolio y se recuerda),
//        2) lo que se eligió antes con el botón, 3) el modo del sistema.
// Se carga en <head> sin defer para aplicar el tema antes de pintar y que no parpadee.
(function () {
  const raiz = document.documentElement;
  const sistemaOscuro = window.matchMedia('(prefers-color-scheme: dark)');
  const valido = t => t === 'claro' || t === 'oscuro';

  // localStorage puede fallar (modo privado, cookies bloqueadas): sin él, solo no se recuerda.
  function leerTema() {
    try { return localStorage.getItem('tema'); } catch (e) { return null; }
  }
  function guardarTema(tema) {
    try { localStorage.setItem('tema', tema); } catch (e) { /* sin memoria, no pasa nada */ }
  }
  function temaActual() {
    return raiz.dataset.tema || (sistemaOscuro.matches ? 'oscuro' : 'claro');
  }

  const deLaDireccion = new URLSearchParams(location.search).get('tema');
  if (valido(deLaDireccion)) {
    guardarTema(deLaDireccion);
    raiz.dataset.tema = deLaDireccion;
  } else {
    const guardado = leerTema();
    if (valido(guardado)) raiz.dataset.tema = guardado;
  }

  function pintarBoton(boton) {
    const oscuro = temaActual() === 'oscuro';
    const texto = oscuro ? 'Cambiar a modo claro' : 'Cambiar a modo oscuro';
    boton.textContent = oscuro ? '☀️' : '🌙';
    boton.setAttribute('aria-label', texto);
    boton.title = texto;
  }

  // El botón flota arriba a la derecha; se crea aquí para no repetirlo en cada página.
  document.addEventListener('DOMContentLoaded', function () {
    const boton = document.createElement('button');
    boton.type = 'button';
    boton.className = 'boton-tema';
    pintarBoton(boton);
    boton.addEventListener('click', function () {
      const nuevo = temaActual() === 'oscuro' ? 'claro' : 'oscuro';
      raiz.dataset.tema = nuevo;
      guardarTema(nuevo);
      pintarBoton(boton);
    });
    sistemaOscuro.addEventListener('change', function () { pintarBoton(boton); });
    document.body.append(boton);
  });
})();
