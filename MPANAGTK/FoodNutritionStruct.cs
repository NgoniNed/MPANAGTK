using System;
namespace MPANAGTK
{
    [Serializable]
    public struct FoodNutritionStruct
    {
        public string Labels
        {
            get;
            set;
        }

        public string Values
        {
            get;
            set;
        }
    }
    [Serializable]
    public struct FoodNutritionLabels
    {
        public int NDB_No
        {
            get;
            set;
        }

        public string Shrt_Desc
        {
            get;
            set;
        }

        public int GmWt_1
        {
            get;
            set;
        }

        public string GmWt_Desc1
        {
            get;
            set;
        }

        public int Refuse_Pct
        {
            get;
            set;
        }
    }
    [Serializable]
    public struct srFoodDescription
    {
        public int NDB_No
        {
            get;
            set;
        }
        public string FdGrp_Cd
        {
            get;
            set;
        }
        public string Shrt_Desc
        {
            get;
            set;
        }

        public int GmWt_1
        {
            get;
            set;
        }

        public string GmWt_Desc1
        {
            get;
            set;
        }

        public int Refuse_Pct
        {
            get;
            set;
        }
    }
    [Serializable]
    public struct Nutrition
    {
        public MicroNutrition Name
        {
            get;
            set;
        }

        public double Value
        {
            get;
            set;
        }
    }

    [Serializable]
    public enum MicroNutrition
    {
        Water,
        Energ_Kcal,
        Protein_g,
        Lipid_Tot_g,
        Ash_g,
        Carbohydrt_g,
        Fiber_TD_g,
        Sugar_Tot_g,
        Calcium_mg,
        Iron_mg,
        Magnesium_mg,
        Phosphorus_mg,
        Potassium_mg,
        Sodium_mg,
        Zinc_mg,
        Copper_mg,
        Manganese_mg,
        Selenium_µg,
        Vit_C_mg,
        Thiamin_mg,
        Riboflavin_mg,
        Niacin_mg,
        Panto_Acid_mg,
        Vit_B6_mg,
        Folate_Tot_µg,
        Folic_Acid_µg,
        Food_Folate_µg,
        Folate_DFE_µg,
        Choline_Tot_mg,
        Vit_B12_µg,
        Vit_A_IU,
        Vit_A_RAE,
        Retinol_µg,
        Alpha_Carot_µg,
        Beta_Carot_µg,
        Beta_Crypt_µg,
        Lycopene_µg,
        LutZea_µg,
        Vit_E_mg,
        Vit_D_µg,
        Vit_D_IU,
        Vit_K_µg,
        FA_Sat_g,
        FA_Mono_g,
        FA_Poly_g,
        Cholestrl_mg
    }
}
