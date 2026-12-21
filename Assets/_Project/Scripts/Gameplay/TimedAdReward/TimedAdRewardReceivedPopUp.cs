using System;
using BattleBase.Commands;
using BattleBase.UI.PopUps;
using TMPro;
using UnityEngine;

namespace BattleBase.Gameplay.TimedAdReward
{
    public class TimedAdRewardReceivedPopUp : PopUp
    {
        [SerializeField] private TMP_Text _rewardText;
        [SerializeField] private CommandBase[] _commandsToShow;

        public void ShowReward(int amount)
        {
            if (_rewardText == null)
                throw new NullReferenceException(nameof(_rewardText));

            _rewardText.text = $"+{amount}";
            _rewardText.ForceMeshUpdate();
            Show();

            foreach (CommandBase command in _commandsToShow)
            {
                if (command == null)
                    throw new NullReferenceException(nameof(command));

                command.Execute();
            }

            Show();
        }
    }
}