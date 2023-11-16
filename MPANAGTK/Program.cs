using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Timers;
using Gtk;
using MPANAGTK.Backend;

namespace MPANAGTK
{
    /*
     * MPANA
	input and output file referencing should be non OS 	dependent
	work plan as to how to completely remove need for 	custom fnv file and use USDA supplied files
        need USDR fnv file srFoodGroups and srFoodDescription
     */
    class MainClass
    {
        public static void Main(string[] args)
        {
            Application.Init();
           
            List<IMPANA> dataCollection = Preprocessor();
            MainWindow win = new MainWindow((CSVFoodDescription)dataCollection[0],(CSVReadRecipe)dataCollection[1], (CSVReader_RecipeIngredientDB)dataCollection[4],(CSVReadIngredients)dataCollection[2],(CSVReadCompoundIngredients)dataCollection[3]);
            win.Show();
            Application.Run();
        }

        private static List<IMPANA> Preprocessor()
        {
            System.Timers.Timer timer = new System.Timers.Timer();
            System.Diagnostics.Debug.WriteLine("Start of food db Read");
            timer.Start();
            Backend.CSVReadFoodDB foodDb = new Backend.CSVReadFoodDB(Backend.ResourceFilesManager.food1, "FoodNutritionDB", "FoodItem");
            System.Diagnostics.Debug.WriteLine("End of food db Read"+timer.Interval);
            System.Diagnostics.Debug.WriteLine("Start of food description Read");
            Backend.CSVFoodDescription foodDescription = new Backend.CSVFoodDescription(foodDb.FoodNutr_db, Backend.ResourceFilesManager.FOOD_DES);
            System.Diagnostics.Debug.WriteLine("End of food description Read" + timer.Interval);
            System.Diagnostics.Debug.WriteLine("Start of Recipe Read");
            Backend.CSVReadRecipe CulinaryRecipeDb = new Backend.CSVReadRecipe(Backend.ResourceFilesManager.Recipe_Details, "RecipeDB_Recipe", "Recipe");
            System.Diagnostics.Debug.WriteLine("End of Recipe Read" + timer.Interval);
            System.Diagnostics.Debug.WriteLine("Start of Culinary Read");
            Backend.CSVReadIngredients CulinaryIngredientDb = new Backend.CSVReadIngredients(Backend.ResourceFilesManager.Ingredients, "IngredientDB_Recipe", "Ingredient");
            System.Diagnostics.Debug.WriteLine("End of Culinary Read" + timer.Interval);
            System.Diagnostics.Debug.WriteLine("Start of Culinary Compound Read");
            Backend.CSVReadCompoundIngredients CulinaryCompoundIngredientDb = new Backend.CSVReadCompoundIngredients(Backend.ResourceFilesManager.Compound_Ingredients, "CompoundIngredientDB_Recipe", "CompoundI");
            System.Diagnostics.Debug.WriteLine("End of Culinary Compound Read" + timer.Interval);
            System.Diagnostics.Debug.WriteLine("Start of Culinary Recipe Read");
            Backend.CSVReader_RecipeIngredientDB CulinaryRecipeIngredientAliasDb = new Backend.CSVReader_RecipeIngredientDB(Backend.ResourceFilesManager.Recipe_Ingredients_Aliases, "RecipeIngredientDB_Recipe", "RI_Alias");
            System.Diagnostics.Debug.WriteLine("End of Culinary Recipe Read" + timer.Interval);
            timer.Stop();
            List<IMPANA> dataCollection = new List<IMPANA>();
            dataCollection.Add(foodDescription);
            dataCollection.Add(CulinaryRecipeDb);
            dataCollection.Add(CulinaryIngredientDb);
            dataCollection.Add(CulinaryCompoundIngredientDb);
            
            dataCollection.Add(CulinaryRecipeIngredientAliasDb);
            
            return dataCollection;
        }
    }
}
/*
 * <Updated 7 May 2023>
 *      treeView updates need not redraw the whole view but update the iter values
 *      clear the ListStore and reload values into it
 * <\Updated 7 May 2023>
 * <Updated 7 May 2023>
 *      auto search trim white space ending
 * <Updated 7 May 2023>
 * <Updated 10 May 2023>
 *      issue with compound ingredient window regarding tool tip not showing full list of constituates of compound ingredeints
 *      Resolved. issue was due to initial csv reader only taking part of the constituent ingredients. Replaced csv read with regex string capture
 *      Modified VIew to use TreeStore to present compound ingredients constituent ingredeints
 * <\Updated 10 May 2023>
 * <Updated 11 May 2023>
 *      culinaryDb4 non standard csv formating resulted in wrongly extracting values for data structures. fixed
 * <\Updated 11 May 2023>
 * <Updated 14 May 2023>
 *      Successfull integration of food groups properties and resource file creation
 * <\Updated 14 May 2023>
 * <Updated 17 May 2023>
 *      add bmi-bmr section to preveiw window combine mpana calc
 * <Updated 17 May 2023>
 * 
 * link bmi-bmr and nutrient requirments.
 * parse of measurement aspects of foods using standard measurement form kg/g take advantage of gram weight
 * allow for changing of size of measurements to meet recipe targets or user options
 *<Updated 15 May 2023>
 *      stop processing of resource file for food nutrition database but rather parse the dictionary to the fooddesciption csv processing class
 * <\Updated 15 May 2023>
 * color red for excess and color blue for lack in total row for nutrient sums.
 * 
 * BMI R screen build
 */ 