using System;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;

public static class Plan {
    public static double Delay(double roll,double time,int spawn,int late,int min,int max) {
        if(roll<spawn) return 5;
        if(roll>=Math.Min(100,spawn+late)) return -1;
        return Math.Min(min,max)+Math.Abs(max-min)*time;
    }
}

[BepInPlugin("stepin.onlineexperience","SPT Online Experience","0.1.1")]
public sealed class Experience : BepInEx.Unity.IL2CPP.BasePlugin {
    ConfigEntry<bool> enabledMod, test;
    ConfigEntry<int> spawn,late,min,max;
    readonly Random random=new Random();
    object raid;
    double due=-1;
    bool dry;
    Type games, worlds;
    DateTime next;
    const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static|BindingFlags.FlattenHierarchy;

    internal static Experience Current;
    static int Limit(int n,int low,int high){ return Math.Min(high,Math.Max(low,n)); }
    ConfigEntry<int> Number(string key,int value,int low,int high,string description) {
        return Config.Bind("Raid",key,value,description+" Range "+low+" to "+high+".");
    }
    public override void Load() {
        enabledMod=Config.Bind("General","Enabled",true,"Disable to cancel the pending shot.");
        test=Config.Bind("General","Dry run",true,"Log only. Enable before entering a raid.");
        spawn=Number("Spawn chance",2,0,100,"Percent at 5 seconds. Takes priority.");
        late=Number("Raid chance",5,0,100,"Additional percent. Total capped at 100.");
        min=Number("Earliest second",120,6,3600,"Earliest random shot.");
        max=Number("Latest second",1200,6,3600,"Latest random shot.");
        Current=this;
        Log.LogInfo("Online Experience 0.1.1 registered. Dry run = "+test.Value);
        AddComponent<Stepin.OnlineExperience.RaidClock>();
    }
    static Type Find(string name) {
        foreach(var a in AppDomain.CurrentDomain.GetAssemblies()) {
            Type t=a.GetType(name,false);
            if(t!=null) return t;
        }
        throw new TypeLoadException(name);
    }
    static object Read(object obj,string key) {
        if(obj==null) return null;
        Type t=obj as Type ?? obj.GetType();
        object target=obj is Type?null:obj;
        var p=t.GetProperty(key,Flags);
        if(p!=null) return p.GetValue(target,null);
        var f=t.GetField(key,Flags);
        return f==null?null:f.GetValue(target);
    }
    internal void Poll() {
        if(DateTime.UtcNow<next) return;
        next=DateTime.UtcNow.AddMilliseconds(100);
        try { Tick(); }
        catch(Exception ex) { due=-1; next=DateTime.UtcNow.AddSeconds(30); Log.LogError(ex); }
    }
    void Tick() {
        if(games==null) {
            var singleton=Find("Comfort.Common.Singleton`1");
            worlds=singleton.MakeGenericType(Find("EFT.GameWorld"));
            Type game;
            try { game=Find("EFT.AbstractGame"); } catch(TypeLoadException){game=Find("AbstractGame");}
            games=singleton.MakeGenericType(game);
            Log.LogInfo("Raid monitor ready");
        }
        object g=Read(games,"Instance");
        if(g==null) {raid=null; due=-1;return;}
        var key=Read(g,"Pointer")??g;
        if(!enabledMod.Value) { raid=key; due=-1; return; }
        if(object.Equals(key,raid) && due<0) return;
        var status=Read(g,"Status");
        if(status!=null && status.ToString()!="Started") return;
        var timer=Read(g,"GameTimer");
        if(timer==null || Convert.ToString(Read(timer,"Status"))=="Stopped") return;
        object elapsed=Read(timer,"PastTime");
        if(elapsed==null) return;
        double seconds=elapsed is TimeSpan ? ((TimeSpan)elapsed).TotalSeconds : Convert.ToDouble(Read(elapsed,"TotalSeconds"));
        if(seconds<=0) return;
        object player=Read(Read(worlds,"Instance"),"MainPlayer");
        if(player==null || !true.Equals(Read(Read(player,"ActiveHealthController"),"IsAlive"))) return;
        if(!object.Equals(key,raid)) {
            raid=key; due=-1;
            var side=Convert.ToString(Read(Read(Read(player,"Profile"),"Info"),"Side"));
            if(!side.Equals("Usec",StringComparison.OrdinalIgnoreCase) && !side.Equals("Bear",StringComparison.OrdinalIgnoreCase)) return;
            if(g.GetType().Assembly.GetName().Name.StartsWith("Fika",StringComparison.OrdinalIgnoreCase)
                || player.GetType().Assembly.GetName().Name.StartsWith("Fika",StringComparison.OrdinalIgnoreCase)
                || player.GetType().Name.Contains("Hideout")) return;
            dry=test.Value;
            due=Plan.Delay(random.NextDouble()*100,random.NextDouble(),Limit(spawn.Value,0,100),Limit(late.Value,0,100),Limit(min.Value,6,3600),Limit(max.Value,6,3600));
            if(dry) Log.LogInfo("Dry run: scheduled second = "+due+" (-1 means no shot)");
        }
        if(due<0 || seconds<due) return;
        due=-1;
        if(dry || test.Value) {Log.LogInfo("Dry run: Head, Eyes at "+seconds);return;}
        Shoot(player);
        Log.LogInfo("Head, Eyes submitted at "+seconds);
    }
    static void Set(object info,string key,object value,bool required) {
        var t=info.GetType();
        var f=t.GetField(key,Flags);
        var p=t.GetProperty(key,Flags);
        if(f==null && (p==null || !p.CanWrite)) {
            if(required) throw new MissingMemberException(t.Name,key);
            return;
        }
        var type=f!=null?f.FieldType:p.PropertyType;
        if(type.IsEnum) value=Enum.Parse(type,value.ToString());
        else value=Convert.ChangeType(value,type);
        if(f!=null) f.SetValue(info,value); else p.SetValue(info,value,null);
    }
    public static void Shoot(object player) {
        foreach(var m in player.GetType().GetMethods(Flags)) {
            if(m.Name!="ApplyDamageInfo") continue;
            var args=m.GetParameters();
            if(args.Length!=4 || args[1].ParameterType.Name!="EBodyPart" || args[2].ParameterType.Name!="EBodyPartColliderType") continue;
            var info=Activator.CreateInstance(args[0].ParameterType);
            Set(info,"DamageType","Bullet",true);
            Set(info,"Damage",1000f,true);
            Set(info,"BodyPartColliderType","Eyes",false);
            Set(info,"PenetrationPower",100f,false);
            m.Invoke(player,new object[]{info,Enum.Parse(args[1].ParameterType,"Head"),Enum.Parse(args[2].ParameterType,"Eyes"),0f});
            return;
        }
        throw new MissingMethodException("ApplyDamageInfo");
    }
}

namespace Stepin.OnlineExperience {
    public sealed class RaidClock : UnityEngine.MonoBehaviour {
        public RaidClock(IntPtr ptr) : base(ptr) {}
        public void Update() { if(Experience.Current!=null) Experience.Current.Poll(); }
    }
}
