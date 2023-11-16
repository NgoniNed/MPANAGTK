using System;
using System.Collections.Generic;
using System.Text;
using Gtk;
using MPANAGTK;
using MPANAGTK.Backend;

public class FoodDBView : ScrolledWindow
{
    private Dictionary<srFoodDescription, List<Nutrition>> cSVRead;
    public Dictionary<srFoodDescription, List<Nutrition>> selectedOptions;
    private int SelectionCounter =0;
    public int SelectedOptionsCount
    {
        get
        {
            //trigger event for selectedview to listen for
            return SelectionCounter;
        }
        set
        {
            SelectionCounter = value;
            OnSelectionCountChange();
        }
    }

    public event EventHandler SelectionCountChange;

    protected virtual void OnSelectionCountChange()
    {
        if (SelectionCountChange != null) SelectionCountChange(this, EventArgs.Empty);
    }

    private ListStore seedInforList;

    public FoodDBView(Dictionary<srFoodDescription, List<Nutrition>> cSVRead)
    {
        this.TooltipText = "Food Database View";
        selectedOptions = new Dictionary<srFoodDescription, List<Nutrition>>();
        this.cSVRead = cSVRead;
        ShadowType = ShadowType.Out;
        SetPolicy(PolicyType.Automatic, PolicyType.Automatic);

        TreeView treeView = new TreeView();
        Add(treeView);
        TreeViewColumn col = new TreeViewColumn();
        CellRendererText colr = new CellRendererText();
        col.Title = "Food Group Name";
        colr.WrapWidth = 200;
        colr.WrapMode = Pango.WrapMode.Word;
        col.PackStart(colr, true);
        col.AddAttribute(colr, "text", 0);
        treeView.AppendColumn(col);
        col = new TreeViewColumn();
        colr = new CellRendererText();
        col.Title = "Ingredient Name";
        colr.Width = 205;
        colr.WrapWidth = 200;
        colr.WrapMode = Pango.WrapMode.Word;
        col.PackStart(colr, true);
        col.AddAttribute(colr, "text", 2);
        treeView.AppendColumn(col);
        col = new TreeViewColumn();
        colr = new CellRendererText();
        colr.WrapWidth = 200;
        colr.WrapMode = Pango.WrapMode.Word;
        col.Title = "NDB_Number";
        col.PackStart(colr, true);
        col.AddAttribute(colr, "text", 1);
        treeView.AppendColumn(col);
        seedInforList = new ListStore(typeof(string), typeof(int), typeof(string));
        treeView.Model = seedInforList;
        TreeIter seedIter = new TreeIter();
        foreach (KeyValuePair<srFoodDescription, List<Nutrition>> info in cSVRead)
        {
            //System.Diagnostics.Debug.WriteLine($"{info.Key.FdGrp_Cd}\t{info.Key.NDB_No}\t{info.Key.Shrt_Desc}\t");
            seedIter = seedInforList.AppendValues(info.Key.FdGrp_Cd,info.Key.NDB_No, info.Key.Shrt_Desc);
        }
        treeView.RowActivated += TreeView_RowActivated;
    }

    private void TreeView_RowActivated(object o, RowActivatedArgs args)
    {
        TreeIter iter;
        TreeView view = (TreeView)o;
        if (view.Model.GetIter(out iter, args.Path))
        {
            string row = (string)view.Model.GetValue(iter, 2);
            StringBuilder builder = new StringBuilder();
            foreach (KeyValuePair<srFoodDescription, List<Nutrition>> info in cSVRead)
            {
                if (row.Equals(info.Key.Shrt_Desc))
                {
                    if(!selectedOptions.ContainsKey(info.Key))
                    {
                        selectedOptions.Add(info.Key, info.Value);
                        SelectedOptionsCount = selectedOptions.Count;
                    }
                }
            }
        }
    }

    internal void UpdateTreeView(List<KeyValuePair<srFoodDescription, List<Nutrition>>> foundMatches)
    {
        
        seedInforList.Clear();
        TreeIter seedIter = new TreeIter();
        foreach (KeyValuePair<srFoodDescription, List<Nutrition>> info in foundMatches)
        {
            seedIter = seedInforList.AppendValues(info.Key.FdGrp_Cd, info.Key.NDB_No, info.Key.Shrt_Desc);
        }
        ShowAll();

    }

    internal void ReloadView(CSVFoodDescription readFoodDB)
    {
        
        seedInforList.Clear();
        TreeIter seedIter = new TreeIter();
        foreach (KeyValuePair<srFoodDescription, List<Nutrition>> info in readFoodDB.GetFoodDescr)
        {
            seedIter = seedInforList.AppendValues(info.Key.FdGrp_Cd, info.Key.NDB_No, info.Key.Shrt_Desc);
        }
        ShowAll();
    }
}