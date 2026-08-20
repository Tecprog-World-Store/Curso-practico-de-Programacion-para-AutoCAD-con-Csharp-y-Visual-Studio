# CSV

Use `InvariantCulture` para valores numéricos destinados a intercambio:

```csharp
value.ToString(CultureInfo.InvariantCulture)
```

Evita que una configuración regional con coma decimal rompa la estructura CSV.
