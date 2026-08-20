var opt = new PromptStringOptions("\nIngrese un nombre: ")
{
    AllowSpaces = true
};
var res = ed.GetString(opt);
if (res.Status == PromptStatus.OK)
    ed.WriteMessage($"\nHola {res.StringResult}");
