using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;
using System.Globalization;

namespace HRMS.Data.DLL
{
    public class MasterPersonalSkillDO
    {
        private Entities dbContext;
        public MasterPersonalSkillDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
        public int InsertPersonalSkill(HR_Setup_Personal_Skill_Master PersonalSkill)
        {
            dbContext.HR_Setup_Personal_Skill_Master.Add(PersonalSkill);
            int result = dbContext.SaveChanges();
            return result;
        }
        public int UpdatePersonalSkill(HR_Setup_Personal_Skill_Master PersonalSkill)
        {
            int result;
            dbContext.Entry(PersonalSkill).State = System.Data.EntityState.Modified;
            return result = dbContext.SaveChanges();
        }
        public HR_Setup_Personal_Skill_Master GetPersoanlSkillById(long PersonalSkillId)
        {
            return dbContext.HR_Setup_Personal_Skill_Master.Where(d => d.PS_ID == PersonalSkillId).First();
        }
        public object GetPersonalSkill(int startRowIndex, int maximumRows)
        {
            var GetPSkill = from pSkill in dbContext.HR_Setup_Personal_Skill_Master
                            where pSkill.CompanyID == UserProfileInfo.GetProfile.CompanyID
                            orderby pSkill.Name descending
                            select new { pSkill.PS_ID, pSkill.Name, pSkill.Max_Score, pSkill.Is_Active };
            return GetPSkill
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountGetPersonalSkill(int startRowIndex, int maximumRows)
        {
            var GetPSkill = from pSkill in dbContext.HR_Setup_Personal_Skill_Master
                            where pSkill.CompanyID == UserProfileInfo.GetProfile.CompanyID
                            select pSkill;
            return GetPSkill
                .Count();
        }
    }
}
