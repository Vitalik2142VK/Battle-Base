namespace BattleBase.SaveService
{
    public interface ITutorialSaver
    {
        public ITutorialData TutorialData { get; }

        public void SetTutorialData(ITutorialData data);
    }
}
