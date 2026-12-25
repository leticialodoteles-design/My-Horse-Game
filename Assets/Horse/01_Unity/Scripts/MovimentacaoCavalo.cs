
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

    public bool maoDireita = true;

    public float velocidadeReal;

    [Header("Som dos cascos")]
    [Range(0f, 1f)] public float volumeGalope = 0.55f;
    [Range(0.03f, 0.4f)] public float transicaoSom = 0.12f;

    private const float Passo = 1.246f;
    private const float Trote = 2.984f;
    private const float Galope = 4.5f;
    private const int PassadasPorGravacao = 4;

    private int andamento;
    private float giroSuave;
    private float velocidade;
    private float limite = Passo;
    private float velocidadeVertical;
    private AudioSource somCascos;

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        animator = GetComponentInChildren<Animator>();

        if (animator != null)
            animator.applyRootMotion = false;

        AudioClip clipe = Resources.Load<AudioClip>("GalopeAreia");
        if (clipe == null)
        {
            Debug.LogWarning("Som GalopeAreia ausente em Resources.", this);
            return;
        }

        // Fonte exclusiva do cavalo do jogador. A câmera já tem AudioListener.
        somCascos = gameObject.AddComponent<AudioSource>();
        somCascos.playOnAwake = false;
        somCascos.loop = true;
        somCascos.spatialBlend = 0f;
        somCascos.volume = 0f;
        somCascos.clip = clipe;
    }

    void Update()
    {
        float dt = Time.deltaTime;

        // Escolha do andamento
        if (Input.GetKeyDown(KeyCode.Alpha1))
            limite = Passo;

        if (Input.GetKeyDown(KeyCode.Alpha2))
            limite = Trote;

        if (Input.GetKeyDown(KeyCode.Alpha3))
            limite = Galope;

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

        float giro = 0f;
        if (Input.GetKey(KeyCode.A)) giro -= 1f;
        if (Input.GetKey(KeyCode.D)) giro += 1f;

        giroSuave = Mathf.MoveTowards(giroSuave, giro, suavidadeGiro * dt);
        float rotacao = Mathf.Lerp(velocidadeRotacao, velocidadeRotacaoGalope,
            velocidade / Galope);
        float curva = CalcularCurva(giroSuave, velocidade);
        if (curva != 0f)
            transform.Rotate(0f, curva * rotacao * dt, 0f);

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

        andamento = EscolherAndamento(velocidadeReal, andamento, alvo);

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

    private static float CalcularCurva(float giro, float velocidadeAtual)
    {
        // Reduz a virada nos primeiros passos e ao parar, sem girar no lugar.
        float apoio = Mathf.InverseLerp(0.05f, Passo * 0.5f, velocidadeAtual);
        float intensidade = Mathf.SmoothStep(0f, 1f, Mathf.Abs(giro));
        return Mathf.Sign(giro) * intensidade * apoio;
    }

    private static int EscolherAndamento(float real, int anterior, float alvo)
    {
        // Uma pequena folga na saída evita oscilações junto aos limites.
        // O trote máximo (2,984) deve sempre sair do galope ao selecionar 2.
        float inicioGalope = anterior == 3 && alvo == Galope ? 2.90f : 3f;
        if (real >= inicioGalope) return 3;
        if (real >= (anterior >= 2 ? 1.35f : 1.45f)) return 2;
        if (real >= (anterior >= 1 ? 0.05f : 0.08f)) return 1;
        return 0;
    }

    private void LateUpdate()
    {
        if (somCascos == null) return;

        bool galopando = andamento == 3 && controller.isGrounded;
        float alvo = galopando ? volumeGalope : 0f;
        float dt = Time.deltaTime;
        float passoVolume = Mathf.Max(0.01f, volumeGalope) * dt /
            Mathf.Max(0.03f, transicaoSom);
        if (volumeGalope <= 0f) passoVolume = 1f;
        somCascos.volume = Mathf.MoveTowards(somCascos.volume, alvo, passoVolume);

        if (somCascos.volume <= 0.001f)
        {
            if (somCascos.isPlaying) somCascos.Stop();
            return;
        }

        if (galopando && animator != null && animator.isActiveAndEnabled &&
            animator.runtimeAnimatorController != null && animator.layerCount > 0)
        {
            AnimatorStateInfo estado = animator.IsInTransition(0)
                ? animator.GetNextAnimatorStateInfo(0)
                : animator.GetCurrentAnimatorStateInfo(0);

            // O loop contém quatro passadas. Cada ciclo do galope contém uma.
            if (estado.length > 0f && (estado.IsName("Base Layer.Galope_Direita") ||
                estado.IsName("Base Layer.Galope_Esquerda")))
            {
                float ritmo = somCascos.clip.length / (PassadasPorGravacao * estado.length);
                somCascos.pitch = Mathf.Clamp(ritmo, 0.8f, 1.4f);
            }
        }

        if (galopando && !somCascos.isPlaying) somCascos.Play();
    }

    private void OnDisable()
    {
        if (somCascos == null) return;
        somCascos.Stop();
        somCascos.volume = 0f;
    }
}
