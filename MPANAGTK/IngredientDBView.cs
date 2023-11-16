using Gtk;
using MPANAGTK.Backend;

internal class IngredientDBView : Widget
{
    private CSVRead cSVRead;

    public IngredientDBView(CSVRead cSVRead)
    {
        this.cSVRead = cSVRead;
    }
}