namespace BattleBase.SaveService
{
    public interface ITutorialData : IChangeTrackable<ITutorialData>
    {
        public int CompletedStagesCount { get; }
    }
}
