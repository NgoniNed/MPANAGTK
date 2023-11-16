using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Resources;

namespace MPANAGTK.Backend
{
    public class CSVReadIngredients : IMPANA
    {
        public string CSVURLpath { get; }
        public string[] CSVLines { get; }
        public Dictionary<string, IngredientsStruct> Ingredient_db { get; private set; }

        public CSVReadIngredients(string csvURL, string fileName, string entryName)
        {
            this.CSVURLpath = csvURL;
            this.CSVLines = System.IO.File.ReadAllLines(CSVURLpath);
            Ingredient_db = new Dictionary<string, IngredientsStruct>();

            if (!File.Exists($"{fileName}.resources"))
            {
                using (IResourceWriter writer = new ResourceWriter($"{fileName}.resources"))
                {
                    int i = 0;
                    foreach (string recipeInfor in CSVLines.Skip(1))
                    {
                        string[] info = recipeInfor.Split(',');
                        System.Diagnostics.Debug.WriteLine(recipeInfor);
                        writer.AddResource($"{entryName} ID {i++}", new IngredientsStruct() { IngredientSynonyms = info[1],AliasedIngredientName=info[0],Category = info[3], EntityID = info[2] });

                    }
                    writer.Generate();

                    writer.Close();
                }
            }
            if (File.Exists($"{fileName}.resources"))
            {

                using (IResourceReader reader = new ResourceReader($"{fileName}.resources"))
                {
                    Ingredient_db = new Dictionary<string, IngredientsStruct>();
                    System.Collections.IDictionaryEnumerator readerDictionary = reader.GetEnumerator();
                    int ii = 0;
                    while (readerDictionary.MoveNext())
                    {
                        IngredientsStruct ingredientInformation = (IngredientsStruct)readerDictionary.Value;
                        //System.Diagnostics.Debug.WriteLine($"{recipeInformation.Labels[0]}:{recipeInformation.Values[0]} \t\t{recipeInformation.Labels[1]}:{recipeInformation.Values[1]}\t\t{recipeInformation.Labels[2]}:{recipeInformation.Values[2]}\t\t{recipeInformation.Labels[3]}:{recipeInformation.Values[3]}");
                        Ingredient_db.Add(readerDictionary.Key.ToString(), ingredientInformation);
                    }
                    reader.Close();
                }
            }
        }
    }
}