var sel = ed.GetSelection();
if (sel.Status == PromptStatus.OK)
{
    foreach (SelectedObject item in sel.Value)
        ed.WriteMessage($"\nObjectId: {item.ObjectId}");
}
