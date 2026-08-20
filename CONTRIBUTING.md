# Contribuciones

- No incluya `AcMgd.dll`, `AcDbMgd.dll`, `AcCoreMgd.dll` en Git.
- No mezcle referencias de diferentes releases.
- Todo comando debe usar nombres prefijados con `TW`.
- Toda escritura a la Database debe ocurrir dentro de Transaction.
- Valide `PromptStatus` antes de consumir entradas.
- Use `using`/`try-catch` de forma explícita.
- Separe cálculo de ingeniería y acceso a AutoCAD cuando sea posible.
- Añada pruebas al núcleo independiente de AutoCAD.
- Los ejemplos deben estar comentados en español.
