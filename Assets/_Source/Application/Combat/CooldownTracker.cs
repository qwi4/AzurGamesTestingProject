namespace Game.Application.Combat
{
    public class CooldownTracker
    {
        private float _remaining;

        public bool IsReady => _remaining <= 0f;

        public void Tick(float deltaTime)
        {
            if (_remaining > 0f)
                _remaining -= deltaTime;
        }

        public void Reset(float cooldown)
        {
            _remaining = cooldown;
        }
    }
}