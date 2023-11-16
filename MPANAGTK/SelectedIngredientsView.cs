using System;
using System.Collections.Generic;
using Gtk;
using MPANAGTK;

public class SelectedIngredientsView : Table
{
    private FoodDBView FoodDBref
    {
        get;
    }
    private ListStore seedInforList;
    public SelectedIngredientsView(ref FoodDBView foodDBView) : base(10,1,false)
    {
        this.TooltipText = "Selected Ingredients View";
        FoodDBref = foodDBView;
        ScrolledWindow scrolledList = new ScrolledWindow();
        FoodDBref.SelectionCountChange += FoodDBref_SelectionCountChange;
        //similar to SCTV
        scrolledList.ShadowType = ShadowType.Out;
        scrolledList.SetPolicy(PolicyType.Automatic, PolicyType.Automatic);

        TreeView treeView = singleColumnTreeView.TreeViewHeader(new string[] { "Ingredient Name" });
        scrolledList.Add(treeView);
        
        seedInforList = new ListStore(typeof(string));
        treeView.Model = seedInforList;
        TreeIter seedIter = new TreeIter();
        foreach (KeyValuePair<srFoodDescription, List<Nutrition>> info in FoodDBref.selectedOptions)
        {
            seedIter = seedInforList.AppendValues($"{info.Key.Shrt_Desc}");
        }
        treeView.RowActivated += TreeView_RowActivated;
        Attach(scrolledList, 0, 1, 0, 9);
        Attach(ButtonsTable(), 0, 1, 9, 10);
    }

    private Table ButtonsTable()
    {
        Table buttonBox = new Table(1,3,false);
        Button previewBtn = new Button("preview");
        previewBtn.Clicked += PreviewBtn_Clicked;

        Button modifyBtn = new Button("update");
        modifyBtn.Clicked += ModifyBtn_Clicked;

        buttonBox.Attach(previewBtn, 0, 1, 0, 1);
        buttonBox.Attach(modifyBtn, 1, 2, 0, 1);
        buttonBox.SetSizeRequest(280, 30);
        return buttonBox;
    }

    private void PreviewBtn_Clicked(object sender, EventArgs e)
    {
        /*
         * create a new window, pop up preferably
         * pass it the fooddbref.selectOptions
         * freeze current window till it is disposed
         */
        MPANA_PreviewWindow previewWindow = new MPANA_PreviewWindow(FoodDBref.selectedOptions);
        previewWindow.ShowAll();
    }

    private void FoodDBref_SelectionCountChange(object sender, EventArgs e)
    {
        UpdateView();
    }

    private void ModifyBtn_Clicked(object sender, EventArgs e)
    {
        UpdateView();
    }

    public void UpdateView()
    {
        
        seedInforList.Clear();
        TreeIter seedIter = new TreeIter();
        foreach (KeyValuePair<srFoodDescription, List<Nutrition>> info in FoodDBref.selectedOptions)
        {
            seedIter = seedInforList.AppendValues($"{info.Key.Shrt_Desc}");
        }
        
    }

    private void TreeView_RowActivated(object o, RowActivatedArgs args)
    {
        TreeIter iter;
        TreeView view = (TreeView)o;
        if (view.Model.GetIter(out iter, args.Path))
        {
            string row = (string)view.Model.GetValue(iter, 0);
            Dictionary<srFoodDescription, List<Nutrition>> tmp = FoodDBref.selectedOptions;
            foreach (KeyValuePair<srFoodDescription, List<Nutrition>> info in tmp)
            {
                if (row.Equals($"{info.Key.Shrt_Desc}"))
                {
                    FoodDBref.selectedOptions.Remove(info.Key);
                    break;
                }
            }
        }
        UpdateView();
    }
}