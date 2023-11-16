using System;
using System.Collections.Generic;
using System.IO;
using System.Resources;
using System.Text.RegularExpressions;

namespace MPANAGTK.Backend
{
    public class CSVReadFoodDB : IMPANA
    {
        public Dictionary<FoodNutritionLabels, List<Nutrition>> FoodNutr_db
        {
            get;
            set;
        }

        private string CSVURLpath
        {
            get;
            set;
        }

        private string[] CSVLines
        {
            get;
            set;
        }

        public CSVReadFoodDB(string csvURL, string fileName, string entryName)
        {
            this.CSVURLpath = csvURL;
            this.CSVLines = System.IO.File.ReadAllLines(CSVURLpath);
            this.FoodNutr_db = new Dictionary<FoodNutritionLabels, List<Nutrition>>();

            string patternMatch = "^.*[0-9],\".*\",[0-9]{1,3},";

            foreach (string foodInfor in CSVLines)
            {
                string info = foodInfor.Substring(Regex.Match(foodInfor, patternMatch).Length);

                FoodNutritionStruct foodNutrition = new FoodNutritionStruct() { Labels = Regex.Match(foodInfor, patternMatch).Value, Values = info };
                FoodNutritionLabels nutritionLabels = CreateFoodNutritionLabels(foodNutrition);

                string[] vs = foodNutrition.Values.Split(',');
                List<Nutrition> foodNutritions = new List<Nutrition>();
                for (int iii = 0; iii < vs.Length; iii++)
                {
                    double tmpDouble = 0.00;
                    double.TryParse(vs[iii], out tmpDouble);
                    Nutrition nutrition = new Nutrition()
                    {
                        Name = (MicroNutrition)iii,
                        Value = tmpDouble
                    };
                    foodNutritions.Add(nutrition);
                }
                FoodNutr_db.Add(nutritionLabels, foodNutritions);

            }
        }

        private static FoodNutritionLabels CreateFoodNutritionLabels(FoodNutritionStruct foodNutrition)
        {
            string gmtPattern = "\".*,\",[0-9]{1,3},\"";
            string grmtTmp = Regex.Match(foodNutrition.Labels, gmtPattern).Value;
            string gmttmp1 = grmtTmp.Trim('"').Trim(',');
            int gmt1 = Regex.Match(gmttmp1, ",\",").Index;
            string gm0 = Regex.Match(foodNutrition.Labels, "^[0-9]{1,}").Value;
            string gm1 = gmttmp1.Substring(0, gmt1);
            string gm2 = gmttmp1.Substring(gmt1, gmttmp1.Length - (gmttmp1.Substring(0, gmt1).Length)).TrimStart(',').TrimStart('"').TrimStart(',');
            string gm3Tmp = foodNutrition.Labels.Substring(Regex.Match(foodNutrition.Labels, $",{gm2},\"").Index + Regex.Match(foodNutrition.Labels, $",{gm2},\"").Length);
            int gmt2 = Regex.Match(gm3Tmp, ",\",").Index;
            string gm3 = gm3Tmp.Substring(0, gmt2);
            string gm4 = gm3Tmp.Substring(gmt2).TrimEnd(',').TrimStart(',').TrimStart('"').TrimStart(',');
            int intgm4 = 0;
            int intgm2 = 0;
            int intgm0 = 0;

            int.TryParse(gm0, out intgm0);
            int.TryParse(gm2, out intgm2);
            int.TryParse(gm4, out intgm4);

            FoodNutritionLabels nutritionLabels = new FoodNutritionLabels()
            {
                NDB_No = intgm0,
                Shrt_Desc = gm1,
                GmWt_1 = intgm2,
                GmWt_Desc1 = gm3,
                Refuse_Pct = intgm4
            };
            return nutritionLabels;
        }
    }
}
