using UnityEngine;
using Assets.Features.Level.Scripts;
using Assets.Features.Managers.Base;
using System.Collections.Generic;
using TMPro;

namespace Assets.Features.Managers.Scripts
{
    public class MenuManager : BaseManager<MenuManager>
    {
        private List<LevelDefinition> _levels;
        [SerializeField] private TMP_Dropdown _levelDropdown;

        private void Start()
        {
            _levels = GameManager.Instance.Levels;
            _levelDropdown.ClearOptions();

            List<TMP_Dropdown.OptionData> options = new();
            foreach (LevelDefinition level in _levels)
            {
                options.Add(new()
                {
                    text = "Level " + (level.Index + 1).ToString()
                });
            }

            _levelDropdown.AddOptions(options);
            _levelDropdown.value = GameManager.Instance.SelectedIdx;
        }

        public void OnLevelSelected()
        {
            int levelIdx = _levelDropdown.value;
            if (levelIdx < 0 || levelIdx >= _levels.Count) return;
            if (levelIdx != _levels[levelIdx].Index) return;

            GameManager.Instance.UpdateSelectedLevel(levelIdx);
        }

        public void StartGame() => GameManager.Instance.StartLevel();
        public void QuitGame() => GameManager.Instance.QuitGame();
    }
}