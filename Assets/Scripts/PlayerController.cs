using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// hey man im sorry but i think only god knows how this code works

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private bool isMoving;
    public bool isPaused = false;

    private Vector3 target;
    private Animator animator;
    private Camera cam;
    private Rigidbody2D rb;

    private bool playingFootsteps = false;
    private float footstepSpeed = 0.5f;

    [Header("Hiding Settings")]
    public GameObject playerLight;
    private SpriteRenderer spriteRenderer;
    public bool isHidden = false; // are we hiding or not


    [SerializeField] float interactDistance; // distance to interact

    private void Awake()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        target = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();

        rb.gravityScale = 0;
        rb.freezeRotation = true;
    }

    private void Update()
    {
        if (isHidden || isPaused ) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = Mathf.Abs(cam.transform.position.z);
            Vector3 worldPos = cam.ScreenToWorldPoint(mousePos);

            Vector2 mousePos2D = new Vector2(worldPos.x, worldPos.y);
            RaycastHit2D hit = Physics2D.Raycast(mousePos2D, Vector2.zero);

            // see what's being hit by the raycast
            if (hit.collider != null)
            {
                Debug.Log("My raycast hit: " + hit.collider.gameObject.name);
            }
            else
            {
                Debug.Log("My raycast hit absolutely nothing!");
            }

            if (hit.collider != null)
            {
                InteractWith interactable = hit.collider.GetComponent<InteractWith>();
                CodeTrigger codeLock = hit.collider.GetComponent<CodeTrigger>();
                NoteObject note = hit.collider.GetComponent<NoteObject>();

                if (interactable != null || codeLock != null || note != null)
                {
                    float dist = Vector2.Distance(transform.position, hit.collider.transform.position);

                    if (dist <= interactDistance)
                    {
                        if (note != null) note.ToggleNote();
                        else if (codeLock != null && !interactable.CheckedStatus()) codeLock.initiateCode();
                        else interactable.Interact();

                        return;
                    }
                    else Debug.Log("Too far away to interact!");
                }
            }

            target = worldPos;
            target.z = transform.position.z;

            Vector3 direction = (target - transform.position).normalized;

            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y)) direction.y = 0;
            else direction.x = 0;

            animator.SetFloat("moveX", direction.x);
            animator.SetFloat("moveY", direction.y);

            StartFootsteps();
            isMoving = true;
            animator.SetBool("isMoving", true);
        }

        if (isMoving)
        {
            Vector3 newPos = Vector3.MoveTowards(rb.position, target, moveSpeed * Time.deltaTime);
            rb.MovePosition(newPos);

            if (Vector2.Distance(rb.position, target) < 0.05f)
            {
                StopMovement();
            }
        }
    }

    public void StopMovement()
    {
        StopFootsteps();
        isMoving = false;
        target = transform.position;

        if (animator != null)
        {
            animator.SetBool("isMoving", false);
            animator.SetFloat("moveX", 0);
            animator.SetFloat("moveY", 0);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isMoving)
        {
            StopMovement();
        }
    }

    public void SetHiddenState(bool hide)
    {
        isHidden = hide;
        spriteRenderer.enabled = !hide;

        if (playerLight != null)
        {
            playerLight.SetActive(!hide);
        }

        if (hide)
        {
            StopMovement();
            gameObject.layer = LayerMask.NameToLayer("HiddenPlayer");
        }
        else
        {
            gameObject.layer = LayerMask.NameToLayer("Player");
        }
    }

    void StartFootsteps()
    {
        if (!playingFootsteps)
        {
            playingFootsteps = true;
            InvokeRepeating(nameof(PlayFootsteps), 0f, footstepSpeed);
        }
    }

    void StopFootsteps()
    {
        playingFootsteps = false;
        CancelInvoke(nameof(PlayFootsteps));
    }

    void PlayFootsteps()
    {
        SoundEffectManager.Play("PlayerFootsteps");
    }
}
