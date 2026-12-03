using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class Dado3DVisual : MonoBehaviour
{
    [Header("Imagem antiga do dado")]
    [Tooltip("Arraste o componente Image do dado 2D original. Se este script estiver no proprio Image, pode ficar vazio.")]
    public Image imagem2D;

    [Header("Visual na interface")]
    [Range(55f, 170f)] public float tamanhoNaTela = 100f;
    [Range(128, 512)] public int resolucao = 256;
    [Tooltip("Usa o dado na posicao da imagem 2D original.")]
    public bool ocultarImagemAntiga = true;

    [Header("Materiais persistentes (obrigatorios no build)")]
    [Tooltip("Material .mat salvo em Assets. Nao use apenas Shader.Find em tempo de execucao.")]
    public Material materialBaseCorpo;
    [Tooltip("Material .mat salvo em Assets para os pontos do dado.")]
    public Material materialBasePontos;

    [Header("Animacao")]
    [Range(0.02f, 0.35f)] public float alturaDoSalto = 0.15f;
    public bool rodarDuranteAPausa = true;

    private sealed class DadoRender
    {
        public GameObject objeto;
        public Transform corpo;
        public Vector3 posicaoBase;
        public Camera camera;
        public RenderTexture textura;
        public RawImage imagemUI;
        public Mesh corpoMesh;
        public Mesh pontosMesh;
        public Material materialCorpo;
        public Material materialPontos;
        public Texture2D texturaMadeira;
    }

    private readonly DadoRender[] dados = new DadoRender[2];
    private GameObject cenaPrivada;
    private Light luz;
    private Color corAnterior;
    private bool imagemOcultada;
    private bool pronto;
    private bool animando;

    private const int camadaExclusiva = 2;

    private void Awake()
    {
        if (imagem2D == null)
            imagem2D = GetComponent<Image>();

        if (imagem2D == null)
        {
            Debug.LogError("Dado3DVisual: conecte Imagem 2D no Inspector.", this);
            enabled = false;
            return;
        }

        try
        {
            Construir();
            pronto = true;
            ExibirFaces(1, 0);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Dado3DVisual: nao foi possivel criar o dado 3D. " + e, this);
            LiberarRecursos();
            enabled = false;
        }
    }

    public bool EstaPronto()
    {
        return pronto && isActiveAndEnabled && dados[0] != null;
    }

    private void Construir()
    {
        corAnterior = imagem2D.color;
        cenaPrivada = new GameObject("Dado3D_CenaIsolada_ETAPA19");
        cenaPrivada.transform.position = new Vector3(3500f, 3500f, 3500f);

        GameObject objetoLuz = new GameObject("LuzDado3D");
        objetoLuz.transform.SetParent(cenaPrivada.transform, false);
        objetoLuz.transform.localPosition = new Vector3(0f, 3.8f, -3f);
        luz = objetoLuz.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.range = 22f;
        luz.intensity = 2.7f;
        luz.shadows = LightShadows.None;
        luz.cullingMask = 1 << camadaExclusiva;

        for (int i = 0; i < 2; i++)
            dados[i] = ConstruirDado(i);

        if (ocultarImagemAntiga)
        {
            Color transparente = corAnterior;
            transparente.a = 0f;
            imagem2D.color = transparente;
            imagemOcultada = true;
        }
    }

    private DadoRender ConstruirDado(int indice)
    {
        DadoRender d = new DadoRender();
        d.objeto = new GameObject("RenderDado" + (indice + 1));
        d.objeto.transform.SetParent(cenaPrivada.transform, false);
        d.objeto.transform.localPosition = new Vector3(indice * 6f, 0f, 0f);
        d.posicaoBase = d.objeto.transform.position;

        GameObject modelo = new GameObject("DadoMadeira3D");
        modelo.transform.SetParent(d.objeto.transform, false);
        d.corpo = modelo.transform;
        d.corpo.localPosition = Vector3.zero;
        DefinirCamadaRecursiva(modelo, camadaExclusiva);

        d.corpoMesh = GerarMalhaCuboArredondado(0.085f);
        GameObject forma = new GameObject("CuboArredondado");
        forma.transform.SetParent(modelo.transform, false);
        forma.layer = camadaExclusiva;
        MeshFilter filtro = forma.AddComponent<MeshFilter>();
        filtro.sharedMesh = d.corpoMesh;
        MeshRenderer render = forma.AddComponent<MeshRenderer>();
        d.texturaMadeira = GerarTexturaMadeira();
        d.materialCorpo = CriarMaterial(materialBaseCorpo, new Color(0.96f, 0.80f, 0.52f, 1f));
        d.materialCorpo.mainTexture = d.texturaMadeira;
        if (d.materialCorpo.HasProperty("_Glossiness"))
            d.materialCorpo.SetFloat("_Glossiness", 0.37f);
        render.sharedMaterial = d.materialCorpo;
        render.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        render.receiveShadows = false;

        d.pontosMesh = GerarMalhaPontos();
        GameObject pontos = new GameObject("Pontos_1_a_6");
        pontos.transform.SetParent(modelo.transform, false);
        pontos.layer = camadaExclusiva;
        MeshFilter filtroPontos = pontos.AddComponent<MeshFilter>();
        filtroPontos.sharedMesh = d.pontosMesh;
        MeshRenderer renderPontos = pontos.AddComponent<MeshRenderer>();
        d.materialPontos = CriarMaterial(materialBasePontos, new Color(0.13f, 0.072f, 0.033f, 1f));
        renderPontos.sharedMaterial = d.materialPontos;
        renderPontos.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderPontos.receiveShadows = false;

        GameObject cameraObj = new GameObject("CameraExclusivaDado" + (indice + 1));
        cameraObj.transform.SetParent(d.objeto.transform, false);
        cameraObj.transform.localPosition = new Vector3(2.6f, 2.2f, -5.5f);
        cameraObj.transform.LookAt(d.objeto.transform.position);
        d.camera = cameraObj.AddComponent<Camera>();
        d.camera.clearFlags = CameraClearFlags.SolidColor;
        d.camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
        d.camera.cullingMask = 1 << camadaExclusiva;
        d.camera.orthographic = true;
        d.camera.orthographicSize = 0.98f;
        d.camera.nearClipPlane = 0.1f;
        d.camera.farClipPlane = 20f;
        d.camera.allowHDR = false;
        d.camera.allowMSAA = true;
        d.camera.depth = -100f;
        d.camera.useOcclusionCulling = false;

        int lado = Mathf.Clamp(resolucao, 128, 512);
        d.textura = new RenderTexture(lado, lado, 16, RenderTextureFormat.ARGB32);
        d.textura.antiAliasing = 4;
        d.textura.filterMode = FilterMode.Bilinear;
        d.textura.name = "TexturaDado3D_" + (indice + 1);
        d.textura.Create();
        d.camera.targetTexture = d.textura;

        GameObject imagemGO = new GameObject("Dado3D_Imagem_" + (indice + 1), typeof(RectTransform), typeof(RawImage));
        imagemGO.transform.SetParent(imagem2D.transform, false);
        imagemGO.transform.SetAsLastSibling();
        d.imagemUI = imagemGO.GetComponent<RawImage>();
        d.imagemUI.texture = d.textura;
        d.imagemUI.color = Color.white;
        d.imagemUI.raycastTarget = false;
        RectTransform rt = imagemGO.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(tamanhoNaTela, tamanhoNaTela);

        return d;
    }

    private static void DefinirCamadaRecursiva(GameObject go, int layer)
    {
        go.layer = layer;
        foreach (Transform filho in go.transform)
            DefinirCamadaRecursiva(filho.gameObject, layer);
    }

    private Material CriarMaterial(Material materialBase, Color cor)
    {
        if (materialBase == null)
            throw new System.InvalidOperationException(
                "Material base nao conectado. Saia do Play e execute: " +
                "Ferramentas > Dado 3D > 4 - Corrigir materiais para build (Etapa 19). " +
                "Depois salve a cena Jogo e gere o build novamente.");

        if (materialBase.shader == null)
            throw new System.InvalidOperationException(
                "O material '" + materialBase.name + "' esta sem shader. " +
                "Recrie-o pelo menu Ferramentas > Dado 3D.");

        if (!materialBase.shader.isSupported)
            throw new System.InvalidOperationException(
                "O shader '" + materialBase.shader.name +
                "' nao e suportado na plataforma atual.");

        Material mat = new Material(materialBase);
        mat.name = materialBase.name + "_Instancia_Jogo";
        if (mat.HasProperty("_Color"))
            mat.SetColor("_Color", cor);
        else if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", cor);
        return mat;
    }

    private static Texture2D GerarTexturaMadeira()
    {
        const int lado = 128;
        Texture2D textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
        textura.name = "MadeiraDado3D_Gerada";
        textura.wrapMode = TextureWrapMode.Repeat;
        textura.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[lado * lado];
        for (int y = 0; y < lado; y++)
        {
            for (int x = 0; x < lado; x++)
            {
                float ruido = Mathf.PerlinNoise(x * 0.045f + 2f, y * 0.12f + 9f);
                float linhas = Mathf.Sin(y * 0.31f + ruido * 3.8f) * 0.065f;
                float t = Mathf.Clamp01(0.68f + ruido * 0.25f + linhas);
                pixels[y * lado + x] = Color.Lerp(
                    new Color(0.69f, 0.39f, 0.15f),
                    new Color(1.0f, 0.80f, 0.43f), t);
            }
        }
        textura.SetPixels(pixels);
        textura.Apply(false, false);
        return textura;
    }

    private static Mesh GerarMalhaCuboArredondado(float raio)
    {
        float k = 0.5f - raio;
        float[] e = { -0.5f, -0.493f, -0.478f, -0.452f, -k,
                       k, 0.452f, 0.478f, 0.493f, 0.5f };
        Vector3[] normais = { Vector3.back, Vector3.forward,
                              Vector3.right, Vector3.left,
                              Vector3.up, Vector3.down };
        Vector3[] eixosU = { Vector3.right, Vector3.left,
                             Vector3.forward, Vector3.back,
                             Vector3.right, Vector3.right };
        Vector3[] eixosV = { Vector3.up, Vector3.up,
                             Vector3.up, Vector3.up,
                             Vector3.forward, Vector3.back };
        List<Vector3> vertices = new List<Vector3>();
        List<Vector3> normal = new List<Vector3>();
        List<Vector2> uv = new List<Vector2>();
        List<int> tri = new List<int>();
        int s = e.Length;
        for (int face = 0; face < 6; face++)
        {
            int inicio = vertices.Count;
            Vector3 n = normais[face];
            Vector3 u = eixosU[face];
            Vector3 v = eixosV[face];
            bool ordemNormal = Vector3.Dot(Vector3.Cross(u, v), n) > 0f;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    Vector3 p = n * 0.5f + u * e[x] + v * e[y];
                    Vector3 centro = new Vector3(Mathf.Clamp(p.x, -k, k),
                                                  Mathf.Clamp(p.y, -k, k),
                                                  Mathf.Clamp(p.z, -k, k));
                    Vector3 delta = p - centro;
                    Vector3 no = delta.normalized;
                    vertices.Add(centro + no * raio);
                    normal.Add(no);
                    uv.Add(new Vector2(e[x] + 0.5f, e[y] + 0.5f));
                }
            }
            for (int y = 0; y < s - 1; y++)
            {
                for (int x = 0; x < s - 1; x++)
                {
                    int a = inicio + y * s + x;
                    int b = a + 1;
                    int c = a + s;
                    int d = c + 1;
                    if (ordemNormal)
                    {
                        tri.Add(a); tri.Add(b); tri.Add(c);
                        tri.Add(b); tri.Add(d); tri.Add(c);
                    }
                    else
                    {
                        tri.Add(a); tri.Add(c); tri.Add(b);
                        tri.Add(b); tri.Add(c); tri.Add(d);
                    }
                }
            }
        }
        Mesh m = new Mesh();
        m.name = "DadoCuboBevel_ETAPA19";
        m.SetVertices(vertices);
        m.SetNormals(normal);
        m.SetUVs(0, uv);
        m.SetTriangles(tri, 0);
        m.RecalculateBounds();
        return m;
    }

    private static Mesh GerarMalhaPontos()
    {
        Vector3[] normais = { Vector3.back, Vector3.right, Vector3.up,
                              Vector3.down, Vector3.left, Vector3.forward };
        Vector3[] eixosU = { Vector3.right, Vector3.forward, Vector3.right,
                             Vector3.right, Vector3.back, Vector3.left };
        Vector3[] eixosV = { Vector3.up, Vector3.up, Vector3.forward,
                             Vector3.back, Vector3.up, Vector3.up };
        List<Vector3> vertices = new List<Vector3>();
        List<Vector3> normal = new List<Vector3>();
        List<int> triangulos = new List<int>();
        float a = 0.255f;
        for (int face = 0; face < 6; face++)
        {
            int valor = face + 1;
            List<Vector2> posicoes = new List<Vector2>();
            if (valor % 2 == 1) posicoes.Add(Vector2.zero);
            if (valor >= 2) { posicoes.Add(new Vector2(-a, -a)); posicoes.Add(new Vector2(a, a)); }
            if (valor >= 4) { posicoes.Add(new Vector2(-a, a)); posicoes.Add(new Vector2(a, -a)); }
            if (valor == 6) { posicoes.Add(new Vector2(-a, 0f)); posicoes.Add(new Vector2(a, 0f)); }
            foreach (Vector2 p in posicoes)
            {
                Vector3 n = normais[face];
                Vector3 u = eixosU[face];
                Vector3 v = eixosV[face];
                Vector3 centro = n * 0.5018f + u * p.x + v * p.y;
                int indice = vertices.Count;
                vertices.Add(centro);
                normal.Add(n);
                const int segmentos = 18;
                for (int i = 0; i <= segmentos; i++)
                {
                    float angulo = 2f * Mathf.PI * i / segmentos;
                    vertices.Add(centro + (u * Mathf.Cos(angulo) + v * Mathf.Sin(angulo)) * 0.081f);
                    normal.Add(n);
                }
                bool frente = Vector3.Dot(Vector3.Cross(u, v), n) > 0f;
                for (int i = 0; i < segmentos; i++)
                {
                    triangulos.Add(indice);
                    if (frente) { triangulos.Add(indice + i + 1); triangulos.Add(indice + i + 2); }
                    else { triangulos.Add(indice + i + 2); triangulos.Add(indice + i + 1); }
                }
            }
        }
        Mesh m = new Mesh();
        m.name = "Pontos21Dado_ETAPA19";
        m.SetVertices(vertices);
        m.SetNormals(normal);
        m.SetTriangles(triangulos, 0);
        m.RecalculateBounds();
        return m;
    }

    private static Vector3 NormalDoValor(int valor)
    {
        switch (valor)
        {
            case 1: return Vector3.back;
            case 2: return Vector3.right;
            case 3: return Vector3.up;
            case 4: return Vector3.down;
            case 5: return Vector3.left;
            default: return Vector3.forward;
        }
    }

    private Quaternion RotacaoParaMostrar(int indice, int valor)
    {
        Quaternion alinhar = Quaternion.FromToRotation(NormalDoValor(valor), Vector3.back);
        return dados[indice].camera.transform.rotation *
               Quaternion.Euler(18f, -19f, 4f) * alinhar;
    }

    public void ExibirFaces(int primeiro, int segundo)
    {
        if (!pronto || dados[0] == null) return;
        bool dois = segundo >= 1 && segundo <= 6;
        OrganizarImagens(dois);
        dados[0].corpo.rotation = RotacaoParaMostrar(0, Mathf.Clamp(primeiro, 1, 6));
        if (dois)
            dados[1].corpo.rotation = RotacaoParaMostrar(1, segundo);
    }

    private void OrganizarImagens(bool dois)
    {
        if (dados[0] == null) return;
        float tamanho = tamanhoNaTela;
        RectTransform rt1 = dados[0].imagemUI.rectTransform;
        rt1.sizeDelta = new Vector2(tamanho, tamanho);
        rt1.anchoredPosition = dois ? new Vector2(-tamanho * 0.43f, 0f) : Vector2.zero;
        if (dados[1] != null)
        {
            dados[1].imagemUI.gameObject.SetActive(dois);
            dados[1].camera.enabled = dois;
            RectTransform rt2 = dados[1].imagemUI.rectTransform;
            rt2.sizeDelta = new Vector2(tamanho, tamanho);
            rt2.anchoredPosition = new Vector2(tamanho * 0.43f, 0f);
        }
    }

    public IEnumerator AnimarRolagem(int primeiro, int segundo, float duracao)
    {
        if (!EstaPronto()) yield break;
        if (animando) yield break;
        animando = true;
        bool dois = segundo >= 1 && segundo <= 6;
        OrganizarImagens(dois);
        duracao = Mathf.Max(0.12f, duracao);
        Quaternion[] inicio = { dados[0].corpo.rotation, dados[1].corpo.rotation };
        Quaternion[] fim = { RotacaoParaMostrar(0, primeiro), RotacaoParaMostrar(1, dois ? segundo : 1) };
        float decorrido = 0f;
        while (decorrido < duracao)
        {
            decorrido += rodarDuranteAPausa ? Time.unscaledDeltaTime : Time.deltaTime;
            float p = Mathf.Clamp01(decorrido / duracao);
            float desacelerar = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.63f, 1f, p));
            for (int i = 0; i < (dois ? 2 : 1); i++)
            {
                DadoRender d = dados[i];
                float defasagem = i == 0 ? 0f : 0.21f;
                Quaternion girando = Quaternion.Euler(1040f * p + 37f * defasagem,
                    890f * p + 41f * defasagem, 750f * p) * inicio[i];
                d.corpo.rotation = Quaternion.Slerp(girando, fim[i], desacelerar);
                float salto = Mathf.Abs(Mathf.Sin(p * Mathf.PI * 2.8f + defasagem)) *
                              alturaDoSalto * (1f - p);
                d.corpo.localPosition = new Vector3(0f, salto, 0f);
            }
            yield return null;
        }
        for (int i = 0; i < (dois ? 2 : 1); i++)
        {
            dados[i].corpo.rotation = fim[i];
            dados[i].corpo.localPosition = Vector3.zero;
        }
        animando = false;
    }

    private void OnDestroy()
    {
        LiberarRecursos();
    }

    private void LiberarRecursos()
    {
        if (imagemOcultada && imagem2D != null)
        {
            imagem2D.color = corAnterior;
            imagemOcultada = false;
        }
        for (int i = 0; i < dados.Length; i++)
        {
            DadoRender d = dados[i];
            if (d == null) continue;
            if (d.camera != null) d.camera.targetTexture = null;
            if (d.textura != null) { d.textura.Release(); Destroy(d.textura); }
            if (d.corpoMesh != null) Destroy(d.corpoMesh);
            if (d.pontosMesh != null) Destroy(d.pontosMesh);
            if (d.materialCorpo != null) Destroy(d.materialCorpo);
            if (d.materialPontos != null) Destroy(d.materialPontos);
            if (d.texturaMadeira != null) Destroy(d.texturaMadeira);
            dados[i] = null;
        }
        if (cenaPrivada != null) Destroy(cenaPrivada);
        pronto = false;
    }
}
