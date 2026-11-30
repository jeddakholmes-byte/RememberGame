using UnityEngine;

namespace RememberMe
{
    [DefaultExecutionOrder(250)]
    public sealed class FatherBreath : MonoBehaviour
    {
        SpriteRenderer father, smoke;
        Material strain, vapour;
        public void Bind(SpriteRenderer actor, Material tension)
        {
            father=actor;
            strain=tension;
            smoke=GetComponent<SpriteRenderer>();
            vapour=new Material(Resources.Load<Shader>("KitchenChapter/Art/CoatSmoke"));
            smoke.sharedMaterial=vapour;
            smoke.enabled=false;
        }
        void LateUpdate()
        {
            var strength=father.enabled ? strain.GetFloat("_Tension")*father.color.a : 0;
            smoke.enabled=strength>.035f;
            if(!smoke.enabled)return;
            var b=father.bounds;
            float height=b.size.y;
            transform.position=new Vector3(b.center.x,b.min.y+height*.68f,b.center.z);
            var size=smoke.sprite.bounds.size;
            transform.localScale=new Vector3(height*1.12f/size.x,height*1.14f/size.y,1);
            smoke.sortingOrder=father.sortingOrder-1;
            vapour.SetFloat("_Strength",strength);
        }
        void OnDestroy(){if(vapour)Destroy(vapour);}
    }
}
