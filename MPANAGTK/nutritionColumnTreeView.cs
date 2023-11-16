using System.Collections.Generic;
using Gtk;
using MPANAGTK;

internal class nutritionColumnTreeView : Widget
{
    private Dictionary<FoodNutritionLabels, List<Nutrition>> selectedOptions;

    public nutritionColumnTreeView(Dictionary<FoodNutritionLabels, List<Nutrition>> selectedOptions)
    {
        this.selectedOptions = selectedOptions;
    }
}