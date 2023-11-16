using System.Collections.Generic;
using Gtk;
using MPANAGTK;

internal class BMI_RViewPoint : Widget
{
    private Dictionary<FoodNutritionLabels, List<Nutrition>> selectedOptions;

    public BMI_RViewPoint(Dictionary<FoodNutritionLabels, List<Nutrition>> selectedOptions)
    {
        this.selectedOptions = selectedOptions;
    }
}