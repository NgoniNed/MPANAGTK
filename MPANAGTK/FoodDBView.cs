using Gtk;
using MPANAGTK.Backend;

internal class FoodDBView : Widget
{
    private CSVRead cSVRead;

    public FoodDBView(CSVRead cSVRead)
    {
        this.cSVRead = cSVRead;
    }
}