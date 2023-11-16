using System.Collections.Generic;
using System.Text;
using Gtk;
using MPANAGTK;
using MPANAGTK.Backend;

internal class RecipeDBView : ScrolledWindow
{
    private Dictionary<RecipeInformationStruct, List<string>> cSVReadRecipe;
    private IngredientDBView IngredientsDB
    {
        get;
        set;
    }
    private RecipeIngredientDBView RecipeIngredientDB
    {
        get;
        set;
    }

    private CompoundIngredientsDBView CompoundIngredientsDB
    {
        get;
        set;
    }

    public RecipeDBView(Dictionary<RecipeInformationStruct, List<string>> cSVReadRecipe, IngredientDBView ingredientDBView, RecipeIngredientDBView recipeIngredientDBView, CompoundIngredientsDBView compoundIngredientsDBView)
    {
        IngredientsDB = ingredientDBView;
        RecipeIngredientDB = recipeIngredientDBView;
        CompoundIngredientsDB = compoundIngredientsDBView;
        this.cSVReadRecipe = cSVReadRecipe;
        ShadowType = ShadowType.Out;
        SetPolicy(PolicyType.Automatic, PolicyType.Automatic);

        TreeView treeView = singleColumnTreeView.TreeViewHeader(new string[] 
        { "Recipe ID", "Recipe Name", "Cuisine Name" }, 300, Pango.WrapMode.Word, 1);
        Add(treeView);

        seedInforList = new ListStore(typeof(string), typeof(string), typeof(string));
        treeView.Model = seedInforList;
        TreeIter seedIter = new TreeIter();
        foreach (KeyValuePair<RecipeInformationStruct, List<string>> info in cSVReadRecipe)
        {
            RecipeInformationStruct tmpryr = info.Key;
            seedIter = seedInforList.AppendValues($"{info.Key.Values[0]}", $"{info.Key.Values[1]}", $"{info.Key.Values[3]}");

        }
        treeView.RowActivated += TreeView_RowActivated;
    }
    private ListStore seedInforList;
    private void TreeView_RowActivated(object o, RowActivatedArgs args)
    {
        TreeIter iter;
        TreeView view = (TreeView)o;
        if (view.Model.GetIter(out iter, args.Path))
        {
            string rowCol1 = (string)view.Model.GetValue(iter, 0);
            StringBuilder builder = new StringBuilder();
            StringBuilder builder1 = new StringBuilder();

            RecipeInformationStruct recipe;
            foreach (KeyValuePair<RecipeInformationStruct, List<string>> info in cSVReadRecipe)
            {
                if(rowCol1.Equals(info.Key.Values[0]))
                {
                    recipe = info.Key;
                    foreach(string tmp in info.Key.Values)
                    {
                        builder.AppendLine($"{tmp}");
                    }
                    break;
                }
            }
            List<IngredientsStruct> newIngredientsList = new List<IngredientsStruct>();
            List<RecipeIngredientStruct> newRecipeIngredients = new List<RecipeIngredientStruct>();
            List<CompoundIngedientsStruct> newCompoundIngredients = new List<CompoundIngedientsStruct>();

            foreach (KeyValuePair<string, RecipeIngredientStruct> recingre in this.RecipeIngredientDB.cSVRead)
            {
                if(recingre.Value.RecipeID.Equals(rowCol1))
                {
                    foreach (KeyValuePair<string,IngredientsStruct> ingre in this.IngredientsDB.cSVRead)
                    {
                        if(ingre.Value.EntityID.Equals(recingre.Value.EntityID))
                        {
                            //builder.AppendLine($"Ingredeints\n\t{ingre.Value.IngredientSynonyms}\n\t{ingre.Value.Category}");
                            newIngredientsList.Add(ingre.Value);
                        }
                    }
                    foreach (KeyValuePair<string, CompoundIngedientsStruct> compIngre in this.CompoundIngredientsDB.cSVRead)
                    {
                        if (compIngre.Value.EntityId.Equals(recingre.Value.EntityID))
                        {
                            //builder.AppendLine($"Compound Ingredeints\n\t{compIngre.Value.ContituentIngredients}\n\t{compIngre.Value.Category}\n\t{compIngre.Value.CompoundIngredientName}\n\t{compIngre.Value.CompoundIngredientSynonyms}");
                            newCompoundIngredients.Add(compIngre.Value);
                        }
                    }
                    //builder1.AppendLine($"\t\tRecipeIngredients\n\t\t{recingre.Value.OriginalIngredientName}\n\t\t{recingre.Value.AliasedIngredientName}\n\t\t{recingre.Value.RecipeID}\n\t\t{recingre.Value.EntityID}");
                    newRecipeIngredients.Add(recingre.Value);
                }
            }
            builder.AppendLine(builder1.ToString());
            this.IngredientsDB.UpdateTreeView(newIngredientsList);
            this.RecipeIngredientDB.UpdateTreeView(newRecipeIngredients);
            this.CompoundIngredientsDB.UpdateTreeView(newCompoundIngredients);

            this.TooltipText = $"{builder.ToString()}";
            
        }
    }
}