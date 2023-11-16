using System;
using System.Collections.Generic;
using System.IO;
using System.Resources;
using System.Text.RegularExpressions;

namespace MPANAGTK.Backend
{
    public struct FdGroupCategory
    {
        public string FDGroupId
        {
            get;
            set;
        }

        public string FDGroupDescr
        {
            get;
            set;
        }
    }
    public class CSVFoodDescription : IMPANA
    {
        private Dictionary<FoodNutritionLabels, List<Nutrition>> foodNutr_db;
        private string srFoodDescription;
        private Dictionary<srFoodDescription, List<Nutrition>> foodDescr;

        public Dictionary<srFoodDescription, List<Nutrition>> GetFoodDescr
        {
            get
            {
                return foodDescr;
            }
        }
        private List<FdGroupCategory> FoodGroupCat
        {
            get;
            set;
        }
        public CSVFoodDescription(Dictionary<FoodNutritionLabels, List<Nutrition>> foodNutr_db, string srFoodDescription)
        {
            
            if(!File.Exists(ResourceFilesManager.FoodDescriptionDBsr26_resources))
            {
                FileNonExistantProcess(ResourceFilesManager.FoodDescriptionDBsr26_resources, foodNutr_db, srFoodDescription);
            }
            else if(File.Exists(ResourceFilesManager.FoodDescriptionDBsr26_resources))
            {
                FileExistsProcess(ResourceFilesManager.FoodDescriptionDBsr26_resources);
            }
        }

        private void FileExistsProcess(string resourceFileName)
        {
            System.Diagnostics.Debug.WriteLine($"Reading {resourceFileName} \t Started");
            using (IResourceReader reader = new ResourceReader(resourceFileName))
            {
                foodDescr = new Dictionary<srFoodDescription, List<Nutrition>>();
                System.Collections.IDictionaryEnumerator readerDictionary = reader.GetEnumerator();
                while (readerDictionary.MoveNext())
                {
                    KeyValuePair<srFoodDescription, List<Nutrition>> srFood = (KeyValuePair<srFoodDescription, List<Nutrition>>)readerDictionary.Value;
                    foodDescr.Add(srFood.Key, srFood.Value);
                }
                reader.Close();
            }
            System.Diagnostics.Debug.WriteLine($"Reading {resourceFileName} \t Finished");

        }

        private void FileNonExistantProcess(string ResourceFileName,Dictionary<FoodNutritionLabels, List<Nutrition>> foodNutr_db, string srFoodDescription)
        {
            foodDescr = new Dictionary<srFoodDescription, List<Nutrition>>();
            this.foodNutr_db = foodNutr_db;
            this.srFoodDescription = srFoodDescription;
            //Backend.ReourceFilesManager.SR26Food_DB
            FoodGroupCat = GetFoodGroupCategories(ResourceFilesManager.FD_GROUP);
            LoadsrFoodDescriptions();
            System.Diagnostics.Debug.WriteLine($"{foodDescr.Count}\t{foodNutr_db.Count}");
            CreateResourceFile(ResourceFileName);
        }

        private void CreateResourceFile(string resourceName)
        {
            using (IResourceWriter writer = new ResourceWriter(resourceName))
            {
                int i = 0;
                foreach (KeyValuePair<srFoodDescription, List<Nutrition>> foodInfor in foodDescr)
                {

                    writer.AddResource($"{foodInfor.Key.NDB_No}", foodInfor);
                    //System.Diagnostics.Debug.WriteLine($"Writing Resource Entry\t{i++} of {foodDescr.Count}");
                }
                writer.Generate();
                writer.Close();
            }
            System.Diagnostics.Debug.WriteLine($"Writing Resource {resourceName} Finished ");
        }

        private List<FdGroupCategory> GetFoodGroupCategories(string fdgroupFilePath)
        {
            List<FdGroupCategory> Tempfds = new List<FdGroupCategory>();
            Regex pattern = new Regex("\",\"");
            string[] fdGroups = File.ReadAllLines(fdgroupFilePath);
            foreach(string fdString in fdGroups)
            {
                string[] tmp = pattern.Split(fdString);
                Tempfds.Add(new FdGroupCategory()
                {
                    FDGroupId=tmp[0].Trim('\"').TrimStart('0'),
                    FDGroupDescr= tmp[1].Trim('\"')
                });
            }
            return Tempfds;
        }

        private void LoadsrFoodDescriptions()
        {
            if(File.Exists(srFoodDescription))
            {
                //load all line from csv file
                string[] csvLines = File.ReadAllLines(srFoodDescription);
                for(int i = 0; i < csvLines.Length; i++)
                {
                    //split the lines by comma
                    string[] lineData = csvLines[i].Split(',');
                    //System.Diagnostics.Debug.WriteLine($"{csvLines.Length}={foodNutr_db.Count}=={lineData[0].Trim('\"').TrimStart('0')}=={lineData[1].Trim('\"').TrimStart('0')}==");
                    foreach (KeyValuePair<FoodNutritionLabels,List<Nutrition>> keyValuePair in foodNutr_db)
                    {
                        if(keyValuePair.Key.NDB_No.ToString() == lineData[0].Trim('\"').TrimStart('0'))
                        {
                            srFoodDescription foodDescriptionLabels = new srFoodDescription()
                            {
                                FdGrp_Cd = GetCategoryName(lineData[1].Trim('\"').TrimStart('0')),
                                GmWt_1 = keyValuePair.Key.GmWt_1,
                                GmWt_Desc1 = keyValuePair.Key.GmWt_Desc1,
                                Shrt_Desc = keyValuePair.Key.Shrt_Desc,
                                NDB_No = keyValuePair.Key.NDB_No,
                                Refuse_Pct = keyValuePair.Key.Refuse_Pct
                            };
                            if(!foodDescr.ContainsKey(foodDescriptionLabels))
                            {
                                foodDescr.Add(foodDescriptionLabels, keyValuePair.Value);
                                //System.Diagnostics.Debug.WriteLine($"{foodDescriptionLabels.NDB_No}\t{foodDescriptionLabels.FdGrp_Cd}\t{foodDescriptionLabels.Shrt_Desc}\t{foodDescriptionLabels.GmWt_1}\t{foodDescriptionLabels.GmWt_Desc1}");
                            }
                            break;

                        }
                    }
                }
            }
        }

        private string GetCategoryName(string FdGrp_Cd)
        {
            string fdCatname = "Not Found";
            foreach(FdGroupCategory fdgrp in FoodGroupCat)
            {
                if(fdgrp.FDGroupId == FdGrp_Cd)
                {
                    fdCatname = fdgrp.FDGroupDescr;
                    break;
                }
            }
            return fdCatname;
        }
    }
}