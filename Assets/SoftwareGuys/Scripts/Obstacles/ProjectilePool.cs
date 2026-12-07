using Mirror;
using UnityEngine;

namespace SoftwareGuys
{
    public class ProjectilePool : MonoBehaviour
    {
        public static ProjectilePool Instance;
        public GameObject projectilePrefab;
        readonly System.Collections.Generic.List<NetworkProjectile> balls=new System.Collections.Generic.List<NetworkProjectile>();
        void Awake()=>Instance=this;
        public void Fire(Vector3 position,Vector3 velocity)
        {
            if(!NetworkServer.active) return;
            balls.RemoveAll(x=>x==null);
            var ball=balls.Find(x=>!x.flying);
            if(ball==null)
            {
                if(balls.Count>=16) return;
                var obj=Instantiate(projectilePrefab); ball=obj.GetComponent<NetworkProjectile>(); balls.Add(ball); NetworkServer.Spawn(obj);
            }
            ball.Launch(position,velocity);
        }
    }
}
