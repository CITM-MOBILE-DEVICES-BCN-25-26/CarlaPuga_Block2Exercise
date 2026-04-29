public class SkillSystem
{
    public int ApplySkill(ISkillType skillType, int baseDamage)
    {
        return skillType.ApplySkill(baseDamage);
    }
}

public interface ISkillType
{
    int ApplySkill(int baseDamage);
}

public class FireSkill : ISkillType
{
    public int ApplySkill(int baseDamage) => baseDamage + 10;
}

public class IceSkill : ISkillType
{
    public int ApplySkill(int baseDamage) => baseDamage + 5;
}

public class PoisonSkill : ISkillType
{
    public int ApplySkill(int baseDamage) => baseDamage + 2;
}
