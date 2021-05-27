using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterPersonalSkillRatingBO
    {
        MasterPersonalSkillRatingDO pSkillDO = new MasterPersonalSkillRatingDO(Connections.HUMAN_RESOURCE);
        public int InsertPersonalSkillRating(HR_Setup_Personal_Skill_Rating_Master PersonalSkill)
        {
            return pSkillDO.InsertPersonalSkillRating(PersonalSkill);
        }
        public int UpdatePersonalSkillRating(HR_Setup_Personal_Skill_Rating_Master PersonalSkill)
        {
            return pSkillDO.UpdatePersonalSkillRating(PersonalSkill);
        }
        public HR_Setup_Personal_Skill_Rating_Master GetPersoanlSkillRatingById(long PersonalSkillId)
        {
            return pSkillDO.GetPersoanlSkillRatingById(PersonalSkillId);
        }
        public object GetPersonalSkillRating(int startRowIndex, int maximumRows)
        {
            return pSkillDO.GetPersonalSkillRating(startRowIndex, maximumRows);
        }
        public int CountGetPersonalSkillRating(int startRowIndex, int maximumRows)
        {
            return pSkillDO.CountGetPersonalSkillRating(startRowIndex, maximumRows);
        }
    }
}
