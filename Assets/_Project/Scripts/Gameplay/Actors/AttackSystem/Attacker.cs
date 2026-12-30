using BattleBase.Gameplay.Actors.AttackSystem.Ammo;
using BattleBase.Gameplay.Actors.AttackSystem.Weapons;
using BattleBase.Gameplay.Actors.DamageSystem;
using System;
using System.Collections.Generic;

namespace BattleBase.Gameplay.Actors.AttackSystem
{
    public class Attacker : IAttacker
    {
        private readonly IWeapon _weapon;

        private ITargetController _targetController;
        private IEnalableActor _enalableActor;
        private bool _isAiming;
        private bool _isAttacking;
        private bool _isEnabled;
        private bool _hadTarget;

        public event Action TargetSelected;
        public event Action TargetLosted;
        public event Action Attacked;
        public event Action AttackActivated;
        public event Action AttackDeactivated;
        public event Action SearchingTarget;

        public Attacker(IWeapon weapon, ITargetFinderConfig targetFinderConfig)
        {
            _weapon = weapon ?? throw new ArgumentNullException(nameof(weapon));
            TargetFinderConfig = targetFinderConfig ?? throw new ArgumentNullException(nameof(targetFinderConfig));

            _isAiming = false;
            _isAttacking = false;
            _hadTarget = false;
        }

        public Type KeyType => typeof(IAttacker);

        public IWeaponConfig WeaponConfig => _weapon.Config;

        public ITarget CurrentTarget => _targetController.CurrentTarget;

        public ITargetFinderConfig TargetFinderConfig { get; }

        public bool HasTarget => _targetController.HasTarget;

        public void Init(
            ITargetController targetController,
            IProjectileController projectileController,
            IEnalableActor enalableActor)
        {
            _targetController ??= targetController ?? throw new ArgumentNullException(nameof(targetController));
            _enalableActor ??= enalableActor ?? throw new ArgumentNullException(nameof(enalableActor));

            _weapon.Init(projectileController);
        }

        public void Enable()
        {
            _weapon.Enable();
            _targetController.LoseTarget();
            _isAttacking = false;
            _hadTarget = false;
            _isEnabled = true;
        }

        public void Disable()
        {
            if (_enalableActor.IsEnabled)
            {
                _isEnabled = false;

                return;
            }

            _isEnabled = false;
            _weapon.Disable();
        }

        public void SetTargets(IEnumerable<ITarget> targets)
        {
            if (_isEnabled == false)
                return;

            if (_targetController.TrySelectTarget(targets))
            {
                _hadTarget = true;

                TargetSelected?.Invoke();

                if (_isAttacking == false)
                    AttackActivated?.Invoke();
            }
        }

        public void Update(float delta)
        {
            if (_isEnabled == false)
                return;

            _targetController.Update(delta);

            if (_targetController.HasTarget && _isAiming)
            {
                _weapon.Update(delta);

                if (_weapon.CanAttack)
                {
                    _weapon.AttackTarget(_targetController.CurrentTarget);

                    Attacked?.Invoke();
                }
            }
            else
            {
                if (_weapon.IsReloaded)
                    _weapon.Update(delta);
            }

            if (_targetController.HasTarget == false)
            {
                TargetLosted?.Invoke();

                if (_hadTarget)
                {
                    _hadTarget = false;

                    SearchingTarget?.Invoke();
                }
            }

            if (_targetController.HasTarget == false && _isAttacking)
                AttackDeactivated?.Invoke();
        }

        public void Upgrade(WeaponConfigModificator modificator) =>
            _weapon.Upgrade(modificator);

        public void SetAim(bool isAiming) =>
            _isAiming = isAiming;

        public void SetAttacking(bool isAttacking) =>
            _isAttacking = isAttacking;
    }
}