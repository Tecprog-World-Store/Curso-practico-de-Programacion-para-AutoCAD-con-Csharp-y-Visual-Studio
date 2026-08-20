<div align="center">
  <img src="src/logo-tecprog-world.png" alt="Tecprog World E.I.R.L." width="245">

# Curso práctico de Programación para AutoCAD con C# y Visual Studio

**Tecprog World E.I.R.L. · TW Educa**

Automatización CAD mediante **C#**, **AutoCAD .NET API**, **Visual Studio 2022**,
**.NET 8**, DLLs cargables con `NETLOAD` y ejemplos aplicados a ingeniería.

</div>

> El archivo `src/logo-tecprog-world.png` está versionado y NO se encuentra en
> `.gitignore`. Reemplace el marcador incluido por el logo institucional real
> manteniendo exactamente el mismo nombre.

## 1. Entorno principal del curso

Esta edición está diseñada principalmente para:

- Windows 10/11 de 64 bits;
- AutoCAD 2026;
- Visual Studio 2022;
- .NET 8 SDK;
- AutoCAD .NET API;
- ObjectARX SDK 2026 o referencias administradas de AutoCAD 2026.

También se incluye una guía para AutoCAD 2025 y una nota de migración a AutoCAD
2027. No mezcle DLLs de distintas versiones de AutoCAD en un mismo proyecto.

## 2. Por qué AutoCAD 2026

AutoCAD 2025 y 2026 usan .NET 8. La edición 2026 permite mantener Visual Studio
2022 como entorno de desarrollo y es una base moderna y coherente para un curso
introductorio.

AutoCAD 2027 cambia nuevamente el entorno administrado; consulte
`docs/14_MIGRACION_AUTOCAD_2027.md`.

## 3. Referencias AutoCAD .NET

Los plugins utilizan principalmente:

```text
AcCoreMgd.dll
AcDbMgd.dll
AcMgd.dll
```

Se recomienda referenciarlas desde el ObjectARX SDK correspondiente a la versión
de AutoCAD. Las referencias utilizan `Private=false` / Copy Local=False para evitar
copiar las DLL de AutoCAD junto al plugin.

## 4. Configurar la ruta de AutoCAD

El repositorio utiliza una variable de entorno:

```text
AUTOCAD_DIR
```

Ejemplo para AutoCAD 2026:

```bat
setx AUTOCAD_DIR "C:\Program Files\Autodesk\AutoCAD 2026"
```

Cierre y vuelva a abrir Visual Studio después de definirla.

Compruebe:

```bat
echo %AUTOCAD_DIR%
dir "%AUTOCAD_DIR%\AcCoreMgd.dll"
dir "%AUTOCAD_DIR%\AcDbMgd.dll"
dir "%AUTOCAD_DIR%\AcMgd.dll"
```

También puede utilizar una ruta al directorio `inc` del ObjectARX SDK.

## 5. Solución del curso

Abra:

```text
TW.AutoCAD.Course.sln
```

La solución contiene:

```text
TW.AutoCAD.Core
TW.AutoCAD.Mod01
TW.AutoCAD.Mod02
TW.AutoCAD.Mod03
TW.AutoCAD.FluidTools
TW.AutoCAD.Core.Tests
```

## 6. Módulo 1 — Primer comando y diagnóstico

Comandos principales:

```text
TWHELLO
TWINFO
TWSELECTINFO
TWCOUNT
TWDWGINFO
```

Conceptos:

- `CommandMethod`;
- `Application.DocumentManager`;
- `Document`;
- `Editor`;
- `Database`;
- `PromptEntityOptions`;
- `PromptEntityResult`;
- lectura segura dentro de `Transaction`.

## 7. Módulo 2 — Entidades y dibujo

Comandos:

```text
TWLINE
TWCIRCLE
TWRECT
TWPIPE2D
TWLAYER
TWTEXT
TWGRID
TWCHANNEL2D
```

Se crean:

- líneas;
- polilíneas;
- círculos;
- textos;
- capas;
- geometría paramétrica;
- esquemas técnicos simplificados.

## 8. Módulo 3 — Bloques, atributos y datos

Comandos:

```text
TWMAKEVALVEBLOCK
TWINSERTVALVE
TWLISTBLOCKS
TWEXPORTBLOCKS
TWIMPORTPOINTS
TWLAYERCHECK
TWLAYERSREPORT
```

Se estudian:

- `BlockTable`;
- `BlockTableRecord`;
- `BlockReference`;
- `AttributeDefinition`;
- `AttributeReference`;
- CSV;
- extracción de información;
- validación de estándares CAD.

## 9. Módulo 4 — Proyecto final

Plugin:

**TW AutoCAD FluidTools**

Comandos:

```text
TWFTHELP
TWDRAWPIPENET
TWPIPELABEL
TWPIPEHYDRAULICS
TWEXPORTPIPECSV
TWIMPORTNODES
TWPROJECTREPORT
TWVALIDATEDRAWING
```

El proyecto combina CAD + mecánica de fluidos:

- red de tuberías 2D simplificada;
- diámetros y longitudes;
- velocidad media;
- Reynolds;
- factor de fricción aproximado;
- pérdida de carga Darcy–Weisbach;
- etiquetas técnicas;
- exportación CSV;
- validación de capas;
- reportes.

Los cálculos son didácticos y no sustituyen un diseño hidráulico certificado.

## 10. Compilar

Desde **Developer Command Prompt for VS 2022**:

```bat
dotnet restore TW.AutoCAD.Course.sln
dotnet build TW.AutoCAD.Course.sln -c Debug
```

Para compilar sólo el núcleo independiente de AutoCAD:

```bat
dotnet build modules\Common\TW.AutoCAD.Core\TW.AutoCAD.Core.csproj
dotnet test tests\TW.AutoCAD.Core.Tests\TW.AutoCAD.Core.Tests.csproj
```

Los proyectos que referencian AutoCAD requieren que `AUTOCAD_DIR` apunte a las DLL
correctas.

## 11. Cargar con NETLOAD

Después de compilar, en AutoCAD escriba:

```text
NETLOAD
```

Seleccione, por ejemplo:

```text
modules\Modulo01_PrimerComando\TW.AutoCAD.Mod01\bin\Debug\net8.0-windows\TW.AutoCAD.Mod01.dll
```

Luego ejecute:

```text
TWHELLO
```

## 12. Seguridad de carga

Si AutoCAD impide cargar una DLL, revise:

- `SECURELOAD`;
- `TRUSTEDPATHS`;
- ubicación del ensamblado;
- bloqueo de archivos descargados de Internet;
- versión de AutoCAD;
- versión de .NET;
- referencias correctas.

No desactive permanentemente mecanismos de seguridad sólo para evitar configurar
una ruta de confianza.

## 13. Scripts de ayuda

En `scripts/` se incluyen:

```text
01_verificar_entorno.bat
02_configurar_autocad_dir_2026.bat
03_build_core.bat
04_build_all.bat
05_tests_core.bat
06_abrir_solucion.bat
07_crear_bundle.ps1
08_copiar_dlls_a_dist.ps1
09_limpiar_build.bat
10_diagnostico_msbuild.ps1
```

## 14. Bundle opcional

Además de `NETLOAD`, el proyecto final incluye una plantilla `.bundle` para una
distribución interna más ordenada.

Consulte:

```text
docs/12_EMPAQUETADO_BUNDLE.md
```

## 15. Ejemplos para principiantes

`examples/` contiene decenas de archivos C# pequeños y comentados. Se recomienda
seguirlos antes de modificar los módulos principales.

## 16. Fuente bibliográfica aportada

El libro aportado por el responsable del curso se utiliza como referencia de
progresión conceptual: introducción a C#, creación de comandos AutoCAD .NET,
`Database`, `Editor`, selección, transacciones y entidades.

El contenido del repositorio es una implementación nueva y actualizada; no reproduce
el texto del libro.

## 17. Control de calidad

El núcleo hidráulico está separado de AutoCAD para poder probarlo sin tener AutoCAD
instalado. Las pruebas cubren:

- área de tubería;
- velocidad;
- Reynolds;
- Swamee–Jain;
- Darcy–Weisbach;
- conversiones;
- CSV básico.

Las pruebas de integración con AutoCAD deben ejecutarse dentro de AutoCAD 2026.

---
**Tecprog World E.I.R.L. · TW Educa**
