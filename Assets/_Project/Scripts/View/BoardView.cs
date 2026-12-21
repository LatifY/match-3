
using Match3.Core;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.InputSystem;

namespace Match3.View
{
    public class BoardView : MonoBehaviour
    {
        [SerializeField] private GameObject tileViewPrefab;
        [SerializeField] private int seed;

        private Board board;
        private Grid<TileView> grid;

        private MatchFinder matchFinder;
        private SwapResolver swapResolver;
        private CascadeResolver cascadeResolver;

        const int size = 8;

        void Start()
        {
            BoardGenerator boardGenerator = new BoardGenerator(new System.Random(seed), 5);
            board = boardGenerator.GenerateBoard(size, size);
            grid = new Grid<TileView>(size, size);

            for (int r = 0; r < board.Height; r++)
            {
                for (int c = 0; c < board.Width; c++)
                {
                    grid.SetCell(c, r, Instantiate(tileViewPrefab, new Vector3(c, r, 0), Quaternion.identity, transform).GetComponent<TileView>());
                    grid.GetCell(c, r).SetType(board.GetCell(c, r));
                }
            }

            Camera.main.transform.position = new Vector3((board.Width - 1) / 2f, (board.Height - 1) / 2f, -10);
            Camera.main.orthographicSize = board.Height / 2 + 1;

            matchFinder = new MatchFinder(board);
            swapResolver = new SwapResolver(board, matchFinder);
            cascadeResolver = new CascadeResolver(board, matchFinder, new Gravity(), new Refiller(new System.Random(seed + 1), 5));
        }

        bool isPressed = false;
        Vector2 a,b;

        Vector2 GetMouseWorldPoint()
        {
            Vector3 wp = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            int x = Mathf.RoundToInt(wp.x);
            int y = Mathf.RoundToInt(wp.y);

            if (Mathf.Abs(x) < tileViewPrefab.transform.localScale.x * (board.Width / 2 + 1) ||
                Mathf.Abs(y) < tileViewPrefab.transform.localScale.x * (board.Height / 2 + 1))
            {
                return new Vector2(x,y);

            }
            return new Vector2(-1, -1);
        }

        void Update()
        {
            if (Mouse.current.leftButton.isPressed)
            {
                isPressed = true;
                a = GetMouseWorldPoint();
            }
            else if (isPressed)
            {
                isPressed = false;
                b = GetMouseWorldPoint();

                
            }
        }
    }
}