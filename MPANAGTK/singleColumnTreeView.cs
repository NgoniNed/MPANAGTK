using System.Collections.Generic;
using Gtk;
using MPANAGTK;

public class singleColumnTreeView : ScrolledWindow
{

    public singleColumnTreeView(Dictionary<srFoodDescription, List<Nutrition>> ingredientNames)
    {
        ShadowType = ShadowType.Out;
        SetPolicy(PolicyType.Automatic, PolicyType.Automatic);

        string[] headerTitles = new string[]
        {
            "Shrt_Desc",
            "Weight",
            "GmWt_Desc1"
        };

        TreeView treeView = TreeViewHeader(headerTitles);

        Add(treeView);

        TreeIter scvIter = new TreeIter();
        bool listStoreSetup = false;
        ListStore scvStore = null;

        foreach (KeyValuePair<srFoodDescription, List<Nutrition>> info in ingredientNames)
        {
            if(!listStoreSetup)
            {
                scvStore = new ListStore(info.Key.Shrt_Desc.GetType(), info.Key.GmWt_1.GetType(), info.Key.GmWt_Desc1.GetType());
                treeView.Model = scvStore;
                listStoreSetup = true;
            }
            scvIter = scvStore.AppendValues($"{info.Key.Shrt_Desc}", info.Key.GmWt_1, $"{info.Key.GmWt_Desc1}");
            
        }
    }
    /// <summary>
    /// This method creates the headers of the treeview based on an array of strings passed to it
    /// </summary>
    /// <param name="headerTitles"></param>
    /// <returns></returns>
    public static TreeView TreeViewHeader(string[] headerTitles,int colMaxWidth = 0, Pango.WrapMode wordWrapMode = Pango.WrapMode.WordChar, int wrapHeaderIndex = -1)
    {
        TreeView treeView = new TreeView();
        TreeViewColumn col = new TreeViewColumn();
        CellRendererText colr = new CellRendererText();
        
        for (int ii = 0; ii < headerTitles.Length; ii++)
        {
            col = new TreeViewColumn();
            colr = new CellRendererText();
            col.Title = headerTitles[ii];

            if(colMaxWidth != 0)
            {
                col.MaxWidth = colMaxWidth;
            }
            if(wrapHeaderIndex != -1)
            {
                if(ii == wrapHeaderIndex)
                {
                    colr.WrapMode = wordWrapMode;
                    colr.WrapWidth = col.MaxWidth;
                }
            }

            col.PackStart(colr, true);
            col.AddAttribute(colr, "text", ii);
            treeView.AppendColumn(col);
        }

        return treeView;
    }
}