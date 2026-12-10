using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;

[InitializeOnLoad]
public static class BeautifyCircuitTemporary
{
    static BeautifyCircuitTemporary(){EditorApplication.delayCall+=Build;}
    static Transform decor;
    static Material white,red,blue,bark,green,lightGreen;
    static void Build()
    {
        if(!File.Exists("Temp/beautify.request"))return;
        if(EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling){EditorApplication.delayCall+=Build;return;}
        try
        {
            var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if(scene.name!="Carro")throw new System.Exception("Open Carro first.");
            if(GameObject.Find("Decoracion circuito")!=null)throw new System.Exception("Already decorated.");
            EditorSceneManager.SaveScene(scene,"Assets/Scenes/Carro_AntesDeEstetica.unity",true);
            Directory.CreateDirectory("Assets/Materials/Estetica");
            white=Mat("Blanco",new Color(.93f,.95f,.94f));
            red=Mat("Rojo",new Color(.75f,.10f,.12f));
            blue=Mat("Azul",new Color(.05f,.16f,.23f));
            bark=Mat("Tronco",new Color(.29f,.17f,.10f));
            green=Mat("Hojas",new Color(.12f,.33f,.22f));
            lightGreen=Mat("Hojas claras",new Color(.26f,.48f,.27f));
            var asphalt=Mat("Asfalto",new Color(.13f,.16f,.18f));
            var lawn=Mat("Cesped",new Color(.34f,.48f,.29f));
            var road=GameObject.Find("Carretera con giros");
            var segments=new List<Bounds>();
            foreach(var renderer in road.GetComponentsInChildren<Renderer>())
            {
                if(renderer.name.StartsWith("Tramo")){renderer.sharedMaterial=asphalt;segments.Add(renderer.bounds);}
                else if(renderer.name=="Terreno")renderer.sharedMaterial=lawn;
                else if(renderer.sharedMaterial!=null && renderer.sharedMaterial.name=="Marcas")renderer.sharedMaterial=white;
            }
            int barrierCount=0;
            foreach(Transform wall in GameObject.Find("Barreras del circuito").transform)
                wall.GetComponent<Renderer>().sharedMaterial=(barrierCount++%2==0 ? red:white);
            decor=new GameObject("Decoracion circuito").transform;
            // Decorative objects have no colliders, so driving stays unchanged.
            Shape("Poste meta",PrimitiveType.Cube,new Vector3(-12,4.2f,-72),new Vector3(1,8.4f,1),blue);
            Shape("Poste meta",PrimitiveType.Cube,new Vector3(12,4.2f,-72),new Vector3(1,8.4f,1),blue);
            Shape("Arco salida y meta",PrimitiveType.Cube,new Vector3(0,8.3f,-72),new Vector3(25,2.2f,1),blue);
            for(int row=0;row<2;row++)for(int col=0;col<24;col++)
                Shape("Cuadros meta",PrimitiveType.Cube,new Vector3(-11.5f+col,9.1f-row*.45f,-72.52f),new Vector3(.95f,.43f,.03f),(row+col)%2==0?white:blue);
            var label=new GameObject("Texto SALIDA META");label.transform.SetParent(decor);
            label.transform.position=new Vector3(0,8,-72.55f);
            var text=label.AddComponent<TextMesh>();text.text="SALIDA / META";text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;
            text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=80;text.characterSize=.18f;text.color=Color.white;
            label.GetComponent<Renderer>().sharedMaterial=text.font.material;
            var random=new System.Random(27);int trees=0;
            for(int x=-70;x<=165;x+=22)for(int z=-115;z<=135;z+=22)
            {
                var p=new Vector3(x+(float)random.NextDouble()*8,0,z+(float)random.NextDouble()*8);
                bool nearRoad=false;
                foreach(var area in segments){var b=area;b.Expand(new Vector3(20,0,20));if(p.x>b.min.x&&p.x<b.max.x&&p.z>b.min.z&&p.z<b.max.z){nearRoad=true;break;}}
                if(nearRoad)continue;
                float h=4+(float)random.NextDouble()*3;
                Shape("Tronco",PrimitiveType.Cylinder,p+Vector3.up*h*.35f,new Vector3(.65f,h*.35f,.65f),bark);
                Shape("Copa",PrimitiveType.Sphere,p+Vector3.up*h,new Vector3(4,h*.9f,4),trees%2==0?green:lightGreen);
                trees++;
            }
            Light sun=null;
            foreach(var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if(light.type!=LightType.Directional)continue;
                if(sun==null){sun=light;light.enabled=true;light.intensity=1.25f;light.color=new Color(1,.96f,.89f);light.transform.rotation=Quaternion.Euler(48,-35,0);light.shadows=LightShadows.Soft;}
                else light.enabled=false;
            }
            RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(.65f,.76f,.85f);
            RenderSettings.ambientEquatorColor=new Color(.46f,.52f,.55f);
            RenderSettings.ambientGroundColor=new Color(.28f,.32f,.25f);
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogColor=new Color(.65f,.75f,.78f);RenderSettings.fogStartDistance=110;RenderSettings.fogEndDistance=360;
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new System.Exception("Save failed.");
            AssetDatabase.SaveAssets();
            File.WriteAllText("Temp/beautify.result","PASS: materials, "+barrierCount+" painted barriers, start/finish arch, "+trees+" trees outside road, lighting saved. Driving scripts untouched.");
        }
        catch(System.Exception ex){File.WriteAllText("Temp/beautify.result",ex.ToString());}
        File.Delete("Temp/beautify.request");
    }
    static Material Mat(string name,Color color)
    {
        var material=new Material(Shader.Find("Universal Render Pipeline/Lit"));material.color=color;material.SetFloat("_Smoothness",.12f);
        AssetDatabase.CreateAsset(material,"Assets/Materials/Estetica/"+name+".mat");return material;
    }
    static GameObject Shape(string name,PrimitiveType type,Vector3 position,Vector3 scale,Material material)
    {
        var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(decor);go.transform.position=position;go.transform.localScale=scale;
        go.GetComponent<Renderer>().sharedMaterial=material;Object.DestroyImmediate(go.GetComponent<Collider>());return go;
    }
}
