<div align="center">

# 🎓 Curso de C# .NET

**Mis ejercicios, diagramas UML y código anotado del curso de C# .NET**

[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![.NET 11](https://img.shields.io/badge/.NET_11-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Visual Studio](https://img.shields.io/badge/Visual_Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)](https://visualstudio.microsoft.com/)
[![PlantUML](https://img.shields.io/badge/PlantUML-UML-E34F26?style=for-the-badge)](https://plantuml.com/)
[![HTML5](https://img.shields.io/badge/HTML5-E34F26?style=for-the-badge&logo=html5&logoColor=white)](CsharpCourseUML/CodigoAnotado)

📚 Curso de **Héctor de León** · 🌐 [metalcode.io](https://metalcode.io/)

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
    ├── 01-IntroduccionCSharp/  → UML (.puml) + copia del código de cada tema
    ├── 02-POO/                 → UML (.puml) + copia del código de cada tema
    ├── 📝 CodigoAnotado/       → Una página HTML por tema, explicada línea por línea
    └── 🖼️ out/                 → Imágenes PNG de los diagramas
```

| | Carpeta | Para qué sirve |
|:-:|---|---|
| 💻 | [`CsharpCourse`](CsharpCourse) | El código que se escribe durante el curso, listo para abrir y ejecutar en Visual Studio. |
| 📐 | [`CsharpCourseUML`](CsharpCourseUML) | Diagramas UML en PlantUML, para ver de un vistazo cómo funciona cada tema. |
| 📝 | [`CodigoAnotado`](CsharpCourseUML/CodigoAnotado) | El código real de cada tema, con el nombre de cada parte y qué hace cada línea, el orden de ejecución y lo que imprime la consola. |

---

## 🧭 Cómo estudiar cada tema

Cada tema tiene **tres formas de verlo**:

| 1️⃣ Código | 2️⃣ UML | 3️⃣ Código anotado |
|:-:|:-:|:-:|
| 💻 `Program.cs` | 📐 `.puml` + 🖼️ `.png` | 📝 `.html` |
| Lo escribes y lo ejecutas | Ves la estructura y el flujo | Entiendes cada línea |

> [!TIP]
> Para ver las páginas de código anotado, descarga o clona el repositorio y abre
> `CsharpCourseUML/CodigoAnotado/index.html` en el navegador. Desde ahí puedes navegar entre los 13 temas.

---

## 📘 Capítulo 1 · Introducción a C#

| # | Tema | 💻 Código | 📐 UML | 🖼️ Diagrama | 📝 Anotado |
|:-:|---|:-:|:-:|:-:|:-:|
| 01 | 🔤 Variables | [`.cs`](CsharpCourse/CsharpCourse/Variables/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/01-Variables/Variables.puml) | [`.png`](CsharpCourseUML/out/Variables.png) | [`.html`](CsharpCourseUML/CodigoAnotado/01-Variables.html) |
| 02 | 🔢 Tipos de datos | [`.cs`](CsharpCourse/CsharpCourse/TipoDeDatos/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/02-TiposDeDatos/TiposDeDatos.puml) | [`.png`](CsharpCourseUML/out/TiposDeDatos.png) | [`.html`](CsharpCourseUML/CodigoAnotado/02-TiposDeDatos.html) |
| 03 | ⚙️ Funciones | [`.cs`](CsharpCourse/CsharpCourse/Funciones/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/03-Funciones/Funciones.puml) | [`.png`](CsharpCourseUML/out/Funciones.png) | [`.html`](CsharpCourseUML/CodigoAnotado/03-Funciones.html) |
| 04 | 🔀 Sentencia if / else if | [`.cs`](CsharpCourse/CsharpCourse/SentenciaIfElseIf/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/04-SentenciaIf/SentenciaIf.puml) | [`.png`](CsharpCourseUML/out/SentenciaIf.png) | [`.html`](CsharpCourseUML/CodigoAnotado/04-SentenciaIf.html) |
| 05 | 🎛️ Sentencia switch | [`.cs`](CsharpCourse/CsharpCourse/SetenciaSwitch/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/05-SentenciaSwitch/SentenciaSwitch.puml) | [`.png`](CsharpCourseUML/out/SentenciaSwitch.png) | [`.html`](CsharpCourseUML/CodigoAnotado/05-SentenciaSwitch.html) |
| 06 | 📦 Arreglos | [`.cs`](CsharpCourse/CsharpCourse/Arreglos/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/06-Arreglos/Arreglos.puml) | [`.png`](CsharpCourseUML/out/Arreglos.png) | [`.html`](CsharpCourseUML/CodigoAnotado/06-Arreglos.html) |
| 07 | 🔁 while y do while | [`.cs`](CsharpCourse/CsharpCourse/While/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/07-WhileDoWhile/WhileDoWhile.puml) | [`.png`](CsharpCourseUML/out/WhileDoWhile.png) | [`.html`](CsharpCourseUML/CodigoAnotado/07-WhileDoWhile.html) |
| 08 | 🔂 Ciclo for | [`.cs`](CsharpCourse/CsharpCourse/For/Program.cs) | [`.puml`](CsharpCourseUML/01-IntroduccionCSharp/08-For/For.puml) | [`.png`](CsharpCourseUML/out/For.png) | [`.html`](CsharpCourseUML/CodigoAnotado/08-For.html) |

---

## 🧱 Capítulo 2 · Programación orientada a objetos

| # | Tema | 💻 Código | 📐 UML | 🖼️ Diagrama | 📝 Anotado |
|:-:|---|:-:|:-:|:-:|:-:|
| 09 | 🏗️ Clases y objetos | [`.cs`](CsharpCourse/CsharpCourse/ClasesYObjetos/Program.cs) | [`.puml`](CsharpCourseUML/02-POO/01-ClasesYObjetos/ClasesYObjetos.puml) | [`.png`](CsharpCourseUML/out/ClasesYObjetos.png) | [`.html`](CsharpCourseUML/CodigoAnotado/09-ClasesYObjetos.html) |
| 10 | 🔐 Propiedades | [`.cs`](CsharpCourse/CsharpCourse/Propiedades/Program.cs) | [`.puml`](CsharpCourseUML/02-POO/02-Propiedades/Propiedades.puml) | [`.png`](CsharpCourseUML/out/Propiedades.png) | [`.html`](CsharpCourseUML/CodigoAnotado/10-Propiedades.html) |
| 11 | ➕ Sobrecarga de métodos | [`.cs`](CsharpCourse/CsharpCourse/Sobrecarga/Program.cs) | [`.puml`](CsharpCourseUML/02-POO/03-Sobrecarga/Sobrecarga.puml) | [`.png`](CsharpCourseUML/out/Sobrecarga.png) | [`.html`](CsharpCourseUML/CodigoAnotado/11-Sobrecarga.html) |
| 12 | 🧬 Herencia | [`.cs`](CsharpCourse/CsharpCourse/Herencia/Program.cs) | [`.puml`](CsharpCourseUML/02-POO/04-Herencia/Herencia.puml) | [`.png`](CsharpCourseUML/out/Herencia.png) | [`.html`](CsharpCourseUML/CodigoAnotado/12-Herencia.html) |
| 13 | ♻️ Sobreescritura (virtual / override) | [`.cs`](CsharpCourse/CsharpCourse/Sobreescritura/Program.cs) | [`.puml`](CsharpCourseUML/02-POO/05-Sobreescritura/Sobreescritura.puml) | [`.png`](CsharpCourseUML/out/Sobreescritura.png) | [`.html`](CsharpCourseUML/CodigoAnotado/13-Sobreescritura.html) |

<details>
<summary>🖼️ <b>Ver un ejemplo: el diagrama de Herencia</b></summary>
<br>

<p align="center">
  <img src="CsharpCourseUML/out/Herencia.png" alt="Diagrama UML de Herencia" width="700">
</p>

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
**Curso de C# .NET** · Autor: **Héctor de León** · 🌐 [metalcode.io](https://metalcode.io/)

Hecho con 💻 y ☕ mientras aprendo C#.

</div>
