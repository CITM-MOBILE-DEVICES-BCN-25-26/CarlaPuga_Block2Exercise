using System;

public class RewardSystem
{
    public void GiveReward(IRewardType rewardType)
    {
        rewardType.GiveReward();
    }
}

public interface IRewardType
{
    void GiveReward();
}

public class Coins : IRewardType
{
    public void GiveReward()
    {
        Console.WriteLine("Giving coins");
    }
}

public class Item : IRewardType
{
    public void GiveReward()
    {
        Console.WriteLine("Giving item");
    }
}

public class Unlock : IRewardType
{
    public void GiveReward()
    {
        Console.WriteLine("Unlocking content");
    }
}