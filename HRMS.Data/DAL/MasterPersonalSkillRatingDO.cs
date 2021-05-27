using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;
using System.Globalization;

namespace HRMS.Data.DLL
{
    public class MasterPersonalSkillRatingDO
    {
        private Entities dbContext;
        public MasterPersonalSkillRatingDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
        public int InsertPersonalSkillRating(HR_Setup_Personal_Skill_Rating_Master PersonalSkill)
        {
            dbContext.HR_Setup_Personal_Skill_Rating_Master.Add(PersonalSkill);
            int result = dbContext.SaveChanges();
            return result;
        }
        public int UpdatePersonalSkillRating(HR_Setup_Personal_Skill_Rating_Master PersonalSkill)
        {
            int result;
            dbContext.Entry(PersonalSkill).State = System.Data.EntityState.Modified;
            return result = dbContext.SaveChanges();
        }
        public HR_Setup_Personal_Skill_Rating_Master GetPersoanlSkillRatingById(long PersonalSkillId)
        {
            return dbContext.HR_Setup_Personal_Skill_Rating_Master.Where(d => d.PSR_ID == PersonalSkillId).First();
        }
        public object GetPersonalSkillRating(int startRowIndex, int maximumRows)
        {
            var GetPSkill = from pSkill in dbContext.HR_Setup_Personal_Skill_Rating_Master
                            where pSkill.CompanyID == UserProfileInfo.GetProfile.CompanyID
                            orderby pSkill.Rating_Name descending
                            select new { pSkill.PSR_ID, pSkill.Rating_Name, pSkill.Criteria_Rate, pSkill.Criteria_Sign, pSkill.Rating_For };
            return GetPSkill
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountGetPersonalSkillRating(int startRowIndex, int maximumRows)
        {
            var GetPSkill = from pSkill in dbContext.HR_Setup_Personal_Skill_Rating_Master
                            where pSkill.CompanyID == UserProfileInfo.GetProfile.CompanyID
                            select pSkill;
            return GetPSkill
                .Count();
        }
    }
}
