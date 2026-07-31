public enum ActiveUI
{
    Action, Skill, Event, None
}
public enum DamageType
{                             //ƽa
    Real, StrikeBack, Normal, None, Lost
}
public enum RoundState
{
    StartingMotion, duringMotion , EndingMotion, StartRound, EndRound
}

public enum SkillFailType
{
    NotEnoughMana, NotMeetCondition_HP, None
}
public enum SkillIneffectiveType
{
    Miss, NotMeetCondition_Hit, None
}