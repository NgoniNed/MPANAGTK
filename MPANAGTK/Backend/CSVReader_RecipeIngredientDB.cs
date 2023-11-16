using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Resources;

namespace MPANAGTK.Backend
{
    public class CSVReader_RecipeIngredientDB : IMPANA
    {
        public CSVReader_RecipeIngredientDB(string csvURL, string fileName, string entryName)
        {
            this.CSVURLpath = csvURL;
            this.CSVLines = System.IO.File.ReadAllLines(CSVURLpath);

            Dictionary<string, RecipeInformationStruct> FoodInformtationDictionary1 = new Dictionary<string, RecipeInformationStruct>();

            if (!File.Exists($"{fileName}.resources"))
            {
                using (IResourceWriter writer = new ResourceWriter($"{fileName}.resources"))
                {
                    int i = 0;
                    foreach (string recipeInfor in CSVLines.Skip(1))
                    {
                        
                        string[] info = recipeInfor.Split(',');

                        RecipeIngredientStruct rIstrcut = new RecipeIngredientStruct();
                        if(info.Length == 4)
                        {
                            rIstrcut.RecipeID = info[0];
                            rIstrcut.OriginalIngredientName = info[1];
                            rIstrcut.AliasedIngredientName = info[2];
                            rIstrcut.EntityID = info[3];
                        }
                        else
                        {
                            rIstrcut.RecipeID = info[0];
                            rIstrcut.AliasedIngredientName = info[info.Length - 2];
                            rIstrcut.EntityID = info[info.Length - 1];
                            for(int ii=0;ii<info.Length;ii++)
                            {
                                if((ii != 0)&&(ii != (info.Length - 1))&&( ii != (info.Length - 2)))
                                {
                                    rIstrcut.OriginalIngredientName += info[ii];
                                }
                            }
                            rIstrcut.OriginalIngredientName.Trim('\"');
                        }
                        writer.AddResource(i++.ToString(), rIstrcut);

                    }
                    writer.Generate();

                    writer.Close();
                }
            }
            if (File.Exists($"{fileName}.resources"))
            {

                using (IResourceReader reader = new ResourceReader($"{fileName}.resources"))
                {
                    RecipeIngredient_db = new Dictionary<string, RecipeIngredientStruct>();
                    System.Collections.IDictionaryEnumerator readerDictionary = reader.GetEnumerator();
                    int ii = 0;
                    while (readerDictionary.MoveNext())
                    {
                        RecipeIngredientStruct recipeInformation = (RecipeIngredientStruct)readerDictionary.Value;
                        //System.Diagnostics.Debug.WriteLine($"{recipeInformation.Labels[0]}:{recipeInformation.Values[0]} \t\t{recipeInformation.Labels[1]}:{recipeInformation.Values[1]}\t\t{recipeInformation.Labels[2]}:{recipeInformation.Values[2]}\t\t{recipeInformation.Labels[3]}:{recipeInformation.Values[3]}");
                        RecipeIngredient_db.Add(readerDictionary.Key.ToString(),recipeInformation);
                    }
                    reader.Close();
                }
            }
        }

        public string CSVURLpath { get; }
        public string[] CSVLines { get; }
        public Dictionary<string, RecipeIngredientStruct> RecipeIngredient_db { get; private set; }
    }
}
