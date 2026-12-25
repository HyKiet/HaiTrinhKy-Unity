using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;
using Object=UnityEngine.Object;

static class NatureStore
{
    const string Root="Assets/HaiTrinhKy/Art/";
    const string Source="Assets/Polytope Studio/Lowpoly_Environments";
    const string Folder=Root+"Nature/";
    static GameObject Plant(string name) => AssetDatabase.LoadAssetAtPath<GameObject>(
        AssetDatabase.FindAssets(name+" t:Prefab",new[]{Source}).Select(AssetDatabase.GUIDToAssetPath)
        .Single(p=>Path.GetFileNameWithoutExtension(p)==name));

    [MenuItem("Tools/HTK/Bake island flowers")]
    static void BakeFlowers() => Bake(false);

    [MenuItem("Tools/HTK/Polytope/Replace all island vegetation")]
    static void BakeAll() => Bake(true);

    static void Bake(bool all)
    {
        if(!AssetDatabase.IsValidFolder(Root+"Nature"))AssetDatabase.CreateFolder(Root.TrimEnd('/'),"Nature");
        var rows=File.ReadLines("ArtSource/Nature/points.csv").Select(l=>l.Split(',')).ToLookup(x=>x[0]);
        using var log=new StreamWriter(all ? "ArtSource/Nature/bake.txt" : "ArtSource/Nature/flowers.txt");
        void Replace(string key,string source,float height=0,float width=1)
        {
            var plant=Plant(source);
            var filters=plant.GetComponentsInChildren<MeshFilter>(true);
            foreach(var mf in filters){
                var mats=mf.GetComponent<Renderer>().sharedMaterials;
                log.WriteLine($"{mf.name} {mf.sharedMesh.vertexCount} {mf.sharedMesh.bounds} {string.Join(",",mats.Select(m=>m?m.shader.name:"missing"))}");
                if(mats.Any(m=>!m || !m.shader.isSupported))throw new Exception(source+" material");
            }
            var lod=filters.First(x=>x.name.EndsWith("LOD0"));
            // Dùng gradient của shader Polytope. Vật liệu cục bộ giữ nguyên bản gốc trong gói.
            Material Palette(Material original)
            {
                if(!original.HasProperty("_CUSTOMCOLORSTINTING") || key=="MuongBien" ||
                    !(original.shader.name.Contains("Foliage") || original.shader.name.Contains("Plants"))) return original;
                string file=Folder+key+".mat";
                var mat=AssetDatabase.LoadAssetAtPath<Material>(file);
                if(!mat){
                    mat=new Material(original.shader);
                    mat.CopyPropertiesFromMaterial(original);
                    AssetDatabase.CreateAsset(mat,file);
                }
                mat.enableInstancing=true;
                mat.SetFloat("_CUSTOMCOLORSTINTING",1);
                mat.SetFloat("_Gradient",key=="CoCat"?1.08f:.51f);
                mat.SetColor("_GroundColor",new Color(.013f,.079f,.03f));
                var top=key switch {
                    "CoCat"=>new Color(.79f,.90f,.32f),
                    "BuiThap"=>new Color(.55f,.786f,.233f),
                    "CayPhongBa"=>new Color(.647f,.852f,.267f),
                    "CayBangVuong"=>new Color(.245f,.682f,.531f),
                    _=>new Color(.364f,.778f,.359f)
                };
                mat.SetColor("_TopColor",top.linear*(key=="CoCat"?.56f:.45f));
                EditorUtility.SetDirty(mat);
                return mat;
            }
            var path=Root+"Prefabs/"+key+".prefab";
            var root=PrefabUtility.LoadPrefabContents(path);
            try{
                var old=root.transform.Find("Model");
                if(old)Object.DestroyImmediate(old.gameObject);
                if(height>0){
                    var model=(GameObject)PrefabUtility.InstantiatePrefab(plant,root.transform);
                    model.name="Model";
                    float scale=height/lod.sharedMesh.bounds.size.y;
                    model.transform.localScale=new Vector3(width,1,width)*scale;
                    model.transform.localPosition=Vector3.down*.105f;
                    var group=model.GetComponentInChildren<LODGroup>();
                    if(group && group.lodCount==3){
                        var levels=group.GetLODs();
                        levels[0].screenRelativeTransitionHeight=.46f;
                        levels[1].screenRelativeTransitionHeight=.19f;
                        group.SetLODs(levels);
                    }
                    foreach(var renderer in model.GetComponentsInChildren<MeshRenderer>(true))
                        renderer.sharedMaterials=renderer.sharedMaterials.Select(Palette).ToArray();
                    foreach(var col in model.GetComponentsInChildren<Collider>(true))col.enabled=false;
                }else{
                    var model=new GameObject("Model");
                    model.transform.SetParent(root.transform,false);
                    if(key!="MuongBien")lod=filters.First(x=>x.name.EndsWith("LOD1"));
                    var mesh=lod.sharedMesh;
                    float Parse(string v)=>float.Parse(v,CultureInfo.InvariantCulture);
                    var groups=rows[key].GroupBy(row=>(Mathf.FloorToInt(Parse(row[1])/22),Mathf.FloorToInt(Parse(row[3])/22)));
                    foreach(var group in groups){
                        string id=key+"_"+group.Key.Item1+"_"+group.Key.Item2;
                        var matrices=group.Select(row=>{
                            var v=row.Skip(1).Select(Parse).ToArray();
                            var scale=Vector3.one*(v[3]/mesh.bounds.size.y);
                            if(key=="CoCat"){scale.x*=1.77f;scale.z*=1.75f;}
                            return Matrix4x4.TRS(new Vector3(v[0],v[1]-.045f,v[2]),Quaternion.Euler(0,v[4],0),scale);
                        }).ToArray();
                        var parts=new List<Mesh>();
                        for(int sub=0;sub<mesh.subMeshCount;sub++){
                            var part=new Mesh{indexFormat=IndexFormat.UInt32};
                            part.CombineMeshes(matrices.Select(m=>new CombineInstance{mesh=mesh,subMeshIndex=sub,transform=m}).ToArray());
                            parts.Add(part);
                        }
                        var combined=new Mesh{name=id,indexFormat=IndexFormat.UInt32};
                        combined.CombineMeshes(parts.Select(m=>new CombineInstance{mesh=m}).ToArray(),false,false);
                        foreach(var part in parts)Object.DestroyImmediate(part);
                        string file=Folder+id+".asset";
                        var asset=AssetDatabase.LoadAssetAtPath<Mesh>(file);
                        if(!asset){asset=combined;AssetDatabase.CreateAsset(asset,file);}
                        else {EditorUtility.CopySerialized(combined,asset);Object.DestroyImmediate(combined);}
                        var go=new GameObject(id,typeof(MeshFilter),typeof(MeshRenderer));
                        go.transform.SetParent(model.transform,false);
                        go.GetComponent<MeshFilter>().sharedMesh=asset;
                        var rend=go.GetComponent<MeshRenderer>();
                        rend.sharedMaterials=lod.GetComponent<Renderer>().sharedMaterials.Select(Palette).ToArray();
                        if(key!="BuiThap")rend.shadowCastingMode=ShadowCastingMode.Off;
                    }
                    log.WriteLine(key+" count "+rows[key].Count());
                }
                PrefabUtility.SaveAsPrefabAsset(root,path,out bool success);
                if(!success)throw new Exception(path);
            }finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        if(all){
            Replace("CayPhongBa","PT_Fruit_Tree_01_green",5.1f,1.09f);
            Replace("CayPhongBa2","PT_Fruit_Tree_01_green",4.6f,1.28f);
            Replace("CayBangVuong","PT_Pine_Tree_03_green",6.9f,1.24f);
            Replace("CoCat","PT_Grass_02");
            Replace("BuiThap","PT_Generic_Shrub_01_green");
        }
        Replace("MuongBien","PT_Poppy_02");
        AssetDatabase.SaveAssets();
        log.WriteLine("OK");
    }
}
