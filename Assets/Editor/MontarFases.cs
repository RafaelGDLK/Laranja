using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ferramenta de editor (não vai pra build). Menu: Laranja > Montar Fases (1-4).
//
// Monta as 4 fases a partir das imagens de referência (posições medidas em pixels
// em cada imagem e convertidas para o mundo: câmera ortográfica tamanho 6 → 21,33 x 12 unidades).
// Também cria/atualiza os prefabs usados, a Build Settings e o tutorial da Fase 1.
//
// Pode rodar de novo: apaga o que ela mesma criou (Cenario, Tutorial, Limites, laranjas,
// peças antigas de placeholder) e monta outra vez. Salva as cenas no fim (use o git para voltar).
public static class MontarFases
{
    // ---------------- caminhos ----------------
    const string PastaPrefabs = "Assets/prefabs/";
    const string PrefabBarra = PastaPrefabs + "Barra.prefab";
    const string PrefabCesta = PastaPrefabs + "Cesta.prefab";
    const string PrefabEspremedor = PastaPrefabs + "Espremedor.prefab";
    const string PrefabLaranjaEsq = PastaPrefabs + "MetadeEsquerda.prefab";
    const string PrefabLaranjaDir = PastaPrefabs + "MetadeDireita.prefab";
    const string PrefabSistemaFase = PastaPrefabs + "MenuFases/SistemaFase.prefab";
    static readonly string[] PrefabsAntigos = { PastaPrefabs + "Chao.prefab", PastaPrefabs + "Parede.prefab" };

    const string TexPlataforma = "Assets/Arte/Sprites/Plataforma.png";
    const string SpriteBarra = "Assets/Arte/Sprites/Barra.asset";
    const string TexEspremedor = "Assets/Arte/Sprites/Espremedor.png";
    const string TexCesta = "Assets/Arte/Sprites/Cesta.png";
    const string MaterialSemAtrito = "Assets/Materiais/SemAtrito.physicsMaterial2D";

    const string GuidFonte = "5f7e1d399d003a04594a933921705909"; // Bangers-Regular SDF
    const string FonteReserva = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset"; // setas ← → ↑
    const string MaterialDica = "Assets/Fontes/Bangers-Regular SDF Dica.mat";

    static readonly string[] Fases = { "Fase1", "Fase2", "Fase3", "Fase4" };
    const string CenaRemovida = "Assets/Scenes/Fase5.unity";

    // ---------------- escala da arte ----------------
    // Nas imagens, 1 pixel da arte = 1/30 unidade (barras, cesta e cones batem).
    // Sprites estão em PPU 100 → escala 100/30.
    const float S = 100f / 30f;
    const float EspessuraBarra = 14f / 30f;   // barra desenhada tem 14 px de altura

    // ---------------- física ----------------
    // Pulo 7 → 8,5 (altura 2,5 → 3,68). As imagens têm degraus de 3,1 a 3,3 unidades
    // (Fase 3 e 4), impossíveis com o pulo antigo.
    const float ForcaPulo = 8.5f;

    // Animação da MetadeDireita (feita pela equipe de animação, commit eb47ce7 da branch animações).
    // A ferramenta só liga o que já existe; se os arquivos não estiverem no projeto, não mexe.
    const string ControllerLaranjaDir = "Assets/Arte/Sprites/Laranja2.overrideController";
    const string SpriteInicialLaranjaDir = "Assets/Arte/Sprites/Frame_8 1.asset";
    const float RaioLaranjaDir = 0.68f; // valor do commit da equipe de animação
    // Tempo (s) de cada fase, num lugar só. Fase 1 (tutorial) tem o dobro para ler as dicas.
    static readonly float[] TempoDaFase = { 30f, 15f, 15f, 15f };
    const float TempoPadrao = 15f; // valor do prefab SistemaFase

    // ---------------- cores ----------------
    static readonly Color Marrom = new Color32(0x3A, 0x1D, 0x0A, 0xFF);

    enum Dir { Cima, Baixo, Esquerda, Direita } // para onde o cone aponta

    [MenuItem("Laranja/Montar Fases (1-4)")]
    public static void Montar()
    {
        if (!EditorUtility.DisplayDialog("Montar Fases",
            "Isto vai:\n" +
            "• criar/atualizar os prefabs Barra, Cesta e Espremedor e ajustar as laranjas e o SistemaFase;\n" +
            "• deixar só 4 fases na Build Settings e apagar a Fase5;\n" +
            "• remontar o conteúdo das Fases 1 a 4 e SALVAR essas cenas.\n\n" +
            "Para voltar atrás, use o git. Continuar?", "Montar", "Cancelar"))
            return;
        Executar();
    }

    // Sem janela de confirmação (linha de comando: -executeMethod MontarFases.Executar).
    public static void Executar()
    {
        try
        {
            EditorUtility.DisplayProgressBar("Montar Fases", "Prefabs...", 0.1f);
            Sprite barra = CriarSpriteBarra();
            GameObject pBarra = CriarPrefabBarra(barra);
            GameObject pCesta = CriarPrefabCesta();
            AtualizarPrefabEspremedor();
            AtualizarLaranjas();
            AtualizarSistemaFase();
            TMP_FontAsset fonte = PrepararFonte();

            EditorUtility.DisplayProgressBar("Montar Fases", "Build Settings...", 0.2f);
            AjustarBuildSettings();

            var ctx = new Contexto
            {
                barra = pBarra,
                cesta = pCesta,
                espremedor = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabEspremedor),
                laranjaEsq = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabLaranjaEsq),
                laranjaDir = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabLaranjaDir),
                sistemaFase = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabSistemaFase),
                fonte = fonte,
                materialDica = CriarMaterialDica(fonte),
            };

            // Abre as 4 cenas antes (a Fase1 serve de modelo de luz/fundo para as outras).
            Scene ativaAntes = SceneManager.GetActiveScene();
            var abertas = new List<(Scene cena, bool estavaAberta)>();
            foreach (string f in Fases)
            {
                string caminho = "Assets/Scenes/" + f + ".unity";
                Scene c = SceneManager.GetSceneByPath(caminho);
                bool estava = c.isLoaded;
                if (!estava) c = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Additive);
                abertas.Add((c, estava));
            }

            for (int i = 0; i < abertas.Count; i++)
            {
                EditorUtility.DisplayProgressBar("Montar Fases", Fases[i], 0.3f + 0.15f * i);
                MontarCena(abertas[i].cena, i + 1, ctx);
            }

            foreach (var (c, estava) in abertas)
            {
                EditorSceneManager.SaveScene(c);
            }
            if (ativaAntes.IsValid() && ativaAntes.isLoaded) SceneManager.SetActiveScene(ativaAntes);
            foreach (var (c, estava) in abertas)
                if (!estava) EditorSceneManager.CloseScene(c, true);

            AssetDatabase.SaveAssets();
            Debug.Log("MontarFases: Fases 1-4 montadas e salvas. Build Settings com 4 fases.");
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    class Contexto
    {
        public GameObject barra, cesta, espremedor, laranjaEsq, laranjaDir, sistemaFase;
        public TMP_FontAsset fonte;
        public Material materialDica;
        public GameObject luzModelo, fundoModelo; // copiados da Fase1 para as outras
    }

    // =====================================================================
    //  CENAS
    // =====================================================================

    static void MontarCena(Scene cena, int numero, Contexto ctx)
    {
        SceneManager.SetActiveScene(cena); // objetos novos nascem nesta cena
        LimparCena(cena);
        GarantirLuzEFundo(cena, ctx);
        GameObject sistema = AjustarSistemaDaCena(cena, numero, ctx);

        var m = new Montador(cena, ctx);
        switch (numero)
        {
            case 1: Fase1(m); break;
            case 2: Fase2(m); break;
            case 3: Fase3(m); break;
            case 4: Fase4(m); break;
        }
        m.CriarLimitesDaTela();
        m.LigarCestaNasLaranjas();
        if (numero == 1) Tutorial(m, ctx);

        if (sistema != null) sistema.transform.SetAsLastSibling();
        EditorSceneManager.MarkSceneDirty(cena);
    }

    // ---------------------------------------------------------------------
    // FASE 1 — tutorial (imagem 1: 1308x745, área útil x16-1295, y15-734)
    // ---------------------------------------------------------------------
    static void Fase1(Montador m)
    {
        m.img = new Img(656, 375, 60);

        var chao = m.Barra(16, 707, 1295, 734);
        m.Barra(16, 15, 1295, 42);            // teto
        m.Barra(412, 469, 439, 586);          // poste esquerdo (solto)
        m.Barra(826, 469, 853, 586);          // poste direito (solto)
        m.Barra(264, 613, 381, 640);          // plataforma baixa esquerda
        m.Barra(886, 625, 1003, 652);         // plataforma baixa direita

        // Par de espremedores de costas, acima da cesta.
        // AJUSTE: +0,6 para cima. Com o pulo novo, o pulo normal do chão para a cesta
        // encostava neles (sobrava 0,01). Continua pegando quem pula da plataforma "por cima".
        m.Cone(580, 339, 631, 408, Dir.Esquerda, 0.6f);
        m.Cone(634, 339, 685, 408, Dir.Direita, 0.6f);
        m.conesTutorial.Add(m.Cone(162, 675, 223, 706, Dir.Cima));   // chão, perto da laranja da esquerda
        m.conesTutorial.Add(m.Cone(1032, 675, 1093, 706, Dir.Cima)); // chão, perto da laranja da direita

        // A cesta da imagem flutua 17 px: no jogo ela fica apoiada no chão.
        m.CestaApoiada(635, chao);

        m.Laranjas(83, chao, 1195, chao);
    }

    // ---------------------------------------------------------------------
    // FASE 2 (imagem 2: 892x514, sem moldura; desenhada com laranjas pela metade do tamanho real)
    // ---------------------------------------------------------------------
    static void Fase2(Montador m)
    {
        m.img = new Img(446, 257, 892f / (32f / 1.5f)); // 892 px = 21,33 unidades

        // AJUSTE (postes): na imagem os postes descem até y=266 px, abaixo da borda da cesta:
        // com as laranjas no tamanho real, a cesta ficava fechada. Agora terminam em y = 2,3
        // (borda da cesta + altura da laranja + folga). Os espremedores dos postes sobem junto.
        const float fimPoste = 2.3f;
        m.BarraVertical(360.5f, fimPoste, 6.3f);
        m.BarraVertical(550.5f, fimPoste, 6.3f);
        float baseConePoste = 34f / m.img.ppu, compConePoste = 25f / m.img.ppu; // como na imagem
        m.ConeMundo(m.img.X(347), fimPoste + 0.6f, Dir.Esquerda, baseConePoste, compConePoste); // fora do poste esquerdo
        m.ConeMundo(m.img.X(565), fimPoste + 0.6f, Dir.Direita, baseConePoste, compConePoste);  // fora do poste direito

        // AJUSTE (plataformas de cima): na imagem terminam a 1,6 do poste; o espremedor do poste ocupa
        // 0,6 desse vão e sobrava 1,0 — a laranja real (1,38) não passava. Pontas internas recuadas ~0,75.
        var cimaEsq = m.BarraMundoH(m.img.X(3), -4.7f, m.img.Y(111.5f));
        var cimaDir = m.BarraMundoH(5.15f, m.img.X(889), m.img.Y(111.5f));

        m.Barra(8, 399, 280, 426);            // plataforma baixa esquerda
        m.Barra(622, 399, 888, 426);          // plataforma baixa direita

        // AJUSTE (plataforma central): na imagem ela é só 0,5 mais larga que a cesta de cada lado,
        // e a laranja não cabia em pé ao lado da cesta. Alargada para -3,25..3,69 (cesta no meio).
        var centro = m.BarraMundoH(-3.25f, 3.69f, m.img.Y(342.5f));
        m.CestaApoiadaMundo(0.22f, centro);

        // Fundo: chão do meio + fileiras de espremedores nos dois lados (borda de baixo da tela).
        m.BarraMundoH(m.img.X(277), m.img.X(616), -6f + EspessuraBarra / 2f);
        float baseConeFundo = 34f / m.img.ppu, alturaConeFundo = 25f / m.img.ppu; // 8 por lado, como na imagem
        m.FileiraDeCones(m.img.X(0), m.img.X(274), -6f, baseConeFundo, alturaConeFundo);
        m.FileiraDeCones(m.img.X(620), m.img.X(890), -6f, baseConeFundo, alturaConeFundo);

        m.Laranjas(29.5f, cimaEsq, 865.5f, cimaDir);
    }

    // ---------------------------------------------------------------------
    // FASE 3 (imagem 3: 1302x743, área útil x8-1287, y13-732) — sem ajustes de geometria
    // ---------------------------------------------------------------------
    static void Fase3(Montador m)
    {
        m.img = new Img(648, 373, 60);

        var chao = m.Barra(8, 705, 1287, 732);
        m.Barra(8, 13, 1287, 40);              // teto
        var cimaEsq = m.Barra(8, 187, 553, 214);
        m.Barra(720, 187, 1151, 214);
        m.Barra(118, 507, 549, 534);
        m.Barra(760, 507, 1287, 534);

        m.Cone(332, 155, 393, 186, Dir.Cima);       // em cima das plataformas de cima
        m.Cone(906, 155, 967, 186, Dir.Cima);
        m.Cone(532, 215, 583, 284, Dir.Direita);    // embaixo da ponta das plataformas de cima
        m.Cone(690, 215, 741, 284, Dir.Esquerda);
        m.Cone(186, 475, 247, 506, Dir.Cima);       // em cima das plataformas de baixo
        m.Cone(1012, 475, 1073, 506, Dir.Cima);
        m.Cone(550, 505, 601, 574, Dir.Direita);    // na ponta das plataformas de baixo
        m.Cone(708, 505, 759, 574, Dir.Esquerda);
        m.Cone(154, 673, 215, 704, Dir.Cima);       // chão
        m.Cone(1024, 673, 1085, 704, Dir.Cima);

        m.CestaFlutuante(530, 279, 747, 510);

        m.Laranjas(57, cimaEsq, 1245, chao);
    }

    // ---------------------------------------------------------------------
    // FASE 4 (imagem 4: 1304x741, área útil x10-1289, y7-726)
    // ---------------------------------------------------------------------
    static void Fase4(Montador m)
    {
        m.img = new Img(650, 367, 60);

        var chao = m.Barra(10, 699, 1289, 726);
        m.Barra(10, 7, 1289, 34);              // teto
        m.Barra(240, 35, 267, 584);            // poste A (do teto)
        m.Barra(432, 185, 457, 698);           // poste B (do chão)
        m.Barra(742, 35, 769, 532);            // poste C (do teto)
        m.Barra(868, 185, 895, 698);           // poste D (do chão)

        // AJUSTE (degraus): na imagem têm 0,6 e 0,5 de largura; a metade redonda (1,38)
        // não para em pé neles e rola. Agora 0,9 (preso no poste A) e 1,2 (preso no poste B),
        // medidos para que a laranja suba de um para o outro sem bater a cabeça.
        float yDegrau1 = m.img.Y(358.5f), yDegrau2 = m.img.Y(554.5f);
        m.BarraMundoH(m.img.X(268), m.img.X(268) + 0.9f, yDegrau1);
        m.BarraMundoH(m.img.X(432) - 1.2f, m.img.X(432), yDegrau2);

        var p1 = m.Barra(12, 161, 129, 188);
        m.Barra(1118, 363, 1235, 390);
        m.Barra(942, 551, 1059, 578);

        m.Cone(1242, 289, 1289, 358, Dir.Esquerda); // parede direita
        m.Cone(166, 335, 235, 386, Dir.Cima);       // solto, à esquerda do poste A
        m.Cone(14, 527, 83, 578, Dir.Cima);         // solto, borda esquerda
        m.Cone(896, 461, 925, 518, Dir.Direita);    // lado direito do poste D
        // AJUSTE: o espremedor do chão entre os postes C e D (x802-863) foi removido.
        // A laranja da direita só chega à cesta descendo por esse vão, e ele ocupava o chão inteiro.

        // AJUSTE: na imagem a cesta flutua no meio do ar; a laranja da direita só alcança essa
        // região pelo chão e não tinha como subir até ela. Cesta apoiada no chão (mesmo x).
        m.CestaApoiada(601, chao);

        m.Laranjas(71, p1, 1189, chao);
    }

    // ---------------------------------------------------------------------
    // TUTORIAL (Fase 1): dicas curtas no cenário, uma etapa de cada vez.
    // 1) objetivo fixo no topo; 2) controles em cima de cada laranja (somem quando ela anda);
    // 3) "pule o espremedor" perto do primeiro cone; 4) "agora a outra" com uma metade na cesta.
    // ---------------------------------------------------------------------
    static void Tutorial(Montador m, Contexto ctx)
    {
        GameObject raiz = new GameObject("Tutorial");

        Transform[] laranjas = { m.laranjaEsq.transform, m.laranjaDir.transform };
        const string tecla = "<color=#F7931E>";

        DicaTutorial Dica(string nome, string texto, Vector2 pos, float tamanho, DicaTutorial.Quando quando)
        {
            GameObject go = new GameObject(nome, typeof(RectTransform));
            go.transform.SetParent(raiz.transform, false);
            go.transform.position = pos;
            TextMeshPro tmp = go.AddComponent<TextMeshPro>();
            tmp.font = ctx.fonte;
            tmp.fontSharedMaterial = ctx.materialDica;
            tmp.text = texto;
            tmp.fontSize = tamanho;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.rectTransform.sizeDelta = new Vector2(8f, 2f);
            tmp.sortingOrder = 10;
            DicaTutorial d = go.AddComponent<DicaTutorial>();
            d.quando = quando;
            d.laranjas = laranjas;
            d.cesta = m.cestaCriada;
            return d;
        }

        // 1. Objetivo
        Dica("Objetivo",
            "Levem as duas metades para a cesta!\n<size=70%>Juntas, antes que o suco seque.</size>",
            new Vector2(0f, 3.7f), 7f, DicaTutorial.Quando.Sempre);

        // 2. Controles (um para cada jogador, em cima da própria laranja)
        Vector2 posEsq = m.laranjaEsq.transform.position, posDir = m.laranjaDir.transform.position;
        DicaTutorial ctrlEsq = Dica("Controles Esquerda",
            tecla + "A  D</color> andar\n" + tecla + "W</color> pular",
            new Vector2(-8.9f, -2.7f), 5f, DicaTutorial.Quando.LaranjaPerto);
        ctrlEsq.centro = posEsq; ctrlEsq.raio = 1.2f; ctrlEsq.someDepoisDeSair = true;

        DicaTutorial ctrlDir = Dica("Controles Direita",
            tecla + "←  →</color> andar\n" + tecla + "↑</color> pular",
            new Vector2(8.6f, -2.7f), 5f, DicaTutorial.Quando.LaranjaPerto);
        ctrlDir.centro = posDir; ctrlDir.raio = 1.2f; ctrlDir.someDepoisDeSair = true;

        // 3. Espremedor (aparece depois que o jogador daquele lado começou a andar)
        foreach (var (cone, ctrl, nome) in new[] { (m.conesTutorial[0], ctrlEsq, "Pule Esquerda"), (m.conesTutorial[1], ctrlDir, "Pule Direita") })
        {
            DicaTutorial pule = Dica(nome, "Pule o espremedor!", new Vector2(cone.x, -1.9f), 5f, DicaTutorial.Quando.LaranjaPerto);
            pule.centro = cone; pule.raio = 2.6f; pule.depoisDe = ctrl;
        }

        // 4. Regra do "juntas"
        Dica("Agora a outra", "Agora a outra metade!",
            new Vector2(m.cestaCriada.transform.position.x, -0.9f), 5f, DicaTutorial.Quando.UmaLaranjaNaCesta);
    }

    // =====================================================================
    //  MONTADOR (coloca as peças na cena)
    // =====================================================================

    // Converte pixels da imagem de referência para unidades do mundo.
    struct Img
    {
        public float cx, cy, ppu;
        public Img(float cx, float cy, float ppu) { this.cx = cx; this.cy = cy; this.ppu = ppu; }
        public float X(float px) => (px - cx) / ppu;
        public float Y(float py) => (cy - py) / ppu;
        // bbox inclusivo em pixels → retângulo no mundo
        public Rect R(float x0, float y0, float x1, float y1) =>
            Rect.MinMaxRect(X(x0), Y(y1 + 1), X(x1 + 1), Y(y0));
    }

    class Montador
    {
        public Img img;
        public readonly Scene cena;
        readonly Contexto ctx;
        readonly Transform raiz;
        public GameObject laranjaEsq, laranjaDir;
        public Cesta cestaCriada;
        public readonly List<Vector2> conesTutorial = new List<Vector2>(); // base dos cones das dicas

        public Montador(Scene cena, Contexto ctx)
        {
            this.cena = cena;
            this.ctx = ctx;
            GameObject r = new GameObject("Cenario"); // nasce na cena ativa = esta fase
            raiz = r.transform;
        }

        GameObject Instanciar(GameObject prefab)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, cena);
            go.transform.SetParent(raiz, false);
            return go;
        }

        // ---- barras ----
        public Rect Barra(float x0, float y0, float x1, float y1)
        {
            Rect r = img.R(x0, y0, x1, y1);
            return r.width >= r.height ? BarraMundoH(r.xMin, r.xMax, r.center.y) : BarraMundoV(r.center.x, r.yMin, r.yMax);
        }

        public Rect BarraVertical(float pxCentro, float yMin, float yMax) => BarraMundoV(img.X(pxCentro), yMin, yMax);

        public Rect BarraMundoH(float xMin, float xMax, float yCentro)
        {
            ColocarBarra(new Vector2((xMin + xMax) / 2f, yCentro), xMax - xMin, 0f);
            return Rect.MinMaxRect(xMin, yCentro - EspessuraBarra / 2f, xMax, yCentro + EspessuraBarra / 2f);
        }

        Rect BarraMundoV(float xCentro, float yMin, float yMax)
        {
            ColocarBarra(new Vector2(xCentro, (yMin + yMax) / 2f), yMax - yMin, 90f);
            return Rect.MinMaxRect(xCentro - EspessuraBarra / 2f, yMin, xCentro + EspessuraBarra / 2f, yMax);
        }

        void ColocarBarra(Vector2 centro, float comprimento, float rotacao)
        {
            GameObject b = Instanciar(ctx.barra);
            b.transform.position = centro;
            b.transform.rotation = Quaternion.Euler(0, 0, rotacao);
            float local = comprimento / S;
            b.GetComponent<SpriteRenderer>().size = new Vector2(local, 0.16f);
            b.GetComponent<BoxCollider2D>().size = new Vector2(local, EspessuraBarra / S);
        }

        // ---- espremedores ----
        // Encosta a BASE do cone na posição medida (chão, parede ou ponta de plataforma).
        public Vector2 Cone(float x0, float y0, float x1, float y1, Dir dir, float subir = 0f)
        {
            Rect r = img.R(x0, y0, x1, y1);
            Vector2 baseCone;
            switch (dir)
            {
                case Dir.Cima: baseCone = new Vector2(r.center.x, r.yMin); break;
                case Dir.Baixo: baseCone = new Vector2(r.center.x, r.yMax); break;
                case Dir.Esquerda: baseCone = new Vector2(r.xMax, r.center.y); break;
                default: baseCone = new Vector2(r.xMin, r.center.y); break;
            }
            baseCone.y += subir;
            bool emPe = dir == Dir.Cima || dir == Dir.Baixo;
            // Tamanho do cone como desenhado na imagem (os de pé são achatados no desenho).
            ConeMundo(baseCone.x, baseCone.y, dir, emPe ? r.width : r.height, emPe ? r.height : r.width);
            return baseCone;
        }

        // largura = tamanho da base; comprimento = da base até a ponta (unidades do mundo).
        public void ConeMundo(float xBase, float yBase, Dir dir, float largura, float comprimento)
        {
            float ang = dir == Dir.Cima ? 0f : dir == Dir.Esquerda ? 90f : dir == Dir.Baixo ? 180f : -90f;
            Quaternion rot = Quaternion.Euler(0, 0, ang);
            // No sprite o cone desenhado tem 0,35 x 0,30 (PPU 100) e a base fica 0,185 acima do pivô.
            Vector2 escala = new Vector2(largura / 0.35f, comprimento / 0.30f);
            Vector2 baseLocal = new Vector2(0f, 0.185f * escala.y);
            GameObject c = Instanciar(ctx.espremedor);
            c.transform.localScale = new Vector3(escala.x, escala.y, 1f);
            c.transform.position = new Vector2(xBase, yBase) - (Vector2)(rot * baseLocal);
            c.transform.rotation = rot;
        }

        public void FileiraDeCones(float xMin, float xMax, float yBase, float largura, float altura)
        {
            int n = Mathf.Max(1, Mathf.FloorToInt((xMax - xMin) / largura));
            float passo = (xMax - xMin) / n;
            for (int i = 0; i < n; i++) ConeMundo(xMin + passo * (i + 0.5f), yBase, Dir.Cima, largura, altura);
        }

        // ---- cesta ----
        // Parte visível do sprite (128x128): x 9-119, y 11-127 a partir de baixo.
        const float CestaFundoVisivel = (64f - 11f) / 100f * S; // do pivô até o fundo visível
        const float CestaCentroVisivelY = 5f / 100f * S;       // centro visível 5 px acima do pivô

        public void CestaApoiada(float pxCentroX, Rect apoio) => CestaApoiadaMundo(img.X(pxCentroX), apoio);

        public void CestaApoiadaMundo(float x, Rect apoio) => ColocarCesta(new Vector2(x, apoio.yMax + CestaFundoVisivel));

        public void CestaFlutuante(float x0, float y0, float x1, float y1)
        {
            Rect r = img.R(x0, y0, x1, y1);
            ColocarCesta(r.center - new Vector2(0f, CestaCentroVisivelY));
        }

        void ColocarCesta(Vector2 pos)
        {
            GameObject c = Instanciar(ctx.cesta);
            c.transform.position = pos;
            cestaCriada = c.GetComponent<Cesta>();
        }

        // ---- laranjas ----
        public void Laranjas(float pxEsq, Rect apoioEsq, float pxDir, Rect apoioDir)
        {
            laranjaEsq = ColocarLaranja(ctx.laranjaEsq, img.X(pxEsq), apoioEsq);
            laranjaDir = ColocarLaranja(ctx.laranjaDir, img.X(pxDir), apoioDir);
        }

        GameObject ColocarLaranja(GameObject prefab, float x, Rect apoio)
        {
            GameObject l = (GameObject)PrefabUtility.InstantiatePrefab(prefab, cena); // fora do Cenario, como antes
            l.transform.position = new Vector2(x, apoio.yMax + DistanciaAteOPe(l) + 0.02f);
            return l;
        }

        static float DistanciaAteOPe(GameObject go)
        {
            float sy = Mathf.Abs(go.transform.lossyScale.y);
            // TryGetComponent: no editor, GetComponent devolve um "nulo falso" que passa no 'is'.
            if (go.TryGetComponent(out CircleCollider2D c)) return (c.radius - c.offset.y) * sy;
            if (go.TryGetComponent(out BoxCollider2D b)) return (b.size.y / 2f - b.offset.y) * sy;
            return 0.5f;
        }

        public void LigarCestaNasLaranjas()
        {
            if (cestaCriada == null || laranjaEsq == null || laranjaDir == null) return;
            cestaCriada.laranjas = new[] { laranjaEsq.GetComponent<Rigidbody2D>(), laranjaDir.GetComponent<Rigidbody2D>() };
            EditorUtility.SetDirty(cestaCriada);
        }

        // Paredes invisíveis na borda da tela (16:9) para ninguém sair do quadro.
        public void CriarLimitesDaTela()
        {
            GameObject lim = new GameObject("Limites");
            void Parede(string nome, Vector2 pos, Vector2 tam)
            {
                GameObject p = new GameObject(nome);
                p.transform.SetParent(lim.transform, false);
                p.transform.position = pos;
                p.AddComponent<BoxCollider2D>().size = tam;
            }
            Parede("Esquerda", new Vector2(-32f / 3f - 0.5f, 0f), new Vector2(1f, 20f));
            Parede("Direita", new Vector2(32f / 3f + 0.5f, 0f), new Vector2(1f, 20f));
            Parede("Topo", new Vector2(0f, 6.5f), new Vector2(24f, 1f));
            Parede("Fundo", new Vector2(0f, -6.5f), new Vector2(24f, 1f));
        }
    }

    // =====================================================================
    //  LIMPEZA E SISTEMA DA FASE
    // =====================================================================

    static readonly string[] NomesGerados = { "Cenario", "Tutorial", "Limites" };

    static void LimparCena(Scene cena)
    {
        var apagar = new HashSet<string>(PrefabsAntigos)
        { PrefabBarra, PrefabCesta, PrefabEspremedor, PrefabLaranjaEsq, PrefabLaranjaDir };

        foreach (GameObject go in cena.GetRootGameObjects())
        {
            string origem = AssetDatabase.GetAssetPath(PrefabUtility.GetCorrespondingObjectFromSource(go));
            if (NomesGerados.Contains(go.name) || apagar.Contains(origem))
                Object.DestroyImmediate(go);
        }
    }

    static void GarantirLuzEFundo(Scene cena, Contexto ctx)
    {
        GameObject luz = cena.GetRootGameObjects().FirstOrDefault(g => g.name == "Global Light 2D");
        GameObject fundo = cena.GetRootGameObjects().FirstOrDefault(g => g.name.StartsWith("Fundo_Cozinha"));

        if (ctx.luzModelo == null && luz != null) ctx.luzModelo = luz;     // Fase1 serve de modelo
        if (ctx.fundoModelo == null && fundo != null) ctx.fundoModelo = fundo;

        if (luz == null && ctx.luzModelo != null) Copiar(ctx.luzModelo, cena);
        if (fundo == null && ctx.fundoModelo != null) Copiar(ctx.fundoModelo, cena);
    }

    static void Copiar(GameObject modelo, Scene cena)
    {
        GameObject c = Object.Instantiate(modelo);
        c.name = modelo.name;
        if (c.scene != cena) SceneManager.MoveGameObjectToScene(c, cena);
    }

    static GameObject AjustarSistemaDaCena(Scene cena, int numero, Contexto ctx)
    {
        GameObject sistema = cena.GetRootGameObjects().FirstOrDefault(g =>
            PrefabUtility.GetCorrespondingObjectFromSource(g) == ctx.sistemaFase);
        if (sistema == null)
        {
            sistema = (GameObject)PrefabUtility.InstantiatePrefab(ctx.sistemaFase, cena);
        }

        // O prefab agora já tem um TESTEDEFASES: remove os que foram adicionados só na cena (Fase1).
        foreach (TESTEDEFASES t in sistema.GetComponents<TESTEDEFASES>())
            if (PrefabUtility.IsAddedComponentOverride(t)) Object.DestroyImmediate(t);

        Cronometro cron = sistema.GetComponentInChildren<Cronometro>(true);
        if (cron != null)
        {
            cron.tempo = TempoDaFase[numero - 1];
            EditorUtility.SetDirty(cron);
        }
        return sistema;
    }

    // =====================================================================
    //  PREFABS E ASSETS
    // =====================================================================

    // Barra listrada (metade de cima do Plataforma.png) com as pontas fixas e o meio repetido.
    // Bordas de 9 px → miolo de 46 px = 2 períodos da listra (23 px), sem emenda visível.
    static Sprite CriarSpriteBarra()
    {
        Sprite existente = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteBarra);
        if (existente != null) return existente;

        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(TexPlataforma);
        Sprite s = Sprite.Create(tex, new Rect(0, 16, 64, 16), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, new Vector4(9, 0, 9, 0));
        s.name = "Barra";
        AssetDatabase.CreateAsset(s, SpriteBarra);
        return AssetDatabase.LoadAssetAtPath<Sprite>(SpriteBarra);
    }

    static GameObject CriarPrefabBarra(Sprite sprite)
    {
        Scene temp = EditorSceneManager.NewPreviewScene();
        GameObject go = new GameObject("Barra");
        SceneManager.MoveGameObjectToScene(go, temp);
        go.tag = "Chao"; // só a face de cima conta como chão (MovimentoLaranja usa a normal)
        go.transform.localScale = new Vector3(S, S, 1f);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(1f, 0.16f);
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1f, EspessuraBarra / S);
        col.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(MaterialSemAtrito); // não gruda na parede
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabBarra);
        EditorSceneManager.ClosePreviewScene(temp);
        return prefab;
    }

    static GameObject CriarPrefabCesta()
    {
        Scene temp = EditorSceneManager.NewPreviewScene();
        GameObject go = new GameObject("Cesta");
        SceneManager.MoveGameObjectToScene(go, temp);
        go.tag = "Chao"; // dá para pular de dentro (só o fundo e a rampa suave contam)
        go.transform.localScale = new Vector3(S, S, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAllAssetsAtPath(TexCesta).OfType<Sprite>().First();
        sr.sortingOrder = -1; // laranjas aparecem na frente da cesta

        // Contorno do cesto (sem a alça): borda esq → fundo → borda dir. Pixels do sprite → local.
        Vector2 P(float px, float py) => new Vector2((px - 64f) / 100f, (64f - py) / 100f);
        EdgeCollider2D borda = go.AddComponent<EdgeCollider2D>();
        borda.points = new[] { P(13, 50), P(13, 80), P(20, 100), P(38, 112), P(90, 112), P(108, 100), P(115, 80), P(115, 50) };
        borda.edgeRadius = 0.02f;

        // Área de dentro: do fundo até um pouco acima da borda, sem pegar a beirada.
        GameObject dentro = new GameObject("Dentro");
        dentro.transform.SetParent(go.transform, false);
        BoxCollider2D area = dentro.AddComponent<BoxCollider2D>();
        area.isTrigger = true;
        area.offset = new Vector2(0f, -0.145f);
        area.size = new Vector2(0.92f, 0.67f);

        Cesta cesta = go.AddComponent<Cesta>();
        cesta.areaDentro = area;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabCesta);
        EditorSceneManager.ClosePreviewScene(temp);
        return prefab;
    }

    // Sprite real (quadro parado) e hitbox um pouco menor que o desenho (80%), mais justo para o jogador.
    static void AtualizarPrefabEspremedor()
    {
        Sprite parado = AssetDatabase.LoadAllAssetsAtPath(TexEspremedor).OfType<Sprite>()
            .FirstOrDefault(s => s.name == "Espremedor_3");

        GameObject raiz = PrefabUtility.LoadPrefabContents(PrefabEspremedor);
        try
        {
            raiz.transform.localScale = new Vector3(S, S, 1f);
            SpriteRenderer sr = raiz.GetComponent<SpriteRenderer>();
            if (parado != null) sr.sprite = parado;
            sr.color = Color.white;
            sr.sortingOrder = 1;
            BoxCollider2D col = raiz.GetComponent<BoxCollider2D>();
            col.isTrigger = true;
            // Cone desenhado: x 15-50, y 18,5-48,5 px a partir do pé do quadro.
            col.offset = new Vector2(0f, 0.335f);
            col.size = new Vector2(0.35f * 0.8f, 0.30f * 0.8f);
            PrefabUtility.SaveAsPrefabAsset(raiz, PrefabEspremedor);
        }
        finally { PrefabUtility.UnloadPrefabContents(raiz); }
    }

    // Pulo novo e retirada do EncontroLaranjas (a vitória agora é pela cesta).
    static void AtualizarLaranjas()
    {
        foreach (string caminho in new[] { PrefabLaranjaEsq, PrefabLaranjaDir })
        {
            GameObject raiz = PrefabUtility.LoadPrefabContents(caminho);
            try
            {
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(raiz);
                MovimentoLaranja mov = raiz.GetComponent<MovimentoLaranja>();
                if (mov != null) mov.forca_pulo = ForcaPulo;
                if (caminho == PrefabLaranjaDir) LigarAnimacaoLaranjaDir(raiz, mov);
                PrefabUtility.SaveAsPrefabAsset(raiz, caminho);
            }
            finally { PrefabUtility.UnloadPrefabContents(raiz); }
        }
    }

    // MetadeDireita igual à esquerda: sprite e Animator próprios (Override Controller do Laranja1,
    // mesmos parâmetros Speed/IsGrounded/Jump) e colisor redondo. Mantém o SemAtrito do colisor antigo
    // (o commit tinha perdido o material, e sem ele a laranja gruda nas paredes).
    static void LigarAnimacaoLaranjaDir(GameObject raiz, MovimentoLaranja mov)
    {
        var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerLaranjaDir);
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteInicialLaranjaDir);
        if (controller == null || sprite == null)
        {
            Debug.LogWarning("MontarFases: animação da MetadeDireita não encontrada (" + ControllerLaranjaDir +
                             "). A laranja da direita continua com o placeholder.");
            return;
        }

        SpriteRenderer sr = raiz.GetComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = Color.white;

        if (raiz.TryGetComponent(out BoxCollider2D caixa))
        {
            PhysicsMaterial2D material = caixa.sharedMaterial;
            Object.DestroyImmediate(caixa);
            CircleCollider2D circulo = raiz.AddComponent<CircleCollider2D>();
            circulo.radius = RaioLaranjaDir;
            circulo.sharedMaterial = material;
        }

        if (!raiz.TryGetComponent(out Animator animator)) animator = raiz.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        if (mov != null) mov.usarAnimator = true;
    }

    // Remove o Pause duplicado (sem painel, dava erro a cada Esc) e põe o TESTEDEFASES no prefab.
    static void AtualizarSistemaFase()
    {
        GameObject raiz = PrefabUtility.LoadPrefabContents(PrefabSistemaFase);
        try
        {
            Pause[] pauses = raiz.GetComponentsInChildren<Pause>(true);
            if (pauses.Length > 1)
                foreach (Pause p in pauses)
                    if (p.painelPause == null) Object.DestroyImmediate(p);

            if (raiz.GetComponent<TESTEDEFASES>() == null) raiz.AddComponent<TESTEDEFASES>();
            Cronometro cron = raiz.GetComponentInChildren<Cronometro>(true);
            if (cron != null) cron.tempo = TempoPadrao;
            CriarBarraSuco(raiz);
            PrefabUtility.SaveAsPrefabAsset(raiz, PrefabSistemaFase);
        }
        finally { PrefabUtility.UnloadPrefabContents(raiz); }
    }

    // ---------- Barra de suco (tempo) ----------
    const string SpriteMolduraSuco = "Assets/Arte/Sprites/Barra de suco.png";
    const int EscalaHud = 6;                                    // 1 px da arte = 6 px numa tela 1920x1080
    static readonly Color CorSuco = new Color32(240, 152, 0, 255);   // laranja da arte das metades
    static readonly Color CorBrilho = new Color32(240, 186, 38, 255);

    // Canvas próprio (CanvasHud) que escala com a tela, atrás do CanvasFase: o pause fica por cima.
    // Moldura = sprite 64x16 "Barra de suco"; o suco é um retângulo atrás dela, no vão interno
    // (pixels 4 a 60 na horizontal, 2 a 13 na vertical), e o BarraSuco encolhe a largura dele.
    static void CriarBarraSuco(GameObject raiz)
    {
        Transform antigo = raiz.transform.Find("CanvasHud");
        if (antigo != null) Object.DestroyImmediate(antigo.gameObject);

        Sprite moldura = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteMolduraSuco);
        if (moldura == null)
        {
            Debug.LogWarning("MontarFases: sprite da barra de suco não encontrado (" + SpriteMolduraSuco + ").");
            return;
        }

        var canvasGo = new GameObject("CanvasHud", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvasGo.layer = LayerMask.NameToLayer("UI");
        canvasGo.transform.SetParent(raiz.transform, false);
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1;
        canvas.pixelPerfect = true;
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        RectTransform barra = NovoUi("BarraSuco", canvasGo.transform);
        barra.anchorMin = barra.anchorMax = new Vector2(0.5f, 1f);
        barra.pivot = new Vector2(0.5f, 1f);
        barra.anchoredPosition = new Vector2(0f, -4 * EscalaHud);
        barra.sizeDelta = new Vector2(64, 16) * EscalaHud;

        RectTransform vao = NovoUi("Vao", barra);
        Esticar(vao, new Vector2(4, 2) * EscalaHud, new Vector2(-3, -2) * EscalaHud);

        RectTransform suco = NovoUi("Suco", vao);
        Esticar(suco, Vector2.zero, Vector2.zero);
        Imagem(suco, null, CorSuco);

        RectTransform brilho = NovoUi("Brilho", suco);       // faixa clara no alto do suco
        brilho.anchorMin = new Vector2(0f, 1f);
        brilho.anchorMax = Vector2.one;
        brilho.pivot = new Vector2(0.5f, 1f);
        brilho.offsetMin = new Vector2(0f, -2 * EscalaHud);
        brilho.offsetMax = Vector2.zero;
        Imagem(brilho, null, CorBrilho);

        RectTransform contorno = NovoUi("Moldura", barra);   // por último: desenha por cima do suco
        Esticar(contorno, Vector2.zero, Vector2.zero);
        Imagem(contorno, moldura, Color.white);

        BarraSuco script = barra.gameObject.AddComponent<BarraSuco>();
        script.cronometro = raiz.GetComponentInChildren<Cronometro>(true);
        script.suco = suco;
        script.pixelsDeLargura = 57;
    }

    static RectTransform NovoUi(string nome, Transform pai)
    {
        var go = new GameObject(nome, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(pai, false);
        return (RectTransform)go.transform;
    }

    static void Esticar(RectTransform rt, Vector2 offsetMin, Vector2 offsetMax)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
    }

    static void Imagem(RectTransform rt, Sprite sprite, Color cor)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = cor;
        img.raycastTarget = false;
    }

    static TMP_FontAsset PrepararFonte()
    {
        TMP_FontAsset fonte = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(GuidFonte));
        TMP_FontAsset reserva = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FonteReserva);
        if (fonte.fallbackFontAssetTable == null) fonte.fallbackFontAssetTable = new List<TMP_FontAsset>();
        if (reserva != null && !fonte.fallbackFontAssetTable.Contains(reserva))
        {
            fonte.fallbackFontAssetTable.Add(reserva); // a Bangers não tem as setas
            EditorUtility.SetDirty(fonte);
        }
        return fonte;
    }

    // Texto branco com contorno marrom: lê bem em cima do fundo da cozinha.
    static Material CriarMaterialDica(TMP_FontAsset fonte)
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialDica);
        if (mat == null)
        {
            mat = new Material(fonte.material);
            AssetDatabase.CreateAsset(mat, MaterialDica);
        }
        mat.shader = fonte.material.shader;
        mat.SetTexture("_MainTex", fonte.material.GetTexture("_MainTex"));
        mat.EnableKeyword("OUTLINE_ON");
        mat.SetColor("_OutlineColor", Marrom);
        mat.SetFloat("_OutlineWidth", 0.25f);
        mat.SetFloat("_FaceDilate", 0.15f);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static void AjustarBuildSettings()
    {
        var cenas = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene("Assets/Scenes/Base.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/MenuDoJogo.unity", true),
        };
        foreach (string f in Fases) cenas.Add(new EditorBuildSettingsScene("Assets/Scenes/" + f + ".unity", true));
        cenas.Add(new EditorBuildSettingsScene("Assets/Scenes/Vitoria.unity", true));
        cenas.Add(new EditorBuildSettingsScene("Assets/Scenes/Derrota.unity", true));
        EditorBuildSettings.scenes = cenas.ToArray();

        // O jogo tem exatamente 4 fases: a Fase5 (vazia) sai do projeto.
        Scene f5 = SceneManager.GetSceneByPath(CenaRemovida);
        if (f5.isLoaded) EditorSceneManager.CloseScene(f5, true);
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(CenaRemovida) != null) AssetDatabase.DeleteAsset(CenaRemovida);
    }
}
