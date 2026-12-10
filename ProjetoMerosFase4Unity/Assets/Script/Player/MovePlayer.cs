//using System.Numerics;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;
public class MovePlayer : MonoBehaviour
{
    public Vector2 direction;
    private Rigidbody2D rb;
    public float speed = 0.05f;
    public float rotacaoMax = 20f;
    float velRotacao;
    public float smoothTime = 0.5f;
    public float OffsetRadius;
    public float moveMax = 3f;
    public float moveMin = -3f;
    public Vector3 velocity;
    public float stop;
    public float scaleX,scaleY;
    public MeroFollow follow;
     Vector3 mouseWorldPosition;

    public InputActionAsset InputActions;
    public InputAction moveInput;
    [SerializeField] private Camera mainCamera;
    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }
    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable(); 
    }
    void Awake()
    {
         rb = GetComponent<Rigidbody2D>();
         moveInput = InputSystem.actions.FindAction("Move");
    }
    private void FixedUpdate()
    {
        Movimento();
    }
    public Vector3 GetMouseWorldPosition()
    {
        return mouseWorldPosition;
    }
    public void Movimento()
    {
        var look = moveInput.ReadValue<Vector2>();
        if(follow != null)
        {
            if(follow.returnFollow())
            {
            direction = new Vector2(0, 0).normalized;
            }
            else
            {
                Direction();
            }
        }else{
            Direction();
        }
        

        HandleFlip();
        rb.AddForce(direction * speed);
        rb.linearVelocity = new Vector2(Mathf.Clamp(rb.linearVelocity.x, moveMin, moveMax),Mathf.Clamp(rb.linearVelocity.y, moveMin, moveMax));
        /*if(direction == Vector2.zero){
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, new Vector2(0f, 0f), stop);
        }*/
        float anguloAlvo = direction.y * rotacaoMax;

        if (transform.localScale.x < 0) anguloAlvo = -anguloAlvo;

        float zAtual = transform.eulerAngles.z;
        if (zAtual > 180) zAtual -= 360;

        float zNovo = Mathf.SmoothDampAngle(zAtual, anguloAlvo, ref velRotacao, smoothTime);
        transform.rotation = Quaternion.Euler(0, 0, zNovo);
    }
    void Direction()
    {
        var look = moveInput.ReadValue<Vector2>();
        mouseWorldPosition = mainCamera.ScreenToWorldPoint(look) - transform.position;
        mouseWorldPosition.z = -10f;
        direction = new Vector2(mouseWorldPosition.x, mouseWorldPosition.y).normalized;
    }
     void HandleFlip()
    {
        float escalaAntiga = transform.localScale.x;
        if (direction.x > 0.1f) 
        {
            transform.localScale = new Vector3(scaleX, scaleY, 1);
        }
        else if (direction.x < -0.1f)
        {
            transform.localScale = new Vector3(-scaleX, scaleY, 1);
        }

        if (transform.localScale.x != escalaAntiga)
        {
            Vector3 rot = transform.eulerAngles;
            float z = rot.z;
            if (z > 180) z -= 360;

            transform.rotation = Quaternion.Euler(0, 0, -z);

            velRotacao = 0;
        }

    }
}