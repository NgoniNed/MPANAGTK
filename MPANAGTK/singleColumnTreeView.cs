using System.Collections.Generic;
using Gtk;

internal class singleColumnTreeView : Widget
{
    private List<string> ingredientNames;

    public singleColumnTreeView(List<string> ingredientNames)
    {
        this.ingredientNames = ingredientNames;
    }
}