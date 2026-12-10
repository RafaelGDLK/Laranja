using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ferramenta de editor (não vai pra build): monta o visual do MenuDoJogo
// conforme o mockup. Menu: Laranja > Montar Menu Principal.
// Pode rodar de novo quantas vezes quiser; tudo entra no Undo (Ctrl+Z).
// Não mexe nos On Click dos botões que já existiam, só no visual/posição.
// Créditos: cria o botão (canto inferior direito) e o PainelCreditos, ligados como o
// Config/PainelOpcoes (GameObject.SetActive no On Click, sem script novo).
public static class MontarMenu
{
    const string CaminhoCena = "Assets/Scenes/MenuDoJogo.unity";
    const string CaminhoArte = "Assets/Arte/Laranja_Menu.jpg";
    const string GuidFonte = "5f7e1d399d003a04594a933921705909"; // Bangers-Regular SDF (a mesma já usada)
    const string CaminhoMaterialTitulo = "Assets/Fontes/Bangers-Regular SDF Titulo.mat";

    const string TextoTitulo = "Lar & Anja";

    const string TituloCreditos = "SenacGameJam_8aEdicao";
    static readonly string[,] Creditos =
    {
        { "Fred", "Músicas, efeitos sonoros e level design" },
        { "Luan", "Telas e background" },
        { "Rafael", "Programação" },
        { "Samuel", "Level design, pixel art e tech art" },
    };

    // Resolução de referência = proporção da arte (16:9).
    static readonly Vector2 Referencia = new Vector2(1920, 1080);

    // Cores tiradas da arte.
    static readonly Color Marrom = Hex(0x3A1D0A);        // borda da cesta
    static readonly Color Laranja = Hex(0xF7931E);
    static readonly Color LaranjaEscuro = Hex(0xC8640F);
    static readonly Color Branco = Color.white;
    static readonly Color FundoPainel = new Color(0.05f, 0.09f, 0.15f, 0.85f);

    [MenuItem("Laranja/Montar Menu Principal")]
    public static void Montar()
    {
        Scene cena = SceneManager.GetSceneByPath(CaminhoCena);
        if (!cena.isLoaded)
            cena = EditorSceneManager.OpenScene(CaminhoCena, OpenSceneMode.Additive);

        GameObject canvasGO = cena.GetRootGameObjects().FirstOrDefault(g => g.name == "Canvas");
        if (canvasGO == null) { Erro("não achei o objeto 'Canvas' na cena MenuDoJogo."); return; }
        Transform canvas = canvasGO.transform;

        TMP_FontAsset fonte = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(GuidFonte));
        if (fonte == null) { Erro("não achei a fonte Bangers-Regular SDF."); return; }

        Sprite arte = CarregarArte();
        if (arte == null) { Erro("não achei o sprite de " + CaminhoArte); return; }

        Undo.SetCurrentGroupName("Montar Menu Principal");
        int grupo = Undo.GetCurrentGroup();

        // ---------- Canvas: escala com a tela ----------
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        Undo.RecordObject(scaler, "Canvas Scaler");
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = Referencia;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        // ---------- Fundo (arte limpa) ----------
        GameObject fundo = AcharOuCriar(canvas, "Fundo", typeof(Image), typeof(AspectRatioFitter));
        Undo.SetSiblingIndex(fundo.transform, 0, "Ordem"); // atrás de tudo
        Posicionar(fundo, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Referencia);
        Image imgFundo = fundo.GetComponent<Image>();
        Undo.RecordObject(imgFundo, "Fundo");
        imgFundo.sprite = arte;
        imgFundo.color = Branco;
        imgFundo.raycastTarget = false;
        AspectRatioFitter fitter = fundo.GetComponent<AspectRatioFitter>();
        Undo.RecordObject(fitter, "Fundo");
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; // cobre a tela sem distorcer
        fitter.aspectRatio = arte.rect.width / arte.rect.height;

        // Posições medidas no mockup do Rafa (o mockup é a própria arte em escala;
        // as estrelas batem), convertidas para 1920x1080.

        // ---------- Título: topo, no céu entre as estrelas ----------
        // "Lar & Anja" é mais largo que o placeholder do mockup: centro levemente à direita
        // (x +30) e fonte 230 para não cobrir as estrelas da arte em (477,244) e (1469,313).
        GameObject titulo = AcharOuCriar(canvas, "Titulo", typeof(TextMeshProUGUI));
        Undo.SetSiblingIndex(titulo.transform, 1, "Ordem");
        Posicionar(titulo, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(30, -165), new Vector2(1000, 260));
        Texto(titulo, TextoTitulo, fonte, 230, Laranja, TextAlignmentOptions.Center);
        TextMeshProUGUI tmpTitulo = titulo.GetComponent<TextMeshProUGUI>();
        tmpTitulo.fontSharedMaterial = MaterialTitulo(fonte);

        // ---------- Botões: coluna na borda esquerda (Jogar / Config / Sair) ----------
        // Centros no mockup: y ≈ 530, 710, 890 (de cima). "Config" fica com a estrela
        // da esquerda da arte logo à direita, como no desenho.
        Vector2 esq = new Vector2(0f, 0.5f);
        Vector2 tamBotao = new Vector2(320, 140);
        BotaoMenu(canvas, "Jogar", "Jogar", fonte, esq, new Vector2(30, 10), tamBotao);
        BotaoMenu(canvas, "Opcoes", "Config", fonte, esq, new Vector2(30, -170), tamBotao);
        BotaoMenu(canvas, "SairDoJogo", "Sair", fonte, esq, new Vector2(30, -350), tamBotao);

        // ---------- Painel de Opções (por cima de tudo) ----------
        Transform painel = canvas.Find("PainelOpcoes");
        if (painel != null)
        {
            Undo.SetSiblingIndex(painel, canvas.childCount - 1, "Ordem"); // por cima de tudo
            MontarPainelOpcoes(painel, fonte);
        }
        else Debug.LogWarning("MontarMenu: 'PainelOpcoes' não encontrado; painel não foi ajustado.");

        // ---------- Créditos: botão no canto inferior direito + painel ----------
        MontarCreditos(canvas, fonte);

        Undo.CollapseUndoOperations(grupo);
        EditorSceneManager.MarkSceneDirty(cena);
        Debug.Log("MontarMenu: menu montado. Salve a cena MenuDoJogo (Ctrl+S).");
    }

    // ===================================================================

    static void MontarPainelOpcoes(Transform painel, TMP_FontAsset fonte)
    {
        Image img = painel.GetComponent<Image>();
        if (img != null)
        {
            Undo.RecordObject(img, "Painel");
            img.color = FundoPainel; // escurece, mas ainda mostra a arte atrás
        }

        Transform tituloOp = painel.Cast<Transform>().FirstOrDefault(t => t.GetComponent<TextMeshProUGUI>() != null && t.GetComponent<Button>() == null);
        if (tituloOp != null)
        {
            Posicionar(tituloOp.gameObject, Centro, Centro, Centro, new Vector2(0, 250), new Vector2(900, 160));
            Texto(tituloOp.gameObject, null, fonte, 120, Laranja, TextAlignmentOptions.Center);
            tituloOp.GetComponent<TextMeshProUGUI>().fontSharedMaterial = MaterialTitulo(fonte);

            // "Volume" é filho do título: posição relativa a ele (fica em y = 90 na tela).
            Transform vol = tituloOp.Find("Volume Texto");
            if (vol != null)
            {
                Posicionar(vol.gameObject, Centro, Centro, Centro, new Vector2(0, -160), new Vector2(500, 90));
                Texto(vol.gameObject, null, fonte, 64, Branco, TextAlignmentOptions.Center);
            }
        }

        Transform slider = painel.Find("Slider");
        if (slider != null)
        {
            Posicionar(slider.gameObject, Centro, Centro, Centro, new Vector2(0, 0), new Vector2(700, 40));

            Transform area = slider.Find("Handle Slide Area");
            if (area != null) TamanhoDelta(area, new Vector2(-40, 0));
            Transform handle = slider.Find("Handle Slide Area/Handle");
            if (handle != null)
            {
                TamanhoDelta(handle, new Vector2(40, 16)); // um pouco maior que a barra
                Cor(handle, Branco);
            }
            Transform fill = slider.Find("Fill Area/Fill");
            if (fill != null) Cor(fill, Laranja);
        }

        Transform voltar = painel.Find("Voltar");
        if (voltar != null)
        {
            Posicionar(voltar.gameObject, Centro, Centro, Centro, new Vector2(0, -220), new Vector2(320, 110));
            EstilizarBotao(voltar.gameObject, null, fonte, 80, TextAlignmentOptions.Center, Branco);
        }
    }

    static void MontarCreditos(Transform canvas, TMP_FontAsset fonte)
    {
        // Painel no mesmo estilo do de Opções: fundo escuro translúcido por cima da arte.
        GameObject painel = AcharOuCriar(canvas, "PainelCreditos", typeof(Image));
        RectTransform rtPainel = (RectTransform)painel.transform;
        Undo.RecordObject(rtPainel, "Painel");
        rtPainel.anchorMin = Vector2.zero;
        rtPainel.anchorMax = Vector2.one;
        rtPainel.offsetMin = Vector2.zero;
        rtPainel.offsetMax = Vector2.zero;
        rtPainel.localScale = Vector3.one;
        Image fundo = painel.GetComponent<Image>();
        Undo.RecordObject(fundo, "Painel");
        fundo.color = FundoPainel;
        fundo.raycastTarget = true; // bloqueia clique nos botões do menu atrás

        GameObject titulo = AcharOuCriar(painel.transform, "Titulo", typeof(TextMeshProUGUI));
        Posicionar(titulo, Centro, Centro, Centro, new Vector2(0, 210), new Vector2(1600, 180)); // abaixo do título do menu, que aparece esmaecido atrás
        Texto(titulo, TituloCreditos, fonte, 120, Laranja, TextAlignmentOptions.Center);
        titulo.GetComponent<TextMeshProUGUI>().fontSharedMaterial = MaterialTitulo(fonte);

        // Nome em laranja + função em branco, uma pessoa por linha.
        string corNome = ColorUtility.ToHtmlStringRGB(Laranja);
        var linhas = new System.Text.StringBuilder();
        for (int i = 0; i < Creditos.GetLength(0); i++)
        {
            if (i > 0) linhas.Append('\n');
            linhas.Append("<color=#").Append(corNome).Append('>').Append(Creditos[i, 0]).Append(":</color> ").Append(Creditos[i, 1]);
        }
        GameObject lista = AcharOuCriar(painel.transform, "Lista", typeof(TextMeshProUGUI));
        Posicionar(lista, Centro, Centro, Centro, new Vector2(0, -75), new Vector2(1500, 400));
        Texto(lista, linhas.ToString(), fonte, 64, Branco, TextAlignmentOptions.Center);
        TextMeshProUGUI tmpLista = lista.GetComponent<TextMeshProUGUI>();
        Undo.RecordObject(tmpLista, "Texto");
        tmpLista.lineSpacing = 25;

        GameObject voltar = BotaoTexto(painel.transform, "VoltarMenu");
        Posicionar(voltar, Centro, Centro, Centro, new Vector2(0, -380), new Vector2(560, 110));
        EstilizarBotao(voltar, "Voltar ao Menu", fonte, 80, TextAlignmentOptions.Center, Branco);
        LigarSetActive(voltar.GetComponent<Button>(), painel, false);

        GameObject abrir = BotaoTexto(canvas, "Creditos");
        Vector2 cantoInfDir = new Vector2(1f, 0f);
        Posicionar(abrir, cantoInfDir, cantoInfDir, cantoInfDir, new Vector2(-50, 30), new Vector2(380, 120));
        EstilizarBotao(abrir, "Créditos", fonte, 90, TextAlignmentOptions.Right, Marrom);
        LigarSetActive(abrir.GetComponent<Button>(), painel, true);

        Undo.SetSiblingIndex(painel.transform, canvas.childCount - 1, "Ordem"); // por cima de tudo, inclusive do botão

        if (painel.activeSelf) Undo.RecordObject(painel, "Painel");
        painel.SetActive(false); // começa fechado, como o PainelOpcoes
    }

    // Botão só de texto (Image invisível + Button + filho TMP), o mesmo formato dos outros do menu.
    static GameObject BotaoTexto(Transform pai, string nome)
    {
        GameObject b = AcharOuCriar(pai, nome, typeof(Image), typeof(Button));
        if (b.GetComponentInChildren<TextMeshProUGUI>(true) == null)
            AcharOuCriar(b.transform, "Text (TMP)", typeof(TextMeshProUGUI));
        return b;
    }

    // On Click = alvo.SetActive(valor). Refaz a ligação a cada execução (idempotente).
    static void LigarSetActive(Button botao, GameObject alvo, bool valor)
    {
        Undo.RecordObject(botao, "On Click");
        for (int i = botao.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(botao.onClick, i);
        UnityEventTools.AddBoolPersistentListener(botao.onClick, new UnityAction<bool>(alvo.SetActive), valor);
        EditorUtility.SetDirty(botao);
    }

    static void BotaoMenu(Transform canvas, string nome, string texto, TMP_FontAsset fonte, Vector2 ancora, Vector2 pos, Vector2 tam)
    {
        Transform b = canvas.Find(nome);
        if (b == null) { Debug.LogWarning("MontarMenu: botão '" + nome + "' não encontrado."); return; }
        Posicionar(b.gameObject, ancora, ancora, new Vector2(0f, 0.5f), pos, tam);
        EstilizarBotao(b.gameObject, texto, fonte, 116, TextAlignmentOptions.Left, Marrom);
    }

    // Botão só de texto: fundo invisível (mas clicável) e o texto muda de cor no hover.
    static void EstilizarBotao(GameObject b, string texto, TMP_FontAsset fonte, float tamanho, TextAlignmentOptions alinhamento, Color normal)
    {
        TextMeshProUGUI tmp = b.GetComponentInChildren<TextMeshProUGUI>(true);
        if (tmp == null) return;

        Texto(tmp.gameObject, texto, fonte, tamanho, Branco, alinhamento); // branco: a cor vem do Color Tint
        Undo.RecordObject(tmp, "Texto");
        tmp.raycastTarget = false;
        tmp.fontSharedMaterial = fonte.material;

        RectTransform rtTexto = tmp.rectTransform;
        Undo.RecordObject(rtTexto, "Texto");
        rtTexto.anchorMin = Vector2.zero;
        rtTexto.anchorMax = Vector2.one;
        rtTexto.offsetMin = Vector2.zero;
        rtTexto.offsetMax = Vector2.zero;

        Image img = b.GetComponent<Image>();
        if (img != null)
        {
            Undo.RecordObject(img, "Botao");
            img.color = new Color(1, 1, 1, 0); // invisível, continua recebendo clique
            img.raycastTarget = true;
        }

        Button botao = b.GetComponent<Button>();
        Undo.RecordObject(botao, "Botao");
        botao.transition = Selectable.Transition.ColorTint;
        botao.targetGraphic = tmp;
        ColorBlock cores = botao.colors;
        cores.normalColor = normal;
        cores.highlightedColor = Laranja;
        cores.pressedColor = LaranjaEscuro;
        cores.selectedColor = normal; // não fica laranja "preso" depois do clique
        cores.disabledColor = new Color(normal.r, normal.g, normal.b, 0.4f);
        cores.colorMultiplier = 1f;
        cores.fadeDuration = 0.08f;
        botao.colors = cores;
    }

    // ---------- utilidades ----------

    static readonly Vector2 Centro = new Vector2(0.5f, 0.5f);

    static GameObject AcharOuCriar(Transform pai, string nome, params System.Type[] componentes)
    {
        Transform existente = pai.Find(nome);
        if (existente != null)
        {
            foreach (System.Type t in componentes)
                if (existente.GetComponent(t) == null) Undo.AddComponent(existente.gameObject, t);
            return existente.gameObject;
        }

        GameObject go = new GameObject(nome, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(go, "Criar " + nome);
        go.layer = pai.gameObject.layer;
        go.transform.SetParent(pai, false);
        foreach (System.Type t in componentes) go.AddComponent(t);
        return go;
    }

    static void Posicionar(GameObject go, Vector2 aMin, Vector2 aMax, Vector2 pivo, Vector2 pos, Vector2 tam)
    {
        RectTransform rt = (RectTransform)go.transform;
        Undo.RecordObject(rt, "Posicionar");
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.pivot = pivo;
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
    }

    static void TamanhoDelta(Transform t, Vector2 delta)
    {
        RectTransform rt = (RectTransform)t;
        Undo.RecordObject(rt, "Tamanho");
        rt.sizeDelta = delta;
    }

    static void Cor(Transform t, Color c)
    {
        Image img = t.GetComponent<Image>();
        if (img == null) return;
        Undo.RecordObject(img, "Cor");
        img.color = c;
    }

    // texto == null mantém o texto atual.
    static void Texto(GameObject go, string texto, TMP_FontAsset fonte, float tamanho, Color cor, TextAlignmentOptions alinhamento)
    {
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        Undo.RecordObject(tmp, "Texto");
        if (texto != null) tmp.text = texto;
        tmp.font = fonte;
        tmp.enableAutoSizing = false;
        tmp.fontSize = tamanho;
        tmp.fontStyle = FontStyles.Normal;
        tmp.color = cor;
        tmp.alignment = alinhamento;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.raycastTarget = false;
        tmp.margin = Vector4.zero;
    }

    // Material do título: contorno marrom + sombra (preset da fonte, aparece no dropdown do TMP).
    static Material MaterialTitulo(TMP_FontAsset fonte)
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(CaminhoMaterialTitulo);
        if (mat == null)
        {
            mat = new Material(fonte.material);
            AssetDatabase.CreateAsset(mat, CaminhoMaterialTitulo);
        }
        mat.shader = fonte.material.shader;
        mat.SetTexture("_MainTex", fonte.material.GetTexture("_MainTex"));

        mat.EnableKeyword("OUTLINE_ON");
        mat.SetColor("_OutlineColor", Marrom);
        mat.SetFloat("_OutlineWidth", 0.22f);
        mat.SetFloat("_FaceDilate", 0.15f);

        mat.EnableKeyword("UNDERLAY_ON");
        mat.SetColor("_UnderlayColor", new Color(0, 0, 0, 0.45f));
        mat.SetFloat("_UnderlayOffsetX", 0.6f);
        mat.SetFloat("_UnderlayOffsetY", -0.6f);
        mat.SetFloat("_UnderlayDilate", 0.2f);
        mat.SetFloat("_UnderlaySoftness", 0.25f);

        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssetIfDirty(mat);
        return mat;
    }

    // Arte em 3840x2160: sobe o Max Size pra 4096 (antes 2048 = borrada em telas grandes).
    static Sprite CarregarArte()
    {
        TextureImporter imp = AssetImporter.GetAtPath(CaminhoArte) as TextureImporter;
        if (imp != null && imp.maxTextureSize < 4096)
        {
            imp.maxTextureSize = 4096;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAllAssetsAtPath(CaminhoArte).OfType<Sprite>().FirstOrDefault();
    }

    static Color Hex(int rgb)
    {
        return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
    }

    static void Erro(string msg)
    {
        EditorUtility.DisplayDialog("Montar Menu", "Erro: " + msg, "OK");
    }
}
