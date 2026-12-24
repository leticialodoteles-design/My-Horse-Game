using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Ferramenta opcional: configura o FBX InPlace selecionado e cria um Controller + Prefab.
/// Não altera outros assets; em nova execução cria arquivos com nomes únicos.
/// </summary>
public static class CavaloPrepararAndamentos
{
    [MenuItem("Cavalo/Preparar teste de andamentos")]
    public static void Preparar()
    {
        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(path) || !path.EndsWith("Cavalo_Andamentos_InPlace.fbx", StringComparison.OrdinalIgnoreCase))
        {
            EditorUtility.DisplayDialog("Cavalo", "Selecione Cavalo_Andamentos_InPlace.fbx na janela Project e tente novamente.", "OK");
            return;
        }

        try
        {
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) throw new InvalidOperationException("FBX não reconhecido.");
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation = true;
            importer.optimizeGameObjects = false;
            importer.animationCompression = ModelImporterAnimationCompression.Off;
            importer.SaveAndReimport();

            importer = (ModelImporter)AssetImporter.GetAtPath(path);
            var clipsInfo = importer.defaultClipAnimations;
            if (clipsInfo.Length < 17) throw new InvalidOperationException("Esperava 17 takes. Confira a aba Animation do FBX.");
            foreach (var c in clipsInfo)
            {
                c.name = NomeLimpo(c.name);
                c.loopTime = !c.name.Contains("Aceleracao");
                c.loopPose = false; // Os ciclos já têm poses inicial e final iguais.
                c.lockRootPositionXZ = true;
                c.lockRootHeightY = true;
                c.lockRootRotation = true;
            }
            importer.clipAnimations = clipsInfo;
            importer.SaveAndReimport();

            var clips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().ToArray();
            Func<string, AnimationClip> encontrar = nome =>
            {
                var cl = clips.FirstOrDefault(x => NomeLimpo(x.name) == nome);
                if (cl == null) throw new InvalidOperationException("Clip ausente: " + nome);
                return cl;
            };

            // Localize todos os clips antes de criar os novos arquivos.
            AnimationClip idle = encontrar("Parado_01_Respiracao_InPlace");
            var passo = Variantes(encontrar, "Passo");
            var trote = Variantes(encontrar, "Trote");
            var galopeD = Variantes(encontrar, "Galope_Direita");
            var galopeE = Variantes(encontrar, "Galope_Esquerda");

            string pasta = Path.GetDirectoryName(path).Replace("\\", "/");
            string controllerPath = AssetDatabase.GenerateUniqueAssetPath(pasta + "/Cavalo_Teste_Andamentos.controller");
            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            ctrl.AddParameter("Velocidade", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("Andamento", AnimatorControllerParameterType.Int);
            ctrl.AddParameter("MaoDireita", AnimatorControllerParameterType.Bool);

            var sm = ctrl.layers[0].stateMachine;
            var parado = sm.AddState("Parado", new Vector3(300, 0, 0));
            parado.motion = idle;
            sm.defaultState = parado;
            var p = CriarTree(ctrl, "Passo", passo, new[] { 0.646f, 0.903f, 1.246f });
            var t = CriarTree(ctrl, "Trote", trote, new[] { 1.714f, 2.286f, 2.984f });
            var d = CriarTree(ctrl, "Galope_Direita", galopeD, new[] { 2.905f, 3.741f, 4.500f });
            var e = CriarTree(ctrl, "Galope_Esquerda", galopeE, new[] { 2.905f, 3.741f, 4.500f });
            var nodes = sm.states;
            for (int i = 0; i < nodes.Length; i++)
            {
                if (nodes[i].state == p) nodes[i].position = new Vector3(300, 90, 0);
                else if (nodes[i].state == t) nodes[i].position = new Vector3(300, 180, 0);
                else if (nodes[i].state == d) nodes[i].position = new Vector3(300, 270, 0);
                else if (nodes[i].state == e) nodes[i].position = new Vector3(300, 360, 0);
            }
            sm.states = nodes;

            Transicao(sm, parado, 0, null);
            Transicao(sm, p, 1, null);
            Transicao(sm, t, 2, null);
            Transicao(sm, d, 3, true);
            Transicao(sm, e, 3, false);

            EditorUtility.SetDirty(ctrl);
            AssetDatabase.SaveAssets();

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var instance = PrefabUtility.InstantiatePrefab(model) as GameObject;
            if (instance == null) throw new InvalidOperationException("Não foi possível instanciar o modelo.");
            try
            {
                instance.name = "Cavalo_Teste";
                var anim = instance.GetComponent<Animator>();
                if (anim == null) anim = instance.AddComponent<Animator>();
                var avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault(a => a.isValid);
                if (avatar != null) anim.avatar = avatar;
                anim.runtimeAnimatorController = ctrl;
                anim.applyRootMotion = false;
                var test = instance.GetComponent<CavaloTesteAndamentos>();
                if (test == null) instance.AddComponent<CavaloTesteAndamentos>();
                string prefabPath = AssetDatabase.GenerateUniqueAssetPath(pasta + "/Cavalo_Teste.prefab");
                var prefab = PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
                Selection.activeObject = prefab;
                EditorGUIUtility.PingObject(prefab);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(instance);
            }
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("Cavalo", "Controller e prefab de teste criados. Arraste o prefab para a Scene, dê Play e altere Andamento, Velocidade e Mao Direita no Inspector.", "OK");
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            EditorUtility.DisplayDialog("Cavalo", "Não foi possível concluir: " + ex.Message + "\nUse as instruções manuais do LEIA-ME.", "OK");
        }
    }

    private static string NomeLimpo(string nome)
    {
        int i = nome.LastIndexOf('|');
        return i >= 0 ? nome.Substring(i + 1) : nome;
    }

    private static AnimationClip[] Variantes(Func<string, AnimationClip> encontrar, string prefixo)
    {
        return new[]
        {
            encontrar(prefixo + "_01_Curto_InPlace"),
            encontrar(prefixo + "_02_Medio_InPlace"),
            encontrar(prefixo + "_03_Longo_InPlace")
        };
    }

    private static AnimatorState CriarTree(AnimatorController ctrl, string nome, AnimationClip[] clips, float[] speeds)
    {
        BlendTree tree;
        var state = ctrl.CreateBlendTreeInController(nome, out tree);
        tree.blendType = BlendTreeType.Simple1D;
        tree.blendParameter = "Velocidade";
        tree.useAutomaticThresholds = false;
        for (int i = 0; i < clips.Length; i++) tree.AddChild(clips[i], speeds[i]);
        return state;
    }

    private static void Transicao(AnimatorStateMachine sm, AnimatorState target, int gait, bool? lead)
    {
        var tr = sm.AddAnyStateTransition(target);
        tr.hasExitTime = false;
        tr.hasFixedDuration = true;
        tr.duration = 0.18f;
        tr.canTransitionToSelf = false;
        tr.AddCondition(AnimatorConditionMode.Equals, gait, "Andamento");
        if (lead.HasValue) tr.AddCondition(lead.Value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, "MaoDireita");
    }
}
