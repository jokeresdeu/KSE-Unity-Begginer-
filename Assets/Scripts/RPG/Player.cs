using UnityEngine;
using UnityEngine.Serialization;

namespace RPG
{
    public class Player : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _stopDistance = 0.1f;

        [Header("Click Move — Ground")]
        [SerializeField] private LayerMask _groundLayer;
        [SerializeField] private float _clickGroundProbeStartOffset = 0.1f;
        [SerializeField] private float _clickGroundProbeDistance = 20f;

        [Header("Interaction")]
        [SerializeField] private float _interactRange = 2f;
        [SerializeField] private LayerMask _npcLayer;

        [Header("Visual")]
        [FormerlySerializedAs("_playerTransform")]
        [Tooltip("Root of the model / visual hierarchy. Facing is applied to this Transform only (never SpriteRenderer.flipX).")]
        [SerializeField] private Transform _visualHierarchyRoot;

        [SerializeField] private FacingMode _facingMode = FacingMode.RotateY180;

        private enum FacingMode
        {
            [Tooltip("Sets localScale.x sign. Common for flat 2D sprites.")]
            NegativeScaleX,
            [Tooltip("Sets localEulerAngles.y to 0 or 180. Often safer for nested rigs than negative scale.")]
            RotateY180
        }

        private Camera _camera;
        private Vector2 _moveInput;
        private Vector3 _clickDestination;
        private bool _isMovingToClick;
        private float _lastFacingXSign = 1f;

        private void Awake()
        {
            _camera = Camera.main;
        }

        private void Update()
        {
            HandleKeyboardInput();
            HandleClickInput();
            HandleInteraction();
            UpdateMovement();
        }

        private void HandleKeyboardInput()
        {
            _moveInput = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical")
            );

            if (_moveInput.sqrMagnitude > 0)
                _isMovingToClick = false;
        }

        private void HandleClickInput()
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 mouseWorld = _camera.ScreenToWorldPoint(Input.mousePosition);
                mouseWorld.z = 0f;

                var hit = Physics2D.Raycast(mouseWorld, Vector2.zero, 0f, _npcLayer);
                if (hit.collider != null)
                {
                    var npc = hit.collider.GetComponent<NPC>();
                    if (npc != null && npc.IsInRange)
                    {
                        npc.Interact();
                        return;
                    }
                }

                if (!TryGetGroundPointUnderClick(mouseWorld, out Vector2 groundPoint))
                    return;

                _clickDestination = new Vector3(groundPoint.x, groundPoint.y, 0f);
                _isMovingToClick = true;
            }
        }

        private void HandleInteraction()
        {
            if (Input.GetKeyDown(KeyCode.E))
                TryInteractWithNearbyNPC();
        }

        private void TryInteractWithNearbyNPC()
        {
            var hits = Physics2D.OverlapCircleAll(transform.position, _interactRange, _npcLayer);

            float closestDist = float.MaxValue;
            NPC closestNPC = null;

            foreach (var hit in hits)
            {
                var npc = hit.GetComponent<NPC>();
                if (npc == null) continue;

                float dist = Vector2.Distance(transform.position, npc.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closestNPC = npc;
                }
            }

            if (closestNPC != null)
                closestNPC.Interact();
        }

        private void UpdateMovement()
        {
            Vector2 movement = Vector2.zero;

            if (_moveInput.sqrMagnitude > 0)
                movement = _moveInput.normalized;
            else if (_isMovingToClick)
                movement = GetClickMovement();

            if (movement.sqrMagnitude > 0)
                Move(movement);
        }

        private Vector2 GetClickMovement()
        {
            Vector3 direction = _clickDestination - transform.position;

            if (direction.magnitude <= _stopDistance)
            {
                _isMovingToClick = false;
                return Vector2.zero;
            }

            return ((Vector2)direction).normalized;
        }

        private void Move(Vector2 direction)
        {
            transform.position += (Vector3)direction * _moveSpeed * Time.deltaTime;

            if (direction.x != 0f)
            {
                float xSign = Mathf.Sign(direction.x);
                if (!Mathf.Approximately(xSign, _lastFacingXSign))
                {
                    _lastFacingXSign = xSign;
                    ApplyFacing(xSign);
                }
            }
        }

        private void ApplyFacing(float xSign)
        {
            Transform target = _visualHierarchyRoot != null ? _visualHierarchyRoot : transform;

            if (_facingMode == FacingMode.RotateY180)
            {
                Vector3 e = target.localEulerAngles;
                e.y = xSign > 0f ? 0f : 180f;
                target.localEulerAngles = e;
                return;
            }

            Vector3 scale = target.localScale;
            float magnitude = Mathf.Abs(scale.x);
            if (magnitude < Mathf.Epsilon)
                magnitude = 1f;
            scale.x = magnitude * xSign;
            target.localScale = scale;
        }

        private bool TryGetGroundPointUnderClick(Vector2 clickWorld, out Vector2 groundPoint)
        {
            groundPoint = default;
            Vector2 origin = clickWorld + Vector2.up * _clickGroundProbeStartOffset;
            RaycastHit2D groundHit = Physics2D.Raycast(origin, Vector2.down, _clickGroundProbeDistance, _groundLayer);
            if (groundHit.collider == null)
                return false;
            groundPoint = groundHit.point;
            return true;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, _interactRange);

            if (_isMovingToClick)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(transform.position, _clickDestination);
                Gizmos.DrawWireSphere(_clickDestination, 0.2f);
            }
        }
    }
}
