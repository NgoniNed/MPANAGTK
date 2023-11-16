using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Resources;
using System.Text.RegularExpressions;

namespace MPANAGTK.Backend
{
    public class CSVReadRecipe : IMPANA
    {
        public CSVReadRecipe(string csvURL, string fileName, string entryName)
        {
            this.CSVURLpath = csvURL;
            this.CSVLines = System.IO.File.ReadAllLines(CSVURLpath);

            RecipeInformtationDictionary = new Dictionary<string, string[]>();
            Dictionary<string, RecipeInformationStruct> FoodInformtationDictionary1 = new Dictionary<string, RecipeInformationStruct>();

            if (File.Exists($"{fileName}.resources"))
            {
                using (IResourceWriter writer = new ResourceWriter($"{fileName}.resources"))
                {
                    int i = 0;

                    RecipeInformationStruct rIstrcut = new RecipeInformationStruct();
                    rIstrcut.Labels = CSVLines[0].Split(',');
                    foreach (string recipeInfor in CSVLines.Skip(1))
                    {
                        string[] info = recipeInfor.Split(',');
                        rIstrcut.Values = new string[info.Length];
                        if (info.Length == 4)
                        {
                            rIstrcut.Values[0] = info[0];
                            rIstrcut.Values[1] = info[1];
                            rIstrcut.Values[2] = info[2];
                            rIstrcut.Values[3] = info[3];
                        }
                        else
                        {
                            rIstrcut.Values[0] = info[0];
                            rIstrcut.Values[2] = info[info.Length - 2];
                            rIstrcut.Values[3] = info[info.Length - 1];
                            for (int ii = 0; ii < info.Length; ii++)
                            {
                                if ((ii != 0) && (ii != (info.Length - 1)) && (ii != (info.Length - 2)))
                                {
                                    rIstrcut.Values[1] += info[ii];
                                }
                            }
                            writer.AddResource($"{entryName} ID {i++}", rIstrcut);
                        }

                    }
                    writer.Generate();

                    writer.Close();
                }
            }
            if (File.Exists($"{fileName}.resources"))
            {

                using (IResourceReader reader = new ResourceReader($"{fileName}.resources"))
                {
                    RecipeInfo_db = new Dictionary<RecipeInformationStruct, List<string>>();
                    System.Collections.IDictionaryEnumerator readerDictionary = reader.GetEnumerator();
                    int ii = 0;
                    while (readerDictionary.MoveNext())
                    {
                        RecipeInformationStruct recipeInformation = (RecipeInformationStruct)readerDictionary.Value;
                        //System.Diagnostics.Debug.WriteLine($"{recipeInformation.Labels[0]}:{recipeInformation.Values[0]} \t\t{recipeInformation.Labels[1]}:{recipeInformation.Values[1]}\t\t{recipeInformation.Labels[2]}:{recipeInformation.Values[2]}\t\t{recipeInformation.Labels[3]}:{recipeInformation.Values[3]}");
                        RecipeInfo_db.Add(recipeInformation,new List<string>());
                    }
                    reader.Close();
                }
            }
        }

        public string CSVURLpath { get; }
        public string[] CSVLines { get; }
        public Dictionary<string, string[]> RecipeInformtationDictionary { get; private set; }
        public Dictionary<RecipeInformationStruct, List<string>> RecipeInfo_db { get; private set; }
    }
}
