using UnityEngine;

namespace CampusGlitch {
// The atlas contains ten unique artistic interpretations, never evidence of real execution.
public static class CGCampusStageV2 {
    static readonly Sprite[] backgrounds=new Sprite[10];
    public static Sprite Background(int level){
        level=Mathf.Clamp(level,0,9);
        if(backgrounds[level]!=null)return backgrounds[level];
        // Use the campus art already shipped with the game; no missing atlas dependency.
        int[] themes={0,0,1,2,3,4,5,0,6,7};
        string path=level==0?"CG/VisualV2/CampusExterior":level==7?"CG/ActorsV2/CampusTerraza":"CG/ActorsV2/CampusAmbientes_"+(themes[level]<4?"A":"B");
        var authored=CGLevelDesignV2.Get(level).background;
        var image=string.IsNullOrEmpty(authored)?null:Resources.Load<Texture2D>(authored);bool full=image!=null;if(image==null)image=Resources.Load<Texture2D>(path);if(image==null)return null;
        Rect rect=new Rect(0,0,image.width,image.height);
        if(!full&&level!=0&&level!=7){int cell=themes[level]%4,w=image.width/2,h=image.height/2;rect=new Rect((cell%2)*w+2,image.height-(cell/2+1)*h+2,w-4,h-4);}
        var sprite=Sprite.Create(image,rect,new Vector2(.5f,.5f),128,0,SpriteMeshType.FullRect);
        sprite.name="LaPaz_Ambiente_"+level;sprite.hideFlags=HideFlags.HideAndDontSave;
        return backgrounds[level]=sprite;
    }
    public static bool Build(CGWorld world){
        var art=Background(world.index);if(art==null)return false;
        var layout=CGLevelDesignV2.Get(world.index);
        // Exactly ONE background per level, covering the complete authored XY bounds.
        // Uniform scale preserves the image's proportions. Parallax margins keep edges off camera.
        float margin=0;
        float scale=Mathf.Max((layout.length+margin*2)/art.bounds.size.x,layout.height/art.bounds.size.y);
        var obj=new GameObject("Fondo_Continuo_"+layout.id);obj.transform.SetParent(world.root,false);
        obj.transform.position=new Vector3(layout.length*.5f,(layout.height-2)*.5f,0);obj.transform.localScale=Vector3.one*scale;
        var sr=obj.AddComponent<SpriteRenderer>();sr.sprite=art;sr.sortingOrder=-100;
        var state=obj.AddComponent<CGCampusRestoration>();state.world=world;state.renderer2D=sr;
        var depth=obj.AddComponent<CGFullMapParallax>();depth.cameraTransform=world.ViewCamera!=null?world.ViewCamera.transform:null;depth.factor=layout.parallax;depth.center=new Vector2(layout.length*.5f,layout.height*.5f);
        // Depth is produced by real, separate wall reveals under platforms, without covering the hero.
        foreach(var platform in layout.platforms){
            CGLevelOneStage.Quad(world.root,"Canto_Arquitectonico_"+platform.id,new Vector3(platform.x,platform.y-.24f,0),new Vector2(platform.width,.18f),new Color(.28f,.29f,.28f),-5);
        }
        var environment=world.root.gameObject.AddComponent<CGCampusAtmosphere>();environment.world=world;
        return true;
    }
}
public sealed class CGCampusRestoration:MonoBehaviour {
    public CGWorld world;public SpriteRenderer renderer2D;
    void Update(){if(world==null||renderer2D==null)return;float restored=world.game!=null?world.game.Restoration:0;
        renderer2D.color=Color.Lerp(new Color(.68f,.68f,.66f),Color.white,restored);
    }
}
public sealed class CGCampusAtmosphere:MonoBehaviour {
    public CGWorld world;Transform[] motes;Vector3[] origins;
    void Start(){int count=world.index==7?14:world.index==6?5:8;motes=new Transform[count];origins=new Vector3[count];
        for(int i=0;i<count;i++){var obj=new GameObject("Ambiente_Animado_"+i);obj.transform.SetParent(transform,false);origins[i]=new Vector3(5+i*(CGLevelDesignV2.Get(world.index).length-10)/count,2.8f+(i%4)*1.3f,0);obj.transform.position=origins[i];motes[i]=obj.transform;
            CGLevelOneStage.Quad(obj.transform,"Particula",Vector3.zero,new Vector2(.035f,.035f),CGLevelDesignV2.Get(world.index).accent,-15,true);}
    }
    void Update(){if(motes==null)return;bool reduced=CGSettingsRuntime.ReduceFlash;
        for(int i=0;i<motes.Length;i++){float t=Time.time*(world.index==7?.7f:.22f);motes[i].position=origins[i]+(reduced?Vector3.zero:new Vector3(Mathf.Sin(t+i)*.3f,Mathf.Sin(t*.8f+i)*.16f,0));}
    }
}
}

namespace CampusGlitch {
public sealed class CGFullMapParallax:MonoBehaviour {
 public Transform cameraTransform;public Vector2 center;public float factor;Vector3 origin;
 void Start(){origin=transform.position;}
 void LateUpdate(){if(cameraTransform==null)return;float amount=CGSettingsRuntime.Options.reduceMotion?0:factor;transform.position=origin+new Vector3((cameraTransform.position.x-center.x)*amount,(cameraTransform.position.y-center.y)*amount*.25f,0);}
}
}
