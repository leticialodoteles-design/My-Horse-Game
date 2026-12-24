
using UnityEngine;

public class CameraCavalo : MonoBehaviour
{
    public Transform alvo;

    public Vector3 distancia =
        new Vector3(0f, 2.8f, -5.5f);

    public float alturaOlhar = 1.2f;
    public float suavidade = 0.18f;
    public float suavidadeRotacao = 8f;

    private Vector3 velocidadeCamera;

    void Start()
    {
        if (alvo == null)
            return;

        transform.position =
            alvo.position +
            alvo.TransformDirection(distancia);

        transform.LookAt(
            alvo.position + Vector3.up * alturaOlhar
        );
    }

    void LateUpdate()
    {
        if (alvo == null)
            return;

        Vector3 posicaoDesejada =
            alvo.position +
            alvo.TransformDirection(distancia);

        transform.position = Vector3.SmoothDamp(
            transform.position,
            posicaoDesejada,
            ref velocidadeCamera,
            suavidade
        );

        Vector3 pontoOlhar =
            alvo.position + Vector3.up * alturaOlhar;

        Quaternion rotacaoDesejada =
            Quaternion.LookRotation(
                pontoOlhar - transform.position
            );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotacaoDesejada,
            1f - Mathf.Exp(
                -suavidadeRotacao * Time.deltaTime
            )
        );
    }
}
