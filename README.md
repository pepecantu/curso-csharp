<div align="center">

# 🎓 Curso de C# .NET

**Mis ejercicios, diagramas UML y código anotado del curso de C# .NET**

[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![.NET 11](https://img.shields.io/badge/.NET_11-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Visual Studio](https://img.shields.io/badge/Visual_Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)](https://visualstudio.microsoft.com/)
[![PlantUML](https://img.shields.io/badge/PlantUML-UML-E34F26?style=for-the-badge)](https://plantuml.com/)
[![HTML5](https://img.shields.io/badge/HTML5-E34F26?style=for-the-badge&logo=html5&logoColor=white)](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/)

📚 Curso de **Héctor de León** · 🌐 [metalcode.io](https://metalcode.io/)

[![Ver el código anotado en línea](https://img.shields.io/badge/📝_Ver_el_código_anotado_en_línea-1565C0?style=for-the-badge)](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/)

![Temas](https://img.shields.io/badge/temas-13-blue?style=flat-square)
![Capítulos](https://img.shields.io/badge/capítulos-2-blueviolet?style=flat-square)
![Estado](https://img.shields.io/badge/estado-en_curso-orange?style=flat-square)

</div>

---

## 📌 Contenido

- [🗂️ Qué hay en este repositorio](#️-qué-hay-en-este-repositorio)
- [🧭 Cómo estudiar cada tema](#-cómo-estudiar-cada-tema)
- [📘 Capítulo 1 · Introducción a C#](#-capítulo-1--introducción-a-c)
- [🧱 Capítulo 2 · Programación orientada a objetos](#-capítulo-2--programación-orientada-a-objetos)
- [🖼️ Galería de diagramas](#️-galería-de-diagramas)
- [▶️ Cómo ejecutarlo](#️-cómo-ejecutarlo)
- [🛠️ Herramientas](#️-herramientas)
- [🙌 Créditos](#-créditos)

---

## 🗂️ Qué hay en este repositorio

```text
📁 curso-csharp
├── 💻 CsharpCourse/            → Solución de Visual Studio, un proyecto por tema
│   └── CsharpCourse/
│       ├── Variables/  ·  Funciones/  ·  Herencia/  …
│       └── CsharpCourse.slnx
└── 📐 CsharpCourseUML/         → Material de estudio
    ├── 01-IntroduccionCSharp/  → Diagramas UML (.puml) de cada tema
    ├── 02-POO/                 → Diagramas UML (.puml) de cada tema
    ├── 📝 CodigoAnotado/       → Una página HTML por tema, explicada línea por línea
    └── 🖼️ out/                 → Imágenes PNG de los diagramas
```

| | Carpeta | Para qué sirve |
|:-:|---|---|
| 💻 | [`CsharpCourse`](CsharpCourse) | El código que se escribe durante el curso, listo para abrir y ejecutar en Visual Studio. |
| 📐 | [`CsharpCourseUML`](CsharpCourseUML) | Diagramas UML en PlantUML, para ver de un vistazo cómo funciona cada tema. |
| 📝 | [`CodigoAnotado`](CsharpCourseUML/CodigoAnotado) · [🌐 en línea](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/) | El código real de cada tema, con el nombre de cada parte y qué hace cada línea, el orden de ejecución y lo que imprime la consola. |

---

## 🧭 Cómo estudiar cada tema

Cada tema tiene **tres formas de verlo**:

| 1️⃣ Código | 2️⃣ UML | 3️⃣ Código anotado |
|:-:|:-:|:-:|
| 💻 `Program.cs` | 📐 `.puml` + 🖼️ `.png` | 📝 `.html` |
| Lo escribes y lo ejecutas | Ves la estructura y el flujo | Entiendes cada línea |

> [!TIP]
> Las páginas de código anotado se pueden leer en línea: **[pepecantu.github.io/curso-csharp](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/)**.
> En las tablas de abajo, cada 📝 abre la página del tema directamente.

---

## 📘 Capítulo 1 · Introducción a C#

| # | Tema | 💻 Código | 📐 UML | 🖼️ Diagrama | 📝 Anotado |
|:-:|---|:-:|:-:|:-:|:-:|
| 01 | 🔤 Variables | [`.cs`](CsharpCourse/CsharpCourse/Variables/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/01-Variables/Variables.puml) | [`.png`](CsharpCourseUML/out/Variables.png) | [🌐 Ver](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/01-Variables.html) |
| 02 | 🔢 Tipos de datos | [`.cs`](CsharpCourse/CsharpCourse/TipoDeDatos/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/02-TiposDeDatos/TiposDeDatos.puml) | [`.png`](CsharpCourseUML/out/TiposDeDatos.png) | [🌐 Ver](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/02-TiposDeDatos.html) |
| 03 | ⚙️ Funciones | [`.cs`](CsharpCourse/CsharpCourse/Funciones/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/03-Funciones/Funciones.puml) | [`.png`](CsharpCourseUML/out/Funciones.png) | [🌐 Ver](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/03-Funciones.html) |
| 04 | 🔀 Sentencia if / else if | [`.cs`](CsharpCourse/CsharpCourse/SentenciaIfElseIf/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/04-SentenciaIf/SentenciaIf.puml) | [`.png`](CsharpCourseUML/out/SentenciaIf.png) | [🌐 Ver](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/04-SentenciaIf.html) |
| 05 | 🎛️ Sentencia switch | [`.cs`](CsharpCourse/CsharpCourse/SetenciaSwitch/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/05-SentenciaSwitch/SentenciaSwitch.puml) | [`.png`](CsharpCourseUML/out/SentenciaSwitch.png) | [🌐 Ver](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/05-SentenciaSwitch.html) |
| 06 | 📦 Arreglos | [`.cs`](CsharpCourse/CsharpCourse/Arreglos/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/06-Arreglos/Arreglos.puml) | [`.png`](CsharpCourseUML/out/Arreglos.png) | [🌐 Ver](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/06-Arreglos.html) |
| 07 | 🔁 while y do while | [`.cs`](CsharpCourse/CsharpCourse/While/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/07-WhileDoWhile/WhileDoWhile.puml) | [`.png`](CsharpCourseUML/out/WhileDoWhile.png) | [🌐 Ver](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/07-WhileDoWhile.html) |
| 08 | 🔂 Ciclo for | [`.cs`](CsharpCourse/CsharpCourse/For/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/08-For/For.puml) | [`.png`](CsharpCourseUML/out/For.png) | [🌐 Ver](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/08-For.html) |

---

## 🧱 Capítulo 2 · Programación orientada a objetos

| # | Tema | 💻 Código | 📐 UML | 🖼️ Diagrama | 📝 Anotado |
|:-:|---|:-:|:-:|:-:|:-:|
| 09 | 🏗️ Clases y objetos | [`.cs`](CsharpCourse/CsharpCourse/ClasesYObjetos/Program.cs) | [`.puml`](CsharpCourseUML/02-POO/01-ClasesYObjetos/ClasesYObjetos.puml) | [`.png`](CsharpCourseUML/out/ClasesYObjetos.png) | [🌐 Ver](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/09-ClasesYObjetos.html) |
| 10 | 🔐 Propiedades | [`.cs`](CsharpCourse/CsharpCourse/Propiedades/Program.cs) | [`.puml`](CsharpCourseUML/02-POO/02-Propiedades/Propiedades.puml) | [`.png`](CsharpCourseUML/out/Propiedades.png) | [🌐 Ver](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/10-Propiedades.html) |
| 11 | ➕ Sobrecarga de métodos | [`.cs`](CsharpCourse/CsharpCourse/Sobrecarga/Program.cs) | [`.puml`](CsharpCourseUML/02-POO/03-Sobrecarga/Sobrecarga.puml) | [`.png`](CsharpCourseUML/out/Sobrecarga.png) | [🌐 Ver](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/11-Sobrecarga.html) |
| 12 | 🧬 Herencia | [`.cs`](CsharpCourse/CsharpCourse/Herencia/Program.cs) | [`.puml`](CsharpCourseUML/02-POO/04-Herencia/Herencia.puml) | [`.png`](CsharpCourseUML/out/Herencia.png) | [🌐 Ver](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/12-Herencia.html) |
| 13 | ♻️ Sobreescritura (virtual / override) | [`.cs`](CsharpCourse/CsharpCourse/Sobreescritura/Program.cs) | [`.puml`](CsharpCourseUML/02-POO/05-Sobreescritura/Sobreescritura.puml) | [`.png`](CsharpCourseUML/out/Sobreescritura.png) | [🌐 Ver](https://pepecantu.github.io/curso-csharp/CsharpCourseUML/CodigoAnotado/13-Sobreescritura.html) |

---

## 🖼️ Galería de diagramas

Haz clic en un tema para ver su diagrama UML.

**📘 Capítulo 1 · Introducción a C#**

<details>
<summary>🔤 <b>01 · Variables</b></summary>
<br>
<p align="center"><img src="CsharpCourseUML/out/Variables.png" alt="Diagrama UML: Variables" width="760"></p>
</details>
<details>
<summary>🔢 <b>02 · Tipos de datos</b></summary>
<br>
<p align="center"><img src="CsharpCourseUML/out/TiposDeDatos.png" alt="Diagrama UML: Tipos de datos" width="760"></p>
</details>
<details>
<summary>⚙️ <b>03 · Funciones</b></summary>
<br>
<p align="center"><img src="CsharpCourseUML/out/Funciones.png" alt="Diagrama UML: Funciones" width="760"></p>
</details>
<details>
<summary>🔀 <b>04 · Sentencia if / else if</b></summary>
<br>
<p align="center"><img src="CsharpCourseUML/out/SentenciaIf.png" alt="Diagrama UML: Sentencia if / else if" width="760"></p>
</details>
<details>
<summary>🎛️ <b>05 · Sentencia switch</b></summary>
<br>
<p align="center"><img src="CsharpCourseUML/out/SentenciaSwitch.png" alt="Diagrama UML: Sentencia switch" width="760"></p>
</details>
<details>
<summary>📦 <b>06 · Arreglos</b></summary>
<br>
<p align="center"><img src="CsharpCourseUML/out/Arreglos.png" alt="Diagrama UML: Arreglos" width="760"></p>
</details>
<details>
<summary>🔁 <b>07 · while y do while</b></summary>
<br>
<p align="center"><img src="CsharpCourseUML/out/WhileDoWhile.png" alt="Diagrama UML: while y do while" width="760"></p>
</details>
<details>
<summary>🔂 <b>08 · Ciclo for</b></summary>
<br>
<p align="center"><img src="CsharpCourseUML/out/For.png" alt="Diagrama UML: Ciclo for" width="760"></p>
</details>

**🧱 Capítulo 2 · Programación orientada a objetos**

<details>
<summary>🏗️ <b>09 · Clases y objetos</b></summary>
<br>
<p align="center"><img src="CsharpCourseUML/out/ClasesYObjetos.png" alt="Diagrama UML: Clases y objetos" width="760"></p>
</details>
<details>
<summary>🔐 <b>10 · Propiedades</b></summary>
<br>
<p align="center"><img src="CsharpCourseUML/out/Propiedades.png" alt="Diagrama UML: Propiedades" width="760"></p>
</details>
<details>
<summary>➕ <b>11 · Sobrecarga de métodos</b></summary>
<br>
<p align="center"><img src="CsharpCourseUML/out/Sobrecarga.png" alt="Diagrama UML: Sobrecarga de métodos" width="760"></p>
</details>
<details>
<summary>🧬 <b>12 · Herencia</b></summary>
<br>
<p align="center"><img src="CsharpCourseUML/out/Herencia.png" alt="Diagrama UML: Herencia" width="760"></p>
</details>
<details>
<summary>♻️ <b>13 · Sobreescritura (virtual / override)</b></summary>
<br>
<p align="center"><img src="CsharpCourseUML/out/Sobreescritura.png" alt="Diagrama UML: Sobreescritura (virtual / override)" width="760"></p>
</details>

---

## ▶️ Cómo ejecutarlo

**Con Visual Studio**

1. Abre `CsharpCourse/CsharpCourse/CsharpCourse.slnx`.
2. Haz clic derecho sobre el proyecto del tema → **Establecer como proyecto de inicio**.
3. Presiona <kbd>F5</kbd> o <kbd>Ctrl</kbd> + <kbd>F5</kbd>.

**Desde la terminal**

```powershell
dotnet run --project CsharpCourse/CsharpCourse/Herencia
```

> [!NOTE]
> Necesitas el **SDK de .NET 11**. Las carpetas `bin` y `obj` no se suben al repositorio: se generan solas al compilar.

---

## 🛠️ Herramientas

| | Herramienta | Uso |
|:-:|---|---|
| 💜 | **Visual Studio** | Escribir y ejecutar el código del curso |
| 💙 | **VS Code** + extensión PlantUML | Ver y editar los diagramas UML |
| 🌐 | **Navegador** | Leer las páginas de código anotado |
| 🤖 | **Claude** | Apoyo para generar los UML y el código anotado |

---

## 🙌 Créditos

<div align="center">

El contenido del curso pertenece a su autor.<br>
**Curso de C# .NET** · Autor: **Héctor de León** · 🌐 [metalcode.io](https://metalcode.io/)<br>
✅ Estas notas de estudio se comparten con autorización de Héctor de León (3 de diciembre de 2026).

Hecho con 💻 y ☕ mientras aprendo C#.

</div>
