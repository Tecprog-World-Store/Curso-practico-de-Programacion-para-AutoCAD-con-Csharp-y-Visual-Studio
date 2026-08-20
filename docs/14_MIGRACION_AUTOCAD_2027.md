# Nota de migración a AutoCAD 2027

AutoCAD 2027 cambia el entorno administrado a .NET 10 y requiere recompilación
contra su SDK/DLL.

Por ello el curso principal no apunta a 2027 mientras se conserva Visual Studio
2022 como herramienta principal de .NET administrado.

Para migrar:
1. cree una rama específica;
2. actualice TargetFramework;
3. use las herramientas de desarrollo requeridas por Autodesk para 2027;
4. reemplace referencias por las DLL 2027;
5. recompile;
6. ejecute las pruebas funcionales.
