
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MovimentacaoCavalo : MonoBehaviour
{
    public Animator animator;

    public float aceleracao = 1.3f;
    public float desaceleracao = 2f;
    public float velocidadeRotacao = 65f;
    public float velocidadeRotacaoGalope = 35f;
    public float suavidadeGiro = 4f;

private float giroSuave;

    public bool maoDireita = true;

    public float velocidadeReal;

    private float velocidade = 0f;
    private float limite = 1.246f;
    private float velocidadeVertical;

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        animator = GetComponentInChildren<Animator>();

        if (animator != null)
            animator.applyRootMotion = false;
    }

    void Update()
    {
        float dt = Time.deltaTime;

        // Escolha do andamento
        if (Input.GetKeyDown(KeyCode.Alpha1))
            limite = 1.246f;

        if (Input.GetKeyDown(KeyCode.Alpha2))
            limite = 2.984f;

        if (Input.GetKeyDown(KeyCode.Alpha3))
            limite = 4.5f;

        // Aceleração e desaceleração
        float alvo = 0f;

        if (Input.GetKey(KeyCode.W) &&
            !Input.GetKey(KeyCode.S))
        {
            alvo = limite;
        }

        float taxa = alvo > velocidade
            ? aceleracao : desaceleracao;

        velocidade = Mathf.MoveTowards(
            velocidade, alvo, taxa * dt
        );

        // Rotação progressiva
float giro = 0f;

if (Input.GetKey(KeyCode.A))
    giro -= 1f;

if (Input.GetKey(KeyCode.D))
    giro += 1f;

giroSuave = Mathf.MoveTowards(
    giroSuave, giro, suavidadeGiro * dt
);

float fator = Mathf.InverseLerp(
    0f, 4.5f, velocidade
);

float rotacao = Mathf.Lerp(
    velocidadeRotacao,
    velocidadeRotacaoGalope,
    fator
);

if (velocidade > 0.05f)
{
    transform.Rotate(
        0, giroSuave * rotacao * dt, 0
    );
}

        // Gravidade
        if (controller.isGrounded &&
            velocidadeVertical < 0)
        {
            velocidadeVertical = -2f;
        }

        velocidadeVertical += Physics.gravity.y * dt;

        // Deslocamento
        Vector3 movimento =
            transform.forward * velocidade;

        movimento.y = velocidadeVertical;

        controller.Move(movimento * dt);

        // Velocidade horizontal real
        Vector3 v = controller.velocity;
        v.y = 0f;

        velocidadeReal = v.magnitude;

        // Seleção automática da animação
        int andamento = 0;

        if (velocidadeReal >= 3f)
            andamento = 3;
        else if (velocidadeReal >= 1.45f)
            andamento = 2;
        else if (velocidadeReal >= 0.08f)
            andamento = 1;

        // Comunicação com o Animator
        if (animator != null)
        {
            animator.SetFloat(
                "Velocidade", velocidadeReal, 0.12f, dt
            );

            animator.SetInteger("Andamento", andamento);
            animator.SetBool("MaoDireita", maoDireita);
        }
    }
}
