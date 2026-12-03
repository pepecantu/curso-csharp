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
    // El botón dice lo que va a hacer: en claro ofrece oscuro y al revés.
    const texto = oscuro ? 'Pasar a modo claro' : 'Pasar a modo oscuro';
    boton.textContent = (oscuro ? '☀️ ' : '🌙 ') + texto;
    boton.title = texto;
  }

  // El botón va en una barra arriba a la derecha de la página; se crea aquí para no repetirlo en cada HTML.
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
    const barra = document.createElement('div');
    barra.className = 'barra-tema';
    barra.append(boton);
    const pagina = document.querySelector('.page') || document.body;
    pagina.prepend(barra);

    // Los enlaces "Inicio" llevan a pepecantu.com con el tema actual (?tema=claro|oscuro),
    // porque ese sitio es otro dominio y no puede leer lo que se guardó aquí.
    document.querySelectorAll('a.ir-inicio').forEach(function (enlace) {
      enlace.addEventListener('click', function () {
        const destino = new URL(enlace.getAttribute('href'), location.href);
        destino.searchParams.set('tema', temaActual());
        enlace.href = destino.href;
      });
    });

    // Flecha "Volver arriba": fija abajo a la derecha, aparece al bajar en las páginas largas.
    const subir = document.createElement('button');
    subir.type = 'button';
    subir.className = 'subir oculta';
    subir.textContent = '↑';
    subir.setAttribute('aria-label', 'Volver arriba');
    subir.title = 'Volver arriba';
    subir.addEventListener('click', function () {
      window.scrollTo({ top: 0 }); // suave si el CSS lo permite (scroll-behavior)
      boton.focus({ preventScroll: true });
    });
    document.body.append(subir);
    const revisar = function () { subir.classList.toggle('oculta', window.scrollY < 500); };
    window.addEventListener('scroll', revisar, { passive: true });
    revisar();
  });
})();
