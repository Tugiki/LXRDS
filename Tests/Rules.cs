using System;
using static Move;
using static Ability;

static Fighter New(Ability type) => new Fighter { health=10,maxHealth=10,critical=2,damage=1,shield=2,ability=type };
static Duel Test(Ability type) => new Duel { fighters=new[]{New(type),New(Heal)} };
static void Check(bool pass,string title)
{
    if(!pass) throw new Exception(title);
    Console.WriteLine("PASS " + title);
}
Check(!Duel.CanChoose(501) && Duel.CanChoose(500) && Duel.CanChoose(1) &&
      !Duel.CanChoose(0) && !Duel.CanChoose(-1),"500 ms clash boundaries");
var d=Test(Parry);
d.Resolve(Left,Right);
Check(d.fighters[0].health==9 && d.fighters[1].health==9,"normal damage");
d=Test(Parry);
for(int i=0;i<5;i++) d.Resolve(Left,Left);
Check(d.duration==500 && d.fighters[0].health==10,"clash floor");
d.Resolve(Skill,Up);
Check(d.duration==2000 && d.fighters[1].health==7 && d.fighters[0].health==10,"parry");
d.Resolve(Skill,Right); d.Resolve(Skill,Left);
Check(d.fighters[0].skillLock==1,"parry lock");
d=Test(Dodge);
d.Resolve(Skill,Right); d.Resolve(Left,Right);
Check(d.fighters[1].health==8 && d.fighters[0].health==9,"dodge critical");
for(int i=0;i<3;i++) d.Resolve(Skill,Right);
Check(d.fighters[0].skillLock==2,"dodge lock");
d=Test(Bash);
d.Resolve(Skill,Up);
Check(d.fighters[0].health==10 && d.fighters[1].health==8 && d.fighters[0].skillLock==2,"bash");
d=Test(Heal);
d.Resolve(None,Up); d.Resolve(None,Left); d.Resolve(None,Right); d.Resolve(Skill,None);
Check(d.fighters[0].health==9 && d.fighters[0].skillLock==2,"heal");
d=Test(Parry);
d.Resolve(Up,None); d.Resolve(Up,None); d.Resolve(Up,None);
Check(d.fighters[0].upLock==3 && d.fighters[1].health==6,"up lock");
d=Test(Parry);
for(int i=0;i<6;i++) d.Resolve(None,Skill);
Check(d.Finished && d.fighters[0].health==0,"inactivity");
Check(d.fighters[0].damageTaken==0,"no damage flash on timeout");
d=Test(Parry);
d.Resolve(Skill,Up);
Check(d.fighters[0].damageTaken==0 && d.fighters[1].damageTaken==3,"parry only hurts attacker");
d.Resolve(Left,Left);
Check(d.fighters[0].damageTaken==0 && d.fighters[1].damageTaken==0,"clash clears hit feedback");
d=Test(Dodge);
d.Resolve(Skill,Right);
Check(d.fighters[0].damageTaken==0,"no feedback on dodge");
d=Test(Heal);
d.fighters[0].health=5;
d.Resolve(Skill,Right);
Check(d.fighters[0].health==7 && d.fighters[0].damageTaken==1,"hit during healing");
