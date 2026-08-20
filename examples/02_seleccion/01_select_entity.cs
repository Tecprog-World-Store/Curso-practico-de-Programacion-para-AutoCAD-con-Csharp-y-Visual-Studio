var opt = new PromptEntityOptions("\nSeleccione una entidad: ");
var result = ed.GetEntity(opt);
if (result.Status != PromptStatus.OK)
    return;
