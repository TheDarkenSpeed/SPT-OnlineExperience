using System;
enum EBodyPart {Head}
enum EBodyPartColliderType {None,Eyes}
enum Kind {None,Bullet}
struct DamageInfo {public float Damage; public Kind DamageType; public EBodyPartColliderType BodyPartColliderType;}
class Test {
    int hits;
    public void ApplyDamageInfo(DamageInfo d,EBodyPart part,EBodyPartColliderType zone,float absorbed){
        if(d.Damage!=1000||d.DamageType!=Kind.Bullet||zone!=EBodyPartColliderType.Eyes||d.BodyPartColliderType!=zone||absorbed!=0) throw new Exception();
        hits++;
    }
    static void Main(){
        int a=0,b=0,c=0;
        for(int i=0;i<10000;i++){
            double t=Plan.Delay(i/100.0,i/10000.0,2,5,120,1200);
            if(t==5)a++;else if(t>=120&&t<=1200)b++;else if(t==-1)c++;else throw new Exception();
        }
        if(a!=200||b!=500||c!=9300||Plan.Delay(0,0,0,0,6,6)!=-1||Plan.Delay(99,0,100,100,6,6)!=5||Plan.Delay(99,0,0,100,10,6)!=6)throw new Exception();
        var p=new Test(); Experience.Shoot(p); if(p.hits!=1)throw new Exception();
        Console.WriteLine("PASS "+a+" "+b+" "+c+" hits="+p.hits);
    }
}
