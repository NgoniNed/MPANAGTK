using Gtk;
using MPANAGTK.Backend;

internal class RecipeIngredientDBView : Widget
{
    private CSVRead cSVRead;

    public RecipeIngredientDBView(CSVRead cSVRead)
    {
        this.cSVRead = cSVRead;
    }
}