// Motor compartido de las páginas de código anotado.
// Cada página define window.PAGINA y trae su código real en <script type="text/plain" id="codigo">.
(function () {
  const TEMAS = [
    { f: "01-Variables",       t: "Variables",                          c: "Introducción a C#" },
    { f: "02-TiposDeDatos",    t: "Tipos de datos",                     c: "Introducción a C#" },
    { f: "03-Funciones",       t: "Funciones",                          c: "Introducción a C#" },
    { f: "04-SentenciaIf",     t: "Sentencia if / else if",             c: "Introducción a C#" },
    { f: "05-SentenciaSwitch", t: "Sentencia switch",                   c: "Introducción a C#" },
    { f: "06-Arreglos",        t: "Arreglos",                           c: "Introducción a C#" },
    { f: "07-WhileDoWhile",    t: "while y do while",                   c: "Introducción a C#" },
    { f: "08-For",             t: "Ciclo for",                          c: "Introducción a C#" },
    { f: "09-ClasesYObjetos",  t: "Clases y objetos",                   c: "Programación orientada a objetos" },
    { f: "10-Propiedades",     t: "Propiedades",                        c: "Programación orientada a objetos" },
    { f: "11-Sobrecarga",      t: "Sobrecarga de métodos",              c: "Programación orientada a objetos" },
    { f: "12-Herencia",        t: "Herencia",                           c: "Programación orientada a objetos" },
    { f: "13-Sobreescritura",  t: "Sobreescritura (virtual / override)", c: "Programación orientada a objetos" },
    { f: "14-Json",            t: "JSON: serializar y deserializar",    c: "JSON y colecciones" },
    { f: "15-Lists",           t: "Listas (List&lt;T&gt;)",              c: "JSON y colecciones" },
    { f: "16-Foreach",         t: "Ciclo foreach",                      c: "JSON y colecciones" },
    { f: "17-ListMetodos",     t: "Métodos comunes de List",            c: "JSON y colecciones" },
    { f: "18-TiposAnonimos",   t: "Tipos anónimos",                     c: "JSON y colecciones" },
    { f: "19-Tuplas",          t: "Tuplas",                             c: "JSON y colecciones" },
    { f: "20-Excepciones",     t: "Excepciones: try, catch y finally",  c: "Excepciones y LINQ" },
    { f: "21-ExcepcionesPersonalizadas", t: "Excepciones personalizadas", c: "Excepciones y LINQ" },
    { f: "22-Linq",            t: "LINQ",                               c: "Excepciones y LINQ" },
    { f: "23-LinqJoin",        t: "LINQ Join",                          c: "Excepciones y LINQ" },
    { f: "24-BaseDeDatos",     t: "Base de datos con ADO.NET",          c: "Base de datos y Entity Framework" },
    { f: "25-EntityFramework", t: "Entity Framework",                   c: "Base de datos y Entity Framework" },
    { f: "26-ProgramacionFuncional", t: "Programación funcional",       c: "Programación funcional" },
  ];
  window.TEMAS = TEMAS;

  const FUENTE = `<p class="fuente"><b>Fuente:</b> <a href="https://metalcode.io/" target="_blank" rel="noopener">https://metalcode.io/</a> · Curso de C# .NET · Autor: Héctor de León</p>`;
  window.FUENTE = FUENTE;

  const COLORES = {
    archivo: ["#7a7f8c", "Archivo / namespace"],
    main:    ["#c0392b", "Program / Main"],
    funcion: ["#b26a00", "Funciones de apoyo"],
    clase:   ["#6a1b9a", "Clase"],
    base:    ["#2e7d32", "Clase base (padre)"],
    hija:    ["#1565c0", "Clase hija (derivada)"],
  };
  window.COLORES = COLORES;

  const KW = ["using","namespace","class","internal","static","void","string","int","double","char","bool","decimal",
    "private","public","new","return","base","this","if","else","switch","case","default","break","while","do","for",
    "true","false","null","get","set","value","virtual","override","and","or","not",
    "foreach","in","var","float"];
  const TIPOS_BASE = ["Console","DateTime","Program","List"];

  const esc = s => s.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");

  function hl(src, tipos) {
    const re = new RegExp(String.raw`(\/\/.*$)|(\$?"(?:[^"\\]|\\.)*")|('(?:[^'\\]|\\.)')|\b(${KW.join("|")})\b|\b(${tipos.join("|")})\b|(\b\d+(?:\.\d+)?[mMfFdD]?\b)|\b([A-Za-z_]\w*)(?=\s*\()|\b(_\w+)\b`, "g");
    const cls = ["", "cm", "st", "st", "kw", "ty", "nu", "me", "fi"];
    let out = "", last = 0, m;
    while ((m = re.exec(src))) {
      if (m[0] === "") { re.lastIndex++; continue; }
      out += esc(src.slice(last, m.index));
      const g = m.findIndex((x, i) => i > 0 && x !== undefined);
      out += `<span class="${cls[g]}">${esc(m[0])}</span>`;
      last = re.lastIndex;
    }
    return out + esc(src.slice(last));
  }

  // Líneas dentro de un comentario de bloque /* ... */ (hl() trabaja línea por línea y no los reconoce).
  function lineasDeBloque(lines) {
    const set = new Set();
    let dentro = false;
    lines.forEach((l, i) => {
      const t = l.trim();
      if (dentro || t.startsWith("/*")) {
        set.add(i + 1);
        if (!dentro && !t.includes("*/")) dentro = true;
        else if (dentro && t.includes("*/")) dentro = false;
      }
    });
    return set;
  }

  function emparejarLlaves(lines, bloque) {
    const sinTexto = l => l.replace(/\$?"(?:[^"\\]|\\.)*"/g, '""').replace(/'(?:[^'\\]|\\.)'/g, "''").replace(/\/\/.*$/, "");
    const pila = [], cierra = {}, abre = {};
    lines.forEach((l, i) => {
      if (bloque.has(i + 1)) return;
      for (const ch of sinTexto(l)) {
        if (ch === "{") pila.push(i + 1);
        else if (ch === "}") { const o = pila.pop(); if (o !== undefined) { cierra[o] = i + 1; abre[i + 1] = o; } }
      }
    });
    return { cierra, abre };
  }

  function nav(i) {
    const prev = TEMAS[i - 1], next = TEMAS[i + 1];
    return `<nav class="nav">
      ${prev ? `<a href="${prev.f}.html">← ${prev.f.slice(0, 2)} · ${prev.t}</a>` : "<span></span>"}
      <div class="centro">
        <a class="ir-inicio" href="https://pepecantu.com/" title="Volver a pepecantu.com">🏠 Inicio</a>
        <a href="index.html">Índice</a>
      </div>
      ${next ? `<a href="${next.f}.html">${next.f.slice(0, 2)} · ${next.t} →</a>` : "<span></span>"}
    </nav>`;
  }

  function render() {
    const P = window.PAGINA;
    const raw = document.getElementById("codigo").textContent.replace(/\r/g, "");
    const lines = raw.split("\n");
    if (lines.length && lines[lines.length - 1].trim() === "") lines.pop();
    const tipos = TIPOS_BASE.concat(P.tipos || []);
    const bloque = lineasDeBloque(lines);
    const { cierra, abre } = emparejarLlaves(lines, bloque);
    const sinUso = new Set(P.sinUso || []);
    const idx = TEMAS.findIndex(t => t.f === P.archivo);
    const tema = TEMAS[idx];

    const usados = [...new Set(P.bloques.map(b => b.color))];
    let h = `<div class="page">${nav(idx)}
      <header>
        <div class="kicker">Tema ${tema.f.slice(0, 2)} · ${tema.c}</div>
        <h1>${tema.t}</h1>
        ${FUENTE}
        <p class="src">Proyecto <b>${P.proyecto}</b> → <code>Program.cs</code> (el código real del curso).</p>
        <p>${P.resumen}</p>
        <p><b>Cómo leerlo:</b> a la izquierda, el nombre de cada parte; en el cuadro, el código con su número de línea; a la derecha, qué hace y para qué sirve. Pasa el mouse sobre una línea para resaltar su fila.</p>
        <div class="legend">${usados.map(c => `<span><i class="dot" style="background:${COLORES[c][0]}"></i>${COLORES[c][1]}</span>`).join("")}</div>
      </header>`;

    const faltan = [];
    let cubiertas = 0;
    P.bloques.forEach((b, bi) => {
      const [color] = COLORES[b.color];
      h += `<section><h2>${bi + 1} · ${b.titulo}</h2>${b.intro ? `<p class="intro">${b.intro}</p>` : ""}
        <div class="wrap"><div class="grid" style="--accent:${color}">`;
      for (let ln = b.de; ln <= b.a; ln++) {
        cubiertas++;
        const code = lines[ln - 1] ?? "";
        const t = code.trim();
        let [name, desc] = (P.notas && P.notas[ln]) || ["", ""];
        if (bloque.has(ln)) { /* comentario de bloque: no es una llave real */ }
        else if (t.startsWith("{")) { name = name || "Llave de apertura"; desc = desc || `Abre el bloque de lo declarado arriba; se cierra en la línea ${cierra[ln]}.`; }
        else if (t.startsWith("}")) { name = name || "Llave de cierre"; desc = desc || `Cierra el bloque que se abrió en la línea ${abre[ln]}.`; }
        if (t && !name) faltan.push(ln);
        const first = ln === b.de ? " first" : "", last = ln === b.a ? " last" : "";
        // El cuerpo va dentro de <span class="txt">: .code es flex y, sin ese envoltorio, el navegador
        // descarta los espacios sueltos entre palabras coloreadas ("class Program" salía "classProgram").
        const cuerpo = sinUso.has(ln) ? `<span class="gr">${esc(code)}</span>`
          : bloque.has(ln) ? `<span class="cm">${esc(code)}</span>` : hl(code, tipos);
        h += `<div class="row">
          <div class="name">${name ? `<b style="background:${color}">${name}</b>` : ""}</div>
          <div class="code${first}${last}"><span class="ln">${ln}</span><span class="txt">${cuerpo}</span></div>
          <div class="desc${desc ? "" : " empty"}">${desc || ""}</div></div>`;
      }
      h += `</div></div></section>`;
    });
    if (faltan.length) console.warn("Líneas sin nota:", faltan.join(", "));
    if (cubiertas !== lines.length) console.warn(`Bloques cubren ${cubiertas} líneas; el archivo tiene ${lines.length}.`);

    h += `<section class="flow"><h2>¿En qué orden se ejecuta?</h2><ol>${P.flujo.map(f => `<li>${f}</li>`).join("")}</ol></section>
      <section><h2>Lo que aparece en la consola</h2><div class="out">${esc(P.salida)}</div>
      ${P.salidaNota ? `<p class="out-nota">${P.salidaNota}</p>` : ""}</section>
      <section><div class="clave"><b>La idea clave:</b> ${P.clave}</div></section>
      <footer class="pie">${FUENTE}</footer>
      ${nav(idx)}</div>`;
    document.body.insertAdjacentHTML("beforeend", h);
  }

  if (window.PAGINA) render();
})();
