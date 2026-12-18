using UnityEngine;

namespace Assets.Features.MatchBar.Scripts
{
    [RequireComponent(typeof(Grid))]
    public class MatchBarView : MonoBehaviour
    {
        private Grid _grid;
        public Grid Grid => _grid;

        private float _capacity = 3;

        [SerializeField] private Vector2 _borderWidth = new(0.4f, 0.3f);

        [SerializeField] private Vector3 _carOffset = new(0f, -0.4f, 0f);
        public Vector3 CarOffset => _carOffset;

        [SerializeField] private SpriteRenderer _barBorder;
        [SerializeField] private SpriteRenderer _barBG;

        public void Initialize(float capacity)
        {
            _capacity = capacity;

            Vector3 offset = new(_capacity / 2f, 0f, 0f);
            transform.position -= offset;
            _barBorder.transform.position += offset;

            _barBG.size =  new(_capacity, 1f);
            _barBorder.size = _barBG.size + _borderWidth;

            _grid = GetComponent<Grid>();
        }
    }
}