using UnityEngine;

namespace _LveLessons.Interaction.playER1
{
    public class Player : MonoBehaviour
    {
        [SerializeField] private float jumpForce = 5f;
        [SerializeField] private float moveSpeed = 5f;

        private Rigidbody2D _rb2D;
        private Animator _animator;
        private SpriteRenderer _spriteRenderer;
        private Health _health;

        private int _lastDirection = 1;
        private bool _isGrounded;

        private void Start()
        {
            _rb2D = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _health = GetComponent<Health>();

            // Загружаем сохраненную скорость при запуске игры
            moveSpeed = PlayerPrefs.GetFloat("PlayerSpeed", moveSpeed);
        }

        private void Update()
        {
            if (!_health.IsAlive())
            {
                _rb2D.linearVelocity = new Vector2(0, _rb2D.linearVelocity.y);
                UpdateAnimationParameters();
                return;
            }

            HandleMovement();
            UpdateAnimationParameters();

            if (_isGrounded && Input.GetKeyDown(KeyCode.Space))
            {
                _rb2D.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);

                _animator.SetTrigger("Jump");

                _isGrounded = false;
                _animator.SetBool("isGrounded", false);
            }
        }

        private void HandleMovement()
        {
            float move = Input.GetAxisRaw("Horizontal");

            _rb2D.linearVelocity = new Vector2(move * moveSpeed, _rb2D.linearVelocity.y);

            if (move < 0)
                _lastDirection = 1;
            else if (move > 0)
                _lastDirection = -1;

            _spriteRenderer.flipX = _lastDirection == 1;
        }

        // ---------------- Анімації ----------------

        private void UpdateAnimationParameters()
        {
            float horizontalSpeed = Mathf.Abs(_rb2D.linearVelocity.x);

            _animator.SetFloat("Speed", horizontalSpeed);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            _isGrounded = true;
            _animator.SetBool("isGrounded", true);
        }

        // ---------------- Магазин ----------------

        // Этот метод использует ShopManager для обновления скорости
        public void SetSpeed(float newSpeed)
        {
            moveSpeed = newSpeed;
        }
    }
}