using UnityEngine;

/// <summary>Controle de teste em Play Mode pelo Inspector. Não desloca o GameObject.</summary>
[RequireComponent(typeof(Animator))]
public class CavaloTesteAndamentos : MonoBehaviour
{
    public enum Andamento { Parado = 0, Passo = 1, Trote = 2, Galope = 3 }
    public Andamento andamento = Andamento.Parado;
    [Range(0f, 4.5f)] public float velocidade = 1f;
    public bool maoDireita = true;

    [Tooltip("Velocidade limitada à faixa do andamento escolhido; apenas controla a amplitude do ciclo.")]
    public float velocidadeDaAnimacao;
    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        anim.applyRootMotion = false;
    }

    private void Update()
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;
        switch (andamento)
        {
            case Andamento.Passo:
                velocidadeDaAnimacao = Mathf.Clamp(velocidade, 0.646f, 1.246f);
                break;
            case Andamento.Trote:
                velocidadeDaAnimacao = Mathf.Clamp(velocidade, 1.714f, 2.984f);
                break;
            case Andamento.Galope:
                velocidadeDaAnimacao = Mathf.Clamp(velocidade, 2.905f, 4.500f);
                break;
            default:
                velocidadeDaAnimacao = 0f;
                break;
        }
        anim.SetInteger("Andamento", (int)andamento);
        anim.SetBool("MaoDireita", maoDireita);
        anim.SetFloat("Velocidade", velocidadeDaAnimacao, 0.12f, Time.deltaTime);
    }
}
