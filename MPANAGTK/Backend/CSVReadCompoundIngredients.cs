using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Resources;
using System.Text.RegularExpressions;

namespace MPANAGTK.Backend
{
    public class CSVReadCompoundIngredients : IMPANA
    {

        public string CSVURLpath { get; }
        public string[] CSVLines { get; }
        public Dictionary<string, CompoundIngedientsStruct> Ingredient_db { get; private set; }

        public CSVReadCompoundIngredients(string csvURL, string fileName, string entryName)
        {
            this.CSVURLpath = csvURL;
            this.CSVLines = System.IO.File.ReadAllLines(CSVURLpath);
            Ingredient_db = new Dictionary<string, CompoundIngedientsStruct>();

            if (!File.Exists($"{fileName}.resources"))
            {
                using (IResourceWriter writer = new ResourceWriter($"{fileName}.resources"))
                {
                    int i = 0;
                    foreach (string recipeInfor in CSVLines.Skip(1))
                    {
                        Regex regex = new Regex("\".*\"");
                        System.Diagnostics.Debug.WriteLine($"{regex.Match(recipeInfor).Captures[0].Value.Trim('\"')}");

                        string[] info = recipeInfor.Split(',');
                        CompoundIngedientsStruct compound = new CompoundIngedientsStruct()
                        {
                            CompoundIngredientName = info[0],
                            CompoundIngredientSynonyms = info[1],
                            Category = info[4],
                            ContituentIngredients = regex.Match(recipeInfor).Captures[0].Value.Trim('\"'),
                            EntityId = info[2]
                        };
                        writer.AddResource($"{entryName} ID {i++}", compound) ;
                    }
                    writer.Generate();

                    writer.Close();
                }
            }
            if (File.Exists($"{fileName}.resources"))
            {

                using (IResourceReader reader = new ResourceReader($"{fileName}.resources"))
                {
                    Ingredient_db = new Dictionary<string, CompoundIngedientsStruct>();
                    System.Collections.IDictionaryEnumerator readerDictionary = reader.GetEnumerator();
                    int ii = 0;
                    while (readerDictionary.MoveNext())
                    {
                        CompoundIngedientsStruct ingredientInformation = (CompoundIngedientsStruct)readerDictionary.Value;
                        //System.Diagnostics.Debug.WriteLine($"{recipeInformation.Labels[0]}:{recipeInformation.Values[0]} \t\t{recipeInformation.Labels[1]}:{recipeInformation.Values[1]}\t\t{recipeInformation.Labels[2]}:{recipeInformation.Values[2]}\t\t{recipeInformation.Labels[3]}:{recipeInformation.Values[3]}");
                        Ingredient_db.Add(readerDictionary.Key.ToString(), ingredientInformation);
                    }
                    reader.Close();
                }
            }
        }
    }
}