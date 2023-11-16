using System.Collections.Generic;
using Gtk;
using MPANAGTK;
using MPANAGTK.Backend;

internal class RecipeIngredientDBView : ScrolledWindow
{
    public Dictionary<string, RecipeIngredientStruct> cSVRead;

    private MainWindow refOfSearchEntry
    {
        get;
        set;
    }

    public RecipeIngredientDBView(Dictionary<string, RecipeIngredientStruct> cSVRead, MainWindow searchEntry)
    {
        this.TooltipText = "Recipe Ingredient Database View";
        this.cSVRead = cSVRead;
        refOfSearchEntry = searchEntry;
        ShadowType = ShadowType.EtchedIn;
        SetPolicy(PolicyType.Automatic, PolicyType.Automatic);

        TreeView treeView = singleColumnTreeView.TreeViewHeader(new string[]{ "Recipe ID","Original Ingredient Name","Aliased Ingredient Name"},166,Pango.WrapMode.Word,1);

        Add(treeView);
        
        TreeIter seedIter = new TreeIter();
        bool listStoreSetup = false;
        seedInforList = null;

        foreach (KeyValuePair<string, RecipeIngredientStruct> info in cSVRead)
        {
            if (!listStoreSetup)
            {
                seedInforList = new ListStore(info.Value.RecipeID.GetType(), info.Value.OriginalIngredientName.GetType(), info.Value.AliasedIngredientName.GetType());
                treeView.Model = seedInforList;
                listStoreSetup = true;
            }
            seedIter = seedInforList.AppendValues( $"{info.Value.RecipeID}", $" {info.Value.OriginalIngredientName}", $"{info.Value.AliasedIngredientName}");

        }

        treeView.RowActivated += TreeView_RowActivated;
    }
    private ListStore seedInforList;
    private void TreeView_RowActivated(object o, RowActivatedArgs args)
    {
        //refOfSearchEntry;
        TreeIter iter;
        TreeView view = (TreeView)o;
        if (view.Model.GetIter(out iter, args.Path))
        {
            string row = (string)view.Model.GetValue(iter, 2);
            refOfSearchEntry.searchEntry.Text = row.Trim().Replace(' ',';');

            /*foreach (KeyValuePair<string, RecipeIngredientStruct> info in cSVRead)
            {
                if (row.Contains($"{info.Value.AliasedIngredientName}"))
                {
                }
            }*/
        }
        refOfSearchEntry.Searchbtn_Clicked(null,null);
    }

    internal void UpdateTreeView(List<RecipeIngredientStruct> newIngredientsList)
    {
        seedInforList.Clear();
        TreeIter seedIter = new TreeIter();

        foreach (RecipeIngredientStruct info in newIngredientsList)
        {
            seedIter = seedInforList.AppendValues($"{info.RecipeID}", $" {info.OriginalIngredientName}", $"{info.AliasedIngredientName}");

        }
    }

}