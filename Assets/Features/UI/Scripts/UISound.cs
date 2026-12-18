using Assets.Features.Managers.Scripts;
using UnityEngine;

namespace Assets.Features.UI.Scripts
{
    public class UISound : MonoBehaviour
    {
        public void PlaySound(AudioClip clip)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayUISound(clip);
            }
        }
    }
}