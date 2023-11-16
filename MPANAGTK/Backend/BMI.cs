using System.Collections.Generic;
using System.ComponentModel;

namespace MPANAGTK.Backend
{
    public enum BMIStatus
    {
        Underweight,
        NormalWeight,
        PreObesity,
        ObesityClassI,
        ObesityClassII,
        ObesityClassIII
    }

    public enum ActivityLevel
    {
        Sedentary,
        LightlyActive,
        ModeratelyActive,
        VeryActive,
        ExtraActive
    }

    public enum Gender
    {
        Female,
        Male
    }

    public class BMI
    {
        private double BodyWeight =0;

        public double Weight
        {
            get
            {
                return BodyWeight;
            }
            set
            {
                BodyWeight = value;
                OnPropertyChanged(nameof(BodyBMI));
                OnBMRPropertyChanged(nameof(BodyBMR));
            }
        }

        private double BodyHeight =0;

        public double Height
        {
            get
            {
                return BodyHeight;
            }
            set
            {
                BodyHeight = value;
                OnPropertyChanged(nameof(BodyBMI));
                OnBMRPropertyChanged(nameof(BodyBMR));
            }
        }

        private int BodyAge = 0;

        public int Age
        {
            get
            {
                return BodyAge;
            }
            set
            {
                BodyAge = value;
                OnBMRPropertyChanged(nameof(BodyBMR));
            }
        }

        private Gender BodyGender = Gender.Female;

        public Gender Gender
        {
            get
            {
                return BodyGender;
            }
            set
            {
                BodyGender = value;
                OnBMRPropertyChanged(nameof(BodyBMR));
            }
        }

        private ActivityLevel BodyActivityLevel = ActivityLevel.Sedentary;

        public ActivityLevel ActivityLevel
        {
            get
            {
                return BodyActivityLevel;
            }
            set
            {
                BodyActivityLevel = value;
                OnActivityLevelPropertyChanged(nameof(MaintainWeightBMR));

            }
        }

        public double BodyBMI
        {
            get
            {
                return (Weight/(Height*Height));
            }
        }

        public double BodyBMR
        {
            get
            {
                double bmr = (10 * Weight + 6.25 * Height - 5 * Age);
                if (this.Gender.Equals(Gender.Female))
                {
                    return bmr - 161;
                }
                else
                {
                    return bmr + 5;
                }
            }
        }

        public double MaintainWeightBMR
        {
            get
            {
                double maintainBmr = 0;
                switch (this.ActivityLevel)
                {
                    case ActivityLevel.Sedentary:
                        {
                            maintainBmr = BodyBMR * 1.2;
                            break;
                        }
                    case ActivityLevel.LightlyActive:
                        {
                            maintainBmr = BodyBMR * 1.375;
                            break;
                        }
                    case ActivityLevel.ModeratelyActive:
                        {
                            maintainBmr = BodyBMR * 1.550;
                            break;
                        }
                    case ActivityLevel.VeryActive:
                        {
                            maintainBmr = BodyBMR * 1.725;
                            break;
                        }
                    case ActivityLevel.ExtraActive:
                        {
                            maintainBmr = BodyBMR * 1.9;
                            break;
                        }
                }
                return maintainBmr;
            }
            
        }

        public event PropertyChangedEventHandler BodyBMIPropertyChanged;

        private void OnPropertyChanged(string BodyBMIProperty)
        {
            BodyBMIPropertyChanged?.Invoke(this, new PropertyChangedEventArgs(BodyBMIProperty));
        }

        public event PropertyChangedEventHandler BodyBMRPropertyChanged;

        private void OnBMRPropertyChanged(string BodyBMRProperty)
        {
            BodyBMRPropertyChanged?.Invoke(this, new PropertyChangedEventArgs(BodyBMRProperty));
        }

        public event PropertyChangedEventHandler BodyActivityPropertyChanged;

        private void OnActivityLevelPropertyChanged(string BodyActivityProperty)
        {
            BodyActivityPropertyChanged?.Invoke(this, new PropertyChangedEventArgs(BodyActivityProperty));
        }
    }
}