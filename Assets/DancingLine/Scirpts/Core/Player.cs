using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using DancingLine.Extension;
using UnityEngine.SceneManagement;

namespace DancingLine.Core
{
    public enum PlayerState
    {
        Waiting,
        Moving,
        Dead
    };

    public class Player : MonoSingleTon<Player>
    {
        private PlayerState _state = PlayerState.Waiting;
        public PlayerState State
        {
            get => _state;
            set
            {
                if (_state != value) { onPlayerStateChanged.Invoke(value); }
                _state = value;
            }
        }

        public GameObject tailPrefab;
        public Material LineMaterial;
        public uint TailPoolSize = 50;
        [Space]
        public int Direction1 = 0;
        public int Direction2 = 90;
        public Space MoveSpace = Space.Self;
        [Space]
        public bool CanDie = true;
        public float Speed = 12f;

        private Transform _tailsParent;
        private GameObject _currentTail;
        private Queue<GameObject> _tailQueue = new Queue<GameObject>();

        private bool isGroundedCache;
        private bool isGrounded
        {
            get
            {
                Vector3 gravityDir = Physics.gravity.normalized;
                Vector3 feetCenter = transform.position + gravityDir * 0.5f;
                Vector3 halfExtents = new Vector3(0.49f, 0.01f, 0.49f);
                int layerMask = ~(1 << LayerMask.NameToLayer("Player"));

                Quaternion boxRotation = Quaternion.LookRotation(transform.forward, -gravityDir);

                bool result = Physics.CheckBox(feetCenter, halfExtents, boxRotation, layerMask);

                if (isGroundedCache != result)
                {
                    onGroundedStateChanged.Invoke(result);
                }
                isGroundedCache = result;
                return result;
            }
        }

        //signals
        private UnityAction<bool> onGroundedStateChanged = delegate { };
        public UnityAction<PlayerState> onPlayerStateChanged = delegate { };

        #region Unity Callbacks
        private void Start()
        {
            transform.localRotation = Quaternion.Euler(0, Direction1, 0) * Quaternion.FromToRotation(Vector3.up, -Physics.gravity.normalized);
            _tailsParent = new GameObject("LineTails").transform;
            NewTail();
            GetComponent<MeshRenderer>().material = LineMaterial;
        }

        private void OnEnable()
        {
            onGroundedStateChanged += IsGroundedListener_Tail;
        }

        private void OnDisable()
        {
            onGroundedStateChanged -= IsGroundedListener_Tail;
        }

        private void Update()
        {
            _ = isGrounded;
            if (State == PlayerState.Moving)
            {
                transform.Translate(Speed * Time.deltaTime * Vector3.forward);
                if (_currentTail != null)
                {
                    _currentTail.transform.localScale += new Vector3(0, 0, Speed * Time.deltaTime);
                    _currentTail.transform.Translate(0.5f * Speed * Time.deltaTime * Vector3.forward, MoveSpace);
                }
            }


            if (Input.GetKeyUp(KeyCode.R)) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Obstacle"))
            {
                if (CanDie && State != PlayerState.Dead)
                {
                    State = PlayerState.Dead;
                }
            }
        }
        #endregion

        public void ChangeDirection(int direction1, int direction2, Space moveSpace = Space.Self)
        {
            Direction1 = direction1;
            Direction2 = direction2;
            MoveSpace = moveSpace;
        }

        public void Turn()
        {
            if (State != PlayerState.Moving && !isGrounded)
                return;

            Vector3 upDir = -Physics.gravity.normalized;
            Quaternion alignToGravity = Quaternion.FromToRotation(Vector3.up, upDir);

            Quaternion rot1 = alignToGravity * Quaternion.Euler(0, Direction1, 0);
            Quaternion rot2 = alignToGravity * Quaternion.Euler(0, Direction2, 0);

            if (transform.rotation == rot1)
            {
                transform.rotation = rot2;
            }
            else
            {
                transform.rotation = rot1;
            }

            NewTail();
        }

        private void IsGroundedListener_Tail(bool isGrounded)
        {
            if (isGrounded)
            {
                NewTail();
            }
            else
            {
                _currentTail = null;
            }
        }

        private void NewTail()
        {
            if (_tailQueue.Count <= TailPoolSize)
            {
                GameObject tail = Instantiate(tailPrefab, transform.position, transform.rotation);
                tail.GetComponent<MeshRenderer>().material = LineMaterial;
                tail.transform.parent = _tailsParent;
                _tailQueue.Enqueue(tail);
                tail.name = "Tail_" + _tailQueue.Count;
                _currentTail = tail;
            }
            else
            {
                _currentTail = _tailQueue.Dequeue();
                _currentTail.transform.position = transform.position;
                _currentTail.transform.rotation = transform.rotation;
                _currentTail.transform.localScale = Vector3.one;
                _tailQueue.Enqueue(_currentTail);
            }
        }

        #region Debug
    #if UNITY_EDITOR
        private bool showDebug = true;
        private Rect debugWindowRect = new Rect(10, 10, 300, 520); // 高度调大以容纳按钮
        private string speedInput = "12";
        private string dir1Input = "0,0,0";
        private string dir2Input = "0,90,0";

        private void OnGUI()
        {
            if (!showDebug) return;

            debugWindowRect = GUILayout.Window(999, debugWindowRect, (id) =>
            {
                GUILayout.BeginVertical();

                GUILayout.Label("玩家调试面板", GUI.skin.box);

                // 原有状态信息...
                GUILayout.Label($"状态: {State}");
                GUILayout.Label($"接地: {isGroundedCache}");
                GUILayout.Label($"速度: {Speed:F2}");
                GUILayout.Label($"可死亡: {CanDie}");
                GUILayout.Label($"当前欧拉角: {transform.localEulerAngles}");
                GUILayout.Label($"方向1: {Direction1}");
                GUILayout.Label($"方向2: {Direction2}");
                GUILayout.Label($"尾巴池数量: {_tailQueue.Count}");

                // 显示当前重力
                GUILayout.Label($"当前重力: {Physics.gravity}");

                GUILayout.Space(10);

                // 速度调节...
                GUILayout.Label("设置速度:");
                speedInput = GUILayout.TextField(speedInput);
                if (GUILayout.Button("应用速度"))
                {
                    if (float.TryParse(speedInput, out float s))
                        Speed = s;
                }

                // 方向设置...
                GUILayout.Label("方向1");
                dir1Input = GUILayout.TextField(dir1Input);
                GUILayout.Label("方向2");
                dir2Input = GUILayout.TextField(dir2Input);
                if (GUILayout.Button("应用方向"))
                {
                    Direction1 = Parse(dir1Input);
                    Direction2 = Parse(dir2Input);
                }

                GUILayout.Space(10);

                // ── 重力控制按钮组 ──
                GUILayout.Label("重力控制 (±9.8):", GUI.skin.box);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("+X"))
                    Physics.gravity = new Vector3(9.8f, 0, 0);
                if (GUILayout.Button("-X"))
                    Physics.gravity = new Vector3(-9.8f, 0, 0);
                GUILayout.EndHorizontal();

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("+Y"))
                    Physics.gravity = new Vector3(0, 9.8f, 0);
                if (GUILayout.Button("-Y"))
                    Physics.gravity = new Vector3(0, -9.8f, 0);
                GUILayout.EndHorizontal();

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("+Z"))
                    Physics.gravity = new Vector3(0, 0, 9.8f);
                if (GUILayout.Button("-Z"))
                    Physics.gravity = new Vector3(0, 0, -9.8f);
                GUILayout.EndHorizontal();

                if (GUILayout.Button("重置重力 (0, -9.8, 0)"))
                    Physics.gravity = new Vector3(0, -9.8f, 0);

                GUILayout.Space(10);

                // 状态控制按钮...
                GUILayout.Label("状态控制:");
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("等待"))
                    State = PlayerState.Waiting;
                if (GUILayout.Button("移动"))
                    State = PlayerState.Moving;
                if (GUILayout.Button("死亡"))
                    State = PlayerState.Dead;
                GUILayout.EndHorizontal();

                if (GUILayout.Button("切换 CanDie"))
                    CanDie = !CanDie;

                if (GUILayout.Button("手动 Turn"))
                    Turn();

                GUILayout.Space(10);
                if (GUILayout.Button("关闭面板"))
                    showDebug = false;

                GUILayout.EndVertical();
                GUI.DragWindow();
            }, "Player Debug");
        }

        private int Parse(string input)
        {
            return int.Parse(input.Trim());
        }
    #endif
        #endregion
    }
}