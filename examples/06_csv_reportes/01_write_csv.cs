using var writer = new StreamWriter("reporte.csv", false, Encoding.UTF8);
writer.WriteLine("id,nombre,valor");
writer.WriteLine("1,Bomba,12.5");
