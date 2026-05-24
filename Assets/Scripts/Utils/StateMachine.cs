using System.Collections.Generic;

namespace ShadowRemnants.Utils
{
    public interface IState
    {
        void OnEnter();
        void OnUpdate();
        void OnExit();
    }

    /// <summary>
    /// Generic reusable state machine.
    /// </summary>
    public class StateMachine
    {
        private IState _currentState;
        private Dictionary<System.Type, IState> _states = new Dictionary<System.Type, IState>();

        public IState CurrentState => _currentState;

        public void AddState(IState state)
        {
            var type = state.GetType();
            if (!_states.ContainsKey(type))
            {
                _states.Add(type, state);
            }
        }

        public void ChangeState<T>() where T : IState
        {
            var type = typeof(T);
            if (_states.TryGetValue(type, out var newState))
            {
                _currentState?.OnExit();
                _currentState = newState;
                _currentState?.OnEnter();
            }
        }

        public void Update()
        {
            _currentState?.OnUpdate();
        }
    }
}
