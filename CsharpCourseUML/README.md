# Diagramas UML del curso de C#

Diagramas en PlantUML (`.puml`) hechos a partir del código del curso, con notas de POO.

## Organización

- Una carpeta por capítulo del curso (`01-IntroduccionCSharp`, `02-POO`, `03-JsonYColecciones`), y dentro una carpeta por tema, numerada en el orden del capítulo.
- El código ya no se copia aquí: cada tema enlaza a su `Program.cs` original en `CsharpCourse` y a su página de código anotado en `CodigoAnotado`.
- Excepción: `02-POO\01-ClasesYObjetos\Program.cs` se conserva porque tiene comentarios de estudio propios.
- Todas las imágenes exportadas van a `out\` en la raíz.

## Diagramas

### Capítulo 1: Introducción a C#

Temas: Creación de un proyecto, Variables, Tipos de datos, Funciones, Sentencia If, Sentencia Switch, Arreglos, While y Do While, For. Son diagramas de actividad (flujo del `Main`), porque casi no hay clases.

| Tema | Diagrama | Código | Código anotado |
|---|---|---|---|
| 01 Variables | [Variables.puml](01-IntroduccionCSharp/01-Variables/Variables.puml) | [Program.cs](../CsharpCourse/Variables/Program.cs) | [01-Variables.html](CodigoAnotado/01-Variables.html) |
| 02 Tipos de datos | [TiposDeDatos.puml](01-IntroduccionCSharp/02-TiposDeDatos/TiposDeDatos.puml) | [Program.cs](../CsharpCourse/TipoDeDatos/Program.cs) | [02-TiposDeDatos.html](CodigoAnotado/02-TiposDeDatos.html) |
| 03 Funciones | [Funciones.puml](01-IntroduccionCSharp/03-Funciones/Funciones.puml) | [Program.cs](../CsharpCourse/Funciones/Program.cs) | [03-Funciones.html](CodigoAnotado/03-Funciones.html) |
| 04 Sentencia If | [SentenciaIf.puml](01-IntroduccionCSharp/04-SentenciaIf/SentenciaIf.puml) | [Program.cs](../CsharpCourse/SentenciaIfElseIf/Program.cs) | [04-SentenciaIf.html](CodigoAnotado/04-SentenciaIf.html) |
| 05 Sentencia Switch | [SentenciaSwitch.puml](01-IntroduccionCSharp/05-SentenciaSwitch/SentenciaSwitch.puml) | [Program.cs](../CsharpCourse/SetenciaSwitch/Program.cs) | [05-SentenciaSwitch.html](CodigoAnotado/05-SentenciaSwitch.html) |
| 06 Arreglos | [Arreglos.puml](01-IntroduccionCSharp/06-Arreglos/Arreglos.puml) | [Program.cs](../CsharpCourse/Arreglos/Program.cs) | [06-Arreglos.html](CodigoAnotado/06-Arreglos.html) |
| 07 While y Do While | [WhileDoWhile.puml](01-IntroduccionCSharp/07-WhileDoWhile/WhileDoWhile.puml) | [Program.cs](../CsharpCourse/While/Program.cs) | [07-WhileDoWhile.html](CodigoAnotado/07-WhileDoWhile.html) |
| 08 For | [For.puml](01-IntroduccionCSharp/08-For/For.puml) | [Program.cs](../CsharpCourse/For/Program.cs) | [08-For.html](CodigoAnotado/08-For.html) |

### Capítulo 2: Programación Orientada a Objetos

| Tema | Diagrama | Código | Código anotado |
|---|---|---|---|
| 01 Clases y objetos | [ClasesYObjetos.puml](02-POO/01-ClasesYObjetos/ClasesYObjetos.puml) | [Program.cs](../CsharpCourse/ClasesYObjetos/Program.cs) · [con mis comentarios](02-POO/01-ClasesYObjetos/Program.cs) | [09-ClasesYObjetos.html](CodigoAnotado/09-ClasesYObjetos.html) |
| 02 Propiedades | [Propiedades.puml](02-POO/02-Propiedades/Propiedades.puml) | [Program.cs](../CsharpCourse/Propiedades/Program.cs) | [10-Propiedades.html](CodigoAnotado/10-Propiedades.html) |
| 03 Sobrecarga | [Sobrecarga.puml](02-POO/03-Sobrecarga/Sobrecarga.puml) | [Program.cs](../CsharpCourse/Sobrecarga/Program.cs) | [11-Sobrecarga.html](CodigoAnotado/11-Sobrecarga.html) |
| 04 Herencia | [Herencia.puml](02-POO/04-Herencia/Herencia.puml) | [Program.cs](../CsharpCourse/Herencia/Program.cs) | [12-Herencia.html](CodigoAnotado/12-Herencia.html) |
| 05 Sobreescritura | [Sobreescritura.puml](02-POO/05-Sobreescritura/Sobreescritura.puml) | [Program.cs](../CsharpCourse/Sobreescritura/Program.cs) | [13-Sobreescritura.html](CodigoAnotado/13-Sobreescritura.html) |

### Capítulo 3: JSON y colecciones

| Tema | Diagrama | Código | Código anotado |
|---|---|---|---|
| 01 JSON: serializar y deserializar | [Json.puml](03-JsonYColecciones/01-Json/Json.puml) | [Program.cs](../CsharpCourse/Json/Program.cs) | [14-Json.html](CodigoAnotado/14-Json.html) |
| 02 Listas (`List<T>`) | [Lists.puml](03-JsonYColecciones/02-Lists/Lists.puml) | [Program.cs](../CsharpCourse/Lists/Program.cs) | [15-Lists.html](CodigoAnotado/15-Lists.html) |
| 03 Ciclo foreach | [Foreach.puml](03-JsonYColecciones/03-Foreach/Foreach.puml) | [Program.cs](../CsharpCourse/Foreach/Program.cs) | [16-Foreach.html](CodigoAnotado/16-Foreach.html) |
| 04 Métodos comunes de List | [ListMetodos.puml](03-JsonYColecciones/04-ListMetodos/ListMetodos.puml) | [Program.cs](../CsharpCourse/LISTCommonMethods/Program.cs) | [17-ListMetodos.html](CodigoAnotado/17-ListMetodos.html) |
| 05 Tipos anónimos | [TiposAnonimos.puml](03-JsonYColecciones/05-TiposAnonimos/TiposAnonimos.puml) | [Program.cs](../CsharpCourse/TiposAnonimos/Program.cs) | [18-TiposAnonimos.html](CodigoAnotado/18-TiposAnonimos.html) |
| 06 Tuplas | [Tuplas.puml](03-JsonYColecciones/06-Tuplas/Tuplas.puml) | [Program.cs](../CsharpCourse/Tuplas/Program.cs) | [19-Tuplas.html](CodigoAnotado/19-Tuplas.html) |

## Cómo verlos en VS Code

1. Abre esta carpeta: `code D:\Archivos\HdeLeon\CsharpCourseUML`
2. Abre un `.puml` y presiona **Alt+D** para la vista previa.
3. Para guardar la imagen: **Ctrl+Shift+P** → `PlantUML: Export Current Diagram` → se guarda en `out\`.
