using System;
enum EBodyPart {Head}
enum EBodyPartColliderType {None,Eyes}
enum Kind {None,Bullet}
struct MongoID {public string Value; public MongoID(string s){Value=s;}}
class AggressorStats {public string Name{get;set;} public string MainProfileNickname{get;set;} public EBodyPartColliderType ColliderType{get;set;}}
class Stats {public AggressorStats Aggressor{get;set;}}
struct DamageInfo {public MongoID? SourceId;public float Damage; public Kind DamageType; public EBodyPartColliderType BodyPartColliderType;}
class Test {
    int hits;
    public void ApplyDamageInfo(DamageInfo d,EBodyPart part,EBodyPartColliderType zone,float absorbed){
        if(d.Damage!=1000||d.DamageType!=Kind.Bullet||zone!=EBodyPartColliderType.Eyes||d.BodyPartColliderType!=zone||absorbed!=0) throw new Exception();
        if(d.SourceId.Value.Value!="5a6086ea4f39f99cd479502f")throw new Exception("Ammo");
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
        var stats=new Stats();
        var player=new {Profile=new {Stats=new {Eft=stats}}};
        var rng=new Random(43);
        if(Experience.Nick("ttv_bob_ttv",rng)!="ttv_bob_ttv")throw new Exception();
        if(new System.Collections.Generic.HashSet<string>(Experience.Names).Count!=24)throw new Exception();
        foreach(var nick in Experience.Names){
            if(Experience.Nick(nick,rng)!=nick)throw new Exception(nick);
            Experience.Credit(player,nick,0);
            if(stats.Aggressor.Name!=nick||stats.Aggressor.MainProfileNickname!=nick||stats.Aggressor.ColliderType!=EBodyPartColliderType.Eyes)throw new Exception();
        }
        for(int i=0;i<5;i++)if(Experience.RoundIndex(Experience.Ammo[i],rng)!=i)throw new Exception();
        Console.WriteLine("24 names, 5 ammo options, nullable MongoID, Aggressor PASS");
        Console.WriteLine("PASS "+a+" "+b+" "+c+" hits="+p.hits);
    }
}
