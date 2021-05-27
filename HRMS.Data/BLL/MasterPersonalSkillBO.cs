using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterPersonalSkillBO
    {
        MasterPersonalSkillDO pSkillDO = new MasterPersonalSkillDO(Connections.HUMAN_RESOURCE);

        public int InsertPersonalSkill(HR_Setup_Personal_Skill_Master PSkill)
        {
            return pSkillDO.InsertPersonalSkill(PSkill);
        }
        public int UpdatePersonalSkill(HR_Setup_Personal_Skill_Master PersonalSkill)
        {
            return pSkillDO.UpdatePersonalSkill(PersonalSkill);
        }
        public HR_Setup_Personal_Skill_Master GetPersoanlSkillById(long PSkillId)
        {
            return pSkillDO.GetPersoanlSkillById(PSkillId);
        }
        public object GetPersonalSkill(int startRowIndex, int maximumRows)
        {
            return pSkillDO.GetPersonalSkill(startRowIndex, maximumRows);
        }
        public int CountGetPersonalSkill(int startRowIndex, int maximumRows)
        {
            return pSkillDO.CountGetPersonalSkill(startRowIndex, maximumRows);
        }
    }
}
