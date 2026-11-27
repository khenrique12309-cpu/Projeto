
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Iluminação")]
    public Light sol;
    public Light lua;

    [Header("Céu")]
    public Material skyboxMaterial;

    [Header("Tempo")]
    public float duracaoDoDia = 600f;

    [Header("Intensidade")]
    public float intensidadeSol = 1.2f;
    public float intensidadeLua = 0.25f;

    private float tempo;
    private Material skyboxInstancia;

    public float AnguloAtual { get; private set; }
    public bool EstaDeNoite;


    void Start()
    {
        if (skyboxMaterial != null)
        {
            skyboxInstancia = new Material(skyboxMaterial);
            RenderSettings.skybox = skyboxInstancia;
        }
    }




    void Update()
    {
        tempo += Time.deltaTime;
        tempo %= duracaoDoDia;

        float angulo = (tempo / duracaoDoDia) * 360f;

        AnguloAtual = angulo;

        // Movimento do Sol
        if (sol != null)
        {
            sol.transform.rotation = Quaternion.Euler(
                angulo, 170f, 0f
            );

            float intensidade = Mathf.Clamp01(
                Mathf.Sin(angulo * Mathf.Deg2Rad)
            );

            sol.intensity = intensidade * intensidadeSol;
        }

        // Movimento da Lua
        if (lua != null)
        {
            lua.transform.rotation = Quaternion.Euler(
                angulo + 180f, 170f, 0f
            );

            float intensidadeNoturna = 1f - Mathf.Clamp01(
                Mathf.Sin(angulo * Mathf.Deg2Rad)
            );

            lua.intensity = intensidadeNoturna * intensidadeLua;
        }

        // Intensidade do ambiente
        float intensidadeDia = Mathf.Clamp01(
            Mathf.Sin(angulo * Mathf.Deg2Rad)
        );

        RenderSettings.ambientLight = Color.Lerp(
            new Color(0.04f, 0.05f, 0.12f),
            new Color(0.8f, 0.8f, 0.8f),
            intensidadeDia
        );

        // Transição das cores do céu
        if (skyboxInstancia != null)
        {
            Color corDia = Color.white;
            Color corNoite = new Color(0.12f, 0.16f, 0.35f);

            Color corAtual = Color.Lerp(
                corNoite,
                corDia,
                intensidadeDia
            );

            skyboxInstancia.SetColor("_Tint", corAtual);

            float exposicao = Mathf.Lerp(
                0.2f,
                1f,
                intensidadeDia
            );

            skyboxInstancia.SetFloat("_Exposure", exposicao);
        }
    }

    public void AvancarParaManha()
    {
        tempo = duracaoDoDia * 0.125f;
        EstaDeNoite = false;

    }


}
