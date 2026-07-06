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
        // Busca as ações somente uma vez, no Enable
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

    public void Initialize(BallData data, int playerId)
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
            renderer.material.color = playerId == 1 ? data.player1Color : data.player2Color;
        }

        lastPushTime = -data.forceCooldownTime;
    }

    private void FixedUpdate()
    {
        float speedModifier = Mathf.Max(0.3f, 1f - m_CollectedCoins * 0.05f);
        float speed = BallData.initialVelocity * speedModifier;
        Vector3 move = new(m_MovementInput.x, 0, m_MovementInput.y);

        m_Rigidbody.MovePosition(m_Rigidbody.position + speed * Time.fixedDeltaTime * move);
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
        if (opponent == null) return;
        if (Time.time - lastPushTime < BallData.forceCooldownTime) return;

        float distance = Vector3.Distance(transform.position, opponent.transform.position);
        Vector3 direction = (opponent.transform.position - transform.position).normalized;
        float forceMultiplier = 1f / Mathf.Max(distance, 0.5f);
        float coinMultiplier = 1f + m_CollectedCoins * 0.1f;
        float force = BallData.basePushForce * forceMultiplier * coinMultiplier;

        opponent.m_Rigidbody.AddForce(direction * force, ForceMode.Impulse);
        lastPushTime = Time.time;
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