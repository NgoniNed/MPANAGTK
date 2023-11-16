using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MPANAGTK.Backend
{
    /// <summary>
    /// File resource management class
    /// 
    /// Ensures all resource files are available in addition to providing access to the resources
    /// 
    /// </summary>
    public class ResourceFilesManager
    {
        public static string SR26Food_DB
        {
            get;
            set;
        }
            
        public static string Culinary_DB
        {
            get;
            set;
        }
        
        private static string foodcsv = "C:\\Users\\Ngoni\\source\\repos\\MealPlannerAndNutritionAssistant\\MealPlannerAndNutritionAssistant\\Resources\\FoodData\\food1.csv";
        private static string srFoodDescription = "\\Volumes\\Secondary\\Archives And Resources\\Resources\\USDA-SR26-master\\sr26\\FOOD_DES.csv";
        private static string culinaryPath = "C:\\Users\\Ngoni\\source\\repos\\MealPlannerAndNutritionAssistant\\MealPlannerAndNutritionAssistant\\Resources";
        private static string culinaryDb1 = $"{culinaryPath}\\RecipeData\\CulinaryDB\\01_Recipe_Details.csv";
        private static string culinaryDb2 = $"{culinaryPath}\\RecipeData\\CulinaryDB\\02_Ingredients.csv";
        private static string culinaryDb3 = $"{culinaryPath}\\RecipeData\\CulinaryDB\\03_Compound_Ingredients.csv";
        private static string culinaryDb4 = $"{culinaryPath}\\RecipeData\\CulinaryDB\\04_Recipe-Ingredients_Aliases.csv";
        private static string srFoodGroups = "/Volumes/Secondary/Archives And Resources/Resources/USDA-SR26-master/sr26/FD_GROUP.csv";
        public static string food1
        {
            get
            {
                return foodcsv;
            }
        }

        public static string FOOD_DES
        {
            get
            {
                return srFoodDescription;
            }
        }

        public static string FD_GROUP
        {
            get
            {
                return srFoodGroups;
            }
        }

        public static string Recipe_Details
        {
            get
            {
                return culinaryDb1;
            }
        }

        public static string Ingredients
        {
            get
            {
                return culinaryDb2;
            }
        }

        public static string Compound_Ingredients
        {
            get
            {
                return culinaryDb3;
            }
        }

        public static string Recipe_Ingredients_Aliases
        {
            get
            {
                return culinaryDb4;
            }
        }

        public static string FoodDescriptionDBsr26_resources
        {
            get
            {
                return "FoodDescriptionDBsr26.resources";
            }
        }
        public static string Recipe_Ingredients_Aliase1s
        {
            get
            {
                return culinaryDb4;
            }
        }
        public static string Recipe_Ingredients_Aliase2s
        {
            get
            {
                return culinaryDb4;
            }
        }
        public static string Recipe_Ingredients_Aliase3s
        {
            get
            {
                return culinaryDb4;
            }
        }
    }
}
