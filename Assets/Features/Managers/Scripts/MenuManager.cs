using Assets.Features.Managers.Base;

namespace Assets.Features.Managers.Scripts
{
    public class MenuManager : BaseManager<MenuManager>
    {
        public void QuitGame() => GameManager.Instance.QuitGame();
    }
}