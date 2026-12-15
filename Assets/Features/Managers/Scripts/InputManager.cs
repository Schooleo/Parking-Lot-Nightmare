using Assets.Core.Input;
using Assets.Features.Managers.Base;

namespace Assets.Features.Managers.Scripts
{
    public class InputManager : BaseManager<InputManager>
    {
        public MainActions Inputs { get; private set; }

        public override void Initialize()
        {
            base.Initialize();

            Inputs = new();
        }

        private void OnEnable()
        {
            Inputs.Enable();
        }

        private void OnDisable()
        {
            Inputs.Disable();
        }
    }
}