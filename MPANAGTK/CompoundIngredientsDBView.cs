using Gtk;
using MPANAGTK.Backend;

internal class CompoundIngredientsDBView : Widget
{
    private CSVRead cSVRead;

    public CompoundIngredientsDBView(CSVRead cSVRead)
    {
        this.cSVRead = cSVRead;
    }
}