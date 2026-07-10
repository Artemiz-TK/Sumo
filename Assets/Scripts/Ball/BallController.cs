using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private PlayerInput m_PlayerInput;

    [Header("Runtime")]
    public BallController opponent;

    public BallData BallData { get; private set; }
    public int PlayerId { get; private set; }

    private Rigidbody m_Rigidbody;
    private InputAction m_MoveAction;
    private InputAction m_PushAction;
    private Vector2 m_MovementInput;
    private int m_CollectedCoins;
    private float lastPushTime;

    public int Coins => m_CollectedCoins;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        if (m_PlayerInput == null)
            m_PlayerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        if (m_PlayerInput != null && m_PlayerInput.actions != null)
        {
            m_MoveAction = m_PlayerInput.actions.FindAction("Move");
            m_PushAction = m_PlayerInput.actions.FindAction("Action");

            if (m_MoveAction != null)
            {
                m_MoveAction.performed += OnMovePerformed;
                m_MoveAction.canceled += OnMoveCanceled;
            }

            if (m_PushAction != null)
                m_PushAction.started += OnPushStarted;
        }
    }

    private void OnDisable()
    {
        if (m_MoveAction != null)
        {
            m_MoveAction.performed -= OnMovePerformed;
            m_MoveAction.canceled -= OnMoveCanceled;
        }

        if (m_PushAction != null)
            m_PushAction.started -= OnPushStarted;
    }

    public void Initialize(BallData data, int playerId, Color ballColor)
    {
        if (data == null)
        {
            return;
        }

        BallData = data;
        PlayerId = playerId;

        string scheme = playerId == 1 ? "PlayerOneControl" : "PlayerTwoControl";
        if (m_PlayerInput == null || m_PlayerInput.devices.Count == 0)
        {
            if (Keyboard.current != null)
                m_PlayerInput.SwitchCurrentControlScheme(scheme, Keyboard.current);
        }
        else
        {
            m_PlayerInput.SwitchCurrentControlScheme(scheme, Keyboard.current);
        }


        transform.localScale = Vector3.one * data.visualScale;
        m_Rigidbody.mass = data.baseMass;

        if (TryGetComponent(out Renderer renderer))
        {
            renderer.material.color = ballColor;
        }

        lastPushTime = -data.forceCooldownTime;
    }

    private void FixedUpdate()
    {
        if (BallData == null)
            return;

        float speedModifier = Mathf.Max(0.3f, 1f - m_CollectedCoins * 0.05f);
        float speed = BallData.initialVelocity * speedModifier;
        Vector3 move = new(m_MovementInput.x, 0, m_MovementInput.y);

        if (move != Vector3.zero)
        {
            Vector3 targetVelocity = move * speed;
            targetVelocity.y = m_Rigidbody.linearVelocity.y;
            m_Rigidbody.AddForce(targetVelocity * 2.5f);
        }
    }

    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        m_MovementInput = ctx.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        m_MovementInput = Vector2.zero;
    }

    private void OnPushStarted(InputAction.CallbackContext ctx)
    {
        TryPush();
    }

    private void TryPush()
    {
        if (m_PushAction == null || !m_PushAction.IsPressed())
            return;

        if (opponent == null) return;
        if (Time.time - lastPushTime < BallData.forceCooldownTime) return;

        float distance = Vector3.Distance(transform.position, opponent.transform.position);
        Vector3 direction = (opponent.transform.position - transform.position).normalized;
        float forceMultiplier = 1f / Mathf.Max(distance, 0.5f);
        float coinMultiplier = 1f + m_CollectedCoins * 0.1f;
        float force = BallData.basePushForce * forceMultiplier * coinMultiplier;

        opponent.m_Rigidbody.linearVelocity = Vector3.zero;
        opponent.m_Rigidbody.AddForce(direction * force, ForceMode.Impulse);
        lastPushTime = Time.time;
    }

    /// <summary>
    /// Retorna o progresso do cooldown (0 a 1). 1 = pronto para usar.
    /// </summary>
    public float GetCooldownProgress()
    {
        if (BallData == null)
            return 1f;

        float elapsed = Time.time - lastPushTime;
        return Mathf.Clamp01(elapsed / BallData.forceCooldownTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Coin")) return;

        m_CollectedCoins++;
        m_Rigidbody.mass = Mathf.Min(BallData.baseMass + m_CollectedCoins * 0.5f, BallData.baseMass * 2f);

        MatchEvents.OnCoinsChanged?.Invoke(PlayerId, m_CollectedCoins);
        Destroy(other.gameObject);
    }
}