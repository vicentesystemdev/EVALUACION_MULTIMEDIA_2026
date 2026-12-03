using UnityEngine;
namespace CampusGlitch {
public static class CGMenuViewport {
    public const float ActivityPanelStart=846f/1280f;
    public static Rect GameCameraRect(float width,float height,Rect safe,bool activity){
        Rect content=Content(width,height,safe);
        return new Rect(content.x/width,(height-content.yMax)/height,content.width/width*(activity?ActivityPanelStart:1),content.height/height);
    }
    // Screen.safeArea uses a bottom-left origin; IMGUI uses top-left.
    public static Rect Content(float width,float height,Rect safe){
        if(safe.width<=0||safe.height<=0)safe=new Rect(0,0,width,height);
        float unit=Mathf.Min(safe.width/1280f,safe.height/720f);
        return new Rect(safe.x+(safe.width-1280*unit)*.5f,height-safe.yMax+(safe.height-720*unit)*.5f,1280*unit,720*unit);
    }
}
}
