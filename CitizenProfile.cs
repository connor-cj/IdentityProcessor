using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityProcessor
{
    public class CitizenProfile
    {
        public string FullName { get; set; }
        public string IDNumber { get; set; }
        public int Age { get; private set; }
        public string CitizenshipStatus { get; set; }

        public CitizenProfile(string fullName, string idNumber, string citizenshipStatus)
        {
            FullName = fullName;
            IDNumber = idNumber;
            CitizenshipStatus = citizenshipStatus;

            CalculateAge();
        }

        private void CalculateAge()
        {
            if (string.IsNullOrWhiteSpace(IDNumber) || IDNumber.Length < 6)
                return;

            string yyStr = IDNumber.Substring(0, 2);
            string mmStr = IDNumber.Substring(2, 2);
            string ddStr = IDNumber.Substring(4, 2);

            if (int.TryParse(yyStr, out int yy) &&
                int.TryParse(mmStr, out int mm) &&
                int.TryParse(ddStr, out int dd))
            {
                int currentYear = DateTime.Now.Year;
                int currentYY = currentYear % 100;

                
                int century = (yy > currentYY) ? 1900 : 2000;
                int birthYear = century + yy;

                try
                {
                    DateTime birthDate = new DateTime(birthYear, mm, dd);
                    Age = currentYear - birthDate.Year;

                    
                    if (DateTime.Now.DayOfYear < birthDate.DayOfYear)
                    {
                        Age--;
                    }
                }
                catch
                {
                    
                    Age = 0;
                }
            }
        }

        
        public string ValidateID()
        {
            
            if (string.IsNullOrWhiteSpace(IDNumber) || IDNumber.Length != 13)
            {
                return "Invalid ID. Must be exactly 13 digits.";
            }

            
            foreach (char c in IDNumber)
            {
                if (!char.IsDigit(c))
                {
                    return "Invalid ID. Must contain only numbers.";
                }
            }

            if (Age <= 0 || Age > 120)
            {
                return "Invalid ID. Could not calculate a valid age.";
            }
            return $"Valid ID. Citizen is {Age} years old.";
        }
    }
}
