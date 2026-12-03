# Diagramas UML del curso de C#

Diagramas en PlantUML (`.puml`) hechos a partir del código del curso, con notas de POO.

## Organización

- Una carpeta por capítulo del curso (`01-IntroduccionCSharp`, `02-POO`), y dentro una carpeta por tema, numerada en el orden del capítulo.
- En el capítulo 1, cada carpeta lleva una copia del `Program.cs` del curso junto al `.puml`.
- En el capítulo 2, el `.cs` va junto al `.puml` (copia del curso, o el código propio del diagrama).
- Todas las imágenes exportadas van a `out\` en la raíz.

## Diagramas

### Capítulo 1: Introducción a C#

Temas: Creación de un proyecto, Variables, Tipos de datos, Funciones, Sentencia If, Sentencia Switch, Arreglos, While y Do While, For. Son diagramas de actividad (flujo del `Main`), porque casi no hay clases.

| Tema | Diagrama | Código fuente |
|---|---|---|
| 01 Variables | [Variables.puml](01-IntroduccionCSharp/01-Variables/Variables.puml) | [Program.cs](01-IntroduccionCSharp/01-Variables/Program.cs) (copia de `CsharpCourse/Variables/Program.cs`) |
| 02 Tipos de datos | [TiposDeDatos.puml](01-IntroduccionCSharp/02-TiposDeDatos/TiposDeDatos.puml) | [Program.cs](01-IntroduccionCSharp/02-TiposDeDatos/Program.cs) (copia de `CsharpCourse/TipoDeDatos/Program.cs`) |
| 03 Funciones | [Funciones.puml](01-IntroduccionCSharp/03-Funciones/Funciones.puml) | [Program.cs](01-IntroduccionCSharp/03-Funciones/Program.cs) (copia de `CsharpCourse/Funciones/Program.cs`) |
| 04 Sentencia If | [SentenciaIf.puml](01-IntroduccionCSharp/04-SentenciaIf/SentenciaIf.puml) | [Program.cs](01-IntroduccionCSharp/04-SentenciaIf/Program.cs) (copia de `CsharpCourse/SentenciaIfElseIf/Program.cs`) |
| 05 Sentencia Switch | [SentenciaSwitch.puml](01-IntroduccionCSharp/05-SentenciaSwitch/SentenciaSwitch.puml) | [Program.cs](01-IntroduccionCSharp/05-SentenciaSwitch/Program.cs) (copia de `CsharpCourse/SetenciaSwitch/Program.cs`) |
| 06 Arreglos | [Arreglos.puml](01-IntroduccionCSharp/06-Arreglos/Arreglos.puml) | [Program.cs](01-IntroduccionCSharp/06-Arreglos/Program.cs) (copia de `CsharpCourse/Arreglos/Program.cs`) |
| 07 While y Do While | [WhileDoWhile.puml](01-IntroduccionCSharp/07-WhileDoWhile/WhileDoWhile.puml) | [Program.cs](01-IntroduccionCSharp/07-WhileDoWhile/Program.cs) (copia de `CsharpCourse/While/Program.cs`) |
| 08 For | [For.puml](01-IntroduccionCSharp/08-For/For.puml) | [Program.cs](01-IntroduccionCSharp/08-For/Program.cs) (copia de `CsharpCourse/For/Program.cs`) |

### Capítulo 2: Programación Orientada a Objetos

| Tema | Diagrama | Código fuente |
|---|---|---|
| 01 Clases y objetos | [ClasesYObjetos.puml](02-POO/01-ClasesYObjetos/ClasesYObjetos.puml) | [Program.cs](02-POO/01-ClasesYObjetos/Program.cs) |
| 02 Propiedades | [Propiedades.puml](02-POO/02-Propiedades/Propiedades.puml) | [Program.cs](02-POO/02-Propiedades/Program.cs) (copia de `CsharpCourse/Propiedades/Program.cs`) |
| 03 Sobrecarga | [Sobrecarga.puml](02-POO/03-Sobrecarga/Sobrecarga.puml) | [Program.cs](02-POO/03-Sobrecarga/Program.cs) (copia de `CsharpCourse/Sobrecarga/Program.cs`) |
| 04 Herencia | [Herencia.puml](02-POO/04-Herencia/Herencia.puml) | [Program.cs](02-POO/04-Herencia/Program.cs) |
| 05 Sobreescritura | [Sobreescritura.puml](02-POO/05-Sobreescritura/Sobreescritura.puml) | [Program.cs](02-POO/05-Sobreescritura/Program.cs) (copia de `CsharpCourse/Sobreescritura/Program.cs`) |

## Cómo verlos en VS Code

1. Abre esta carpeta: `code D:\Archivos\HdeLeon\CsharpCourseUML`
2. Abre un `.puml` y presiona **Alt+D** para la vista previa.
3. Para guardar la imagen: **Ctrl+Shift+P** → `PlantUML: Export Current Diagram` → se guarda en `out\`.
