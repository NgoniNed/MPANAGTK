using Gtk;
using MPANAGTK.Backend;

internal class RecipeDBView : Widget
{
    private CSVRead cSVRead;

    public RecipeDBView(CSVRead cSVRead)
    {
        this.cSVRead = cSVRead;
    }
}