using UnityEngine;
namespace CampusGlitch {
public class CGCampusNPC:MonoBehaviour {
 public string role,dialogue;public CGObjectiveSpec objective;public int PortraitRow {get;private set;}
 CGWorld world;float talkingUntil;
 public bool Talking {get{return Time.unscaledTime<talkingUntil;}}
 public void Configure(CGWorld owner,string kind){
  world=owner;PortraitRow=Mathf.Max(0,CGCampusActors.NpcRow(kind));
  string[] names={"UMA · GUÍA DEL ACCESO","LÍA · ORIENTACIÓN","SIMÓN · SERVICIOS","ALBA · SIMULACIÓN","TEO · DESARROLLO","IRIS · PATRONES","MILA · BIBLIOTECA","SOL · EXPLORACIÓN","NAIRA · GUÍA DIGITAL","ELÍAS · COLECCIONES"};role=kind=="Estudiante"?"DANI · ESTUDIANTE":kind=="Docente"?"TEO · DOCENTE":names[owner.index];
  string[] lines={
   "¡Bienvenido! Soy Uma. El campus perdió sus conexiones. Explora la entrada, prueba las gradas y vuelve a activar el acceso. Los fragmentos son descubrimientos opcionales: busca también los miradores.",
   "Las dos alas tienen necesidades distintas. Escucha a cada estudiante y encuentra el servicio adecuado. Después vuelve al panel central para recuperar la recepción.",
   "Los servicios quedaron aislados a distintas alturas. Usa las gradas y pasarelas para ordenar las solicitudes. Guarda tu avance en el descanso antes de seguir subiendo.",
   "Este es un laboratorio de simulación académica. Hoy trabajamos solo con símbolos y modelos ilustrados. Observa el monitor, compara las formas y recupera cada cámara.",
   "Nuestra red es una simulación local. Primero recupera la energía, luego une origen, puente y destino. El balcón lateral esconde una colección opcional.",
   "Aquí el aula se reorganiza con patrones. Observa qué cambia y qué se repite. Secuencias se estabilizará cuando reconstruyas su lógica, sin necesidad de atacarlo.",
   "Bienvenido a la biblioteca. Consulta el catálogo, reconstruye la referencia y contrasta con la fuente original. Hay dos rutas de estanterías; vuelve a lectura al terminar.",
   "Desde esta terraza vemos la ciudad en capas. Cada condición abre una decisión distinta. La ruta inferior permite practicar y la superior ofrece más descubrimientos.",
   "Quedan tres fases del núcleo: secuencia, decisión y memoria. Los consultorios son una interpretación educativa. Recupera cada enlace para devolver el color al campus.",
   "Esta colección es didáctica y ficticia. Observa los símbolos de los cajones y conserva su orden. Explorar con cuidado es parte de aprender."};dialogue=lines[owner.index];if(owner.index==0&&kind!="Guardia_U")dialogue="Soy Dani. El acceso necesita recuperar su secuencia de bienvenida. Observa las gradas y las rutas elevadas; puedes recoger herramientas y volver cuando quieras.";
 }
 public void BeginTalking(){talkingUntil=Time.unscaledTime+12;}
 public void Speak(){BeginTalking();if(world!=null&&world.game!=null)world.game.ShowConversation(this,objective);}
}
}
