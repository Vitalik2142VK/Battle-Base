using System;
using BattleBase.Commands;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialCommandStep : TutorialStep
    {
        private const string ActivationCommandsMissingMessage = "Tutorial activation commands list is missing.";

        private const string DeactivationCommandsMissingMessage = "Tutorial deactivation commands list is missing.";

        private const string CommandMissingMessage = "Tutorial contains a missing command.";

        [Header("Activation")]
        [SerializeField] private CommandBase[] _activationCommands;

        [Header("Deactivation")]
        [SerializeField] private CommandBase[] _deactivationCommands;

        protected override void OnActivated()
        {
            ValidateCommands(_activationCommands, ActivationCommandsMissingMessage);
            ExecuteCommands(_activationCommands);
            Complete();
        }

        protected override void OnDeactivated()
        {
            ExecuteCommands(_deactivationCommands);
        }

        private void ExecuteCommands(CommandBase[] commands)
        {
            foreach (CommandBase command in commands)
                command.Execute();
        }

        private void ValidateCommands(CommandBase[] commands, string missingListMessage)
        {
            if (commands == null)
                throw new InvalidOperationException(missingListMessage);

            foreach (CommandBase command in commands)
            {
                if (command == null)
                    throw new InvalidOperationException(CommandMissingMessage);
            }
        }
    }
}