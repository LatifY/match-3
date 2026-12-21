using Match3.Core;
using UnityEngine;

namespace Match3.View
{
    public class TileView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer sr;

        void Awake()
        {
            if(sr == null)
            {
                TryGetComponent<SpriteRenderer>(out sr);
            }
        }

        public void SetType(TileType type)
        {
            switch (type)
            {
                case TileType.Red:
                    sr.color = Color.red;
                    break;
                case TileType.Green:
                    sr.color = Color.green;
                    break;
                case TileType.Blue:
                    sr.color = Color.blue;
                    break;
                case TileType.Pink:
                    sr.color = Color.pink;
                    break;
                case TileType.Yellow:
                    sr.color = Color.yellow;
                    break;
                default:
                    sr.color = Color.white;
                    break;
            }
        }
    }

}