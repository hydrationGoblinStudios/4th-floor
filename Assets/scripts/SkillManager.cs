using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static BattleManager;
using static UnityEngine.GraphicsBuffer;
public class SkillManager : MonoBehaviour
{
    public Sprite[] Icones;
    //statos base
    public int maxhp;
    public int hp;
    public int power;
    public int str;
    public int mag;
    public int dex;
    public int def;
    public int mdef;
    public int[] defenses;
    public int luck;
    public float speed;
    private float  PersistenciaSpeedbase;
    //flag de uso
    private bool espadaCurtaBoost = false;
    private bool arcodasorteboost = false;
    private bool livroarriscadoboost = false;
    private bool machadodeguerraboost = false;
    private bool TecnicaImprovisadaboost = false;
    private bool TecnicaMelhoradasboost = false;
    private bool TecnicaImprovisada3 = false;
    private bool presençainabalavel = false;
    private bool apostadoraboost = false;
    private bool vendavalboost = false;
    private bool lancadajustica1 = false;
    private bool lancadajustica2 = false;
    private bool lancadajustica3 = false;
    private bool frigidiboost = false;
    private bool poçãodevidause = false;
    private bool poçãodevidamaioruse = false;
    private bool elixirevigoranteuse = false;
    private bool poçãodevelocidadeuse = false;
    private bool poçãodeforçause = false;
    private bool moedamagicaactive = false;
    private bool machadocortadoboost = false;
    private int DanoAscendenteMeter = 0;
    private int concentraçãodefeiticeiroboost = 0;
    private int DisparodeGelohit;
    private int DisparodeGeloavoid;
    private int arcodarapidezboost;
    private int parfritboost;
    private int frigidistatsdef;
    private int frigidistatsmdef;
    private int Receptaculoamaldiçoadospeed;
    private int Receptaculoamaldiçoadopower;
    private int Ataqueinspiradorpower1;
    private int Ataqueinspiradorpower2;
    private int Ataqueinspiradorpower3;
    private int Ataqueinspiradorspeed1;
    private int Ataqueinspiradorspeed2;
    private int Ataqueinspiradorspeed3;
    private int poçãodeforçastacks;
    private int RitmoCritico;
    private bool MomentoCriticoProc;
    private bool AlmaSobrecarregada = false;
    private bool ArcoDeEliteProc;
    private bool PontaVitreaOn = false;
    private bool PotencialIrrestritoOn = false;

    public int currentDamageBonus;

    public bool isPoisoned;
    public int poisonStacks;
    public float Silenced;

    //Skills que ativam no Dano
    public int SkillProc(string skillName, UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {
        switch (skillName)
        {
            case "homer":
                Debug.Log(user.UnitName);
                StartCoroutine(IconPopup(user.Icon, "homer"));
                Debug.Log("simpon");
                return 10;

            case "Dano Ascendente":
                {
                    if (DanoAscendenteMeter == 3)
                    {
                        Debug.Log("dano ascendeu");
                        StartCoroutine(IconPopup(user.Icon, "Dano Ascendente"));
                        user.power += 1;
                        user.damagereduction += 1;
                        DanoAscendenteMeter = 0;
                    }
                    else
                    {
                        DanoAscendenteMeter += 1;
                    }

                }
                return 0;
            case "Poder Divino":
                return user.luck / 2;
            case "Poena":
                if (Random.Range(0, 101) <= user.dex){
                    if(user.Weapon.damageType == 0)
                    {
                    user.hp += user.Weapon.power + user.str;
                    }
                    else
                    {
                    user.hp += user.Weapon.power + user.mag;
                    }

                    return (user.power - target.defenses[user.Weapon.damageType]) / 4;
                }
                return 0;
            case "Bateria da Alma":
                if(user.position == 2)
                {
                    team[0].soul += 15 + (user.soulgain / 2);
                }
                if (user.position == 3)
                {
                    team[1].soul += 15 + (user.soulgain / 2);
                }
                return 0;
            case "Ataque Rápido":

                if (Random.Range(0, 101) <= user.dex)
                {
                    StartCoroutine(IconPopup(user.Icon, "Ataque Rápido"));
                    user.battleManager.QueueExtraAttack(user, target);
                }
                return 0;
            case "Ventania":             
                    StartCoroutine(IconPopup(user.Icon, "Ventania"));
                    user.battleManager.QueueExtraAttack(user, target);            
                return 0;
            case "Claymore":
                if(user.speed > target.speed)
                {
                    return user.currentDamage / 4;
                }
                return 0;
            case "Destroçar":

                if (Random.Range(0, 101) <= (int)(user.dex/3))
                {           
                return (int)(user.currentDamage/2) + target.defenses[user.Weapon.damageType];
                }
                return 0;
            case "Pancada":

                if (Random.Range(0, 101) <= user.dex)
                {
                    StartCoroutine(IconPopup(user.Icon, "Pancada"));
                    return (int)(user.def * 0.3);
                }
                else
                {
                    return 0;
                }

            case "Magia Destrutiva":

                if (Random.Range(0, 101) <= user.dex)
                {
                    StartCoroutine(IconPopup(user.Icon, "Magia Destrutiva"));
                    return (int)(user.mag * 0.4);
                }
                else
                {
                    return 0;
                }
            case "Besouro Empalado":
                user.mag += 4;
                target.mag -= 4;
                return 0;
            case "Mão do Afogado":
                user.soul += 10;
                target.soul -= 10;
                return 0;
            case "Lanca Perfurante":
                if(target.position != 3 && user.Weapon.weapontype == Item.Weapontype.Lance)
                {
                    StartCoroutine(IconPopup(user.Icon, "Lança Perfurante"));
                    enemyTeam[target.position].hp -= (user.power / 2) - target.defenses[user.Weapon.damageType];                   
                }
                return 0;
            case "Ritmo Crítico":
                if (RitmoCritico < 3)
                {
                    RitmoCritico++;
                }
                else
                {
                    StartCoroutine(RitmoCriticoBuff(user));
                }
                return 0;
            case "Machado Inquieto":
                if(user.Weapon.weapontype == Item.Weapontype.Axe)
                user.speed += 4;
                return 0;
            case "Ataque Defensivo":
                StartCoroutine(AtaqueDefensivoBuff(user));
                return 0;
            case "Aríete":
                StartCoroutine(ArieteDebuff(target));
                return 0;
            case "Precisão Mortal":

                int x = (int)(user.Weapon.hit + (user.dex * 3) + user.luck + user.hit - (target.speed * 2) - target.luck - target.avoid);
                x -= 100;
                if (x < 0)
                {
                    x = 0;
                }
                Debug.Log("x: " + x);
                int y = 0;

                if (user.Weapon.damageType == 0)
                {
                    y = user.Weapon.power + user.str;
                }
                else
                {
                    y = (int)(user.Weapon.power + user.mag);
                }
                Debug.Log("y: " + y);
                int z = y - target.defenses[user.Weapon.damageType];
                if (z < 1)
                {
                    z = 1;
                }
                Debug.Log("z: " + z);
                Debug.Log("pricisão mortal: "+(int)((float)z / 100 * x));
                return (int)((float)z / 100 * x);


            case "Espada Amaldiçoada":
                if (Random.Range (0,101) >= 66 - user.luck * 2)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Espadachim"));
                    user.hp -= user.power;
                    PostHealthChange(skillName,user, target, team, enemyTeam);
                    user.battleManager.HudUpdate();
                }
                return 0;
            case "Encantar Armas":
                StartCoroutine(IconPopup(user.Icon, "Encantar Armas"));
                if(user.Weapon.damageType == 0)
                {
                    return mag / 4;
                }
                return 0;
            case "Espada Maldita":
                target.maxhp -= 10;
                return 0;
            case "Lança Arcana":
                return (int)(target.maxhp/20);
            case "Ponto Focal":
                user.NextStrikeCrit = (int)(user.dex / 2) + user.crit + user.Weapon.crit - target.Weapon.critAvoid;
                return 0;
            case "Esmaga-Ossos":
                if(user.Weapon.weight == Item.WeaponWeight.Light)
                {
                    user.battleManager.currentHitBonus += 15;
                    user.NextStrikeCrit += 5;
                    return 3;
                }
                return 0;
            case "Olhos de Águia":
                user.sureShot = true;
                user.NextStrikeCrit += (int)(user.Weapon.hit + (user.dex * 3) + user.luck + user.hit);
                return 0;
            case "Pacificador":
                if(Random.Range(0, 101) >= (user.dex/4) + 5)
                {
                    target.hp = 1;
                    return target.maxhp;
                }
                return 0;

            case "Lança da Justiça":
                if (target.position == 1 && lancadajustica1 == false)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Soldado"));
                    lancadajustica1 = true;
                    return user.power += power / 4 + target.defenses[user.Weapon.damageType];
                }
                if (target.position == 2 && lancadajustica2 == false)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Soldado"));
                    lancadajustica2 = true;
                    return user.power += power / 4 + target.defenses[user.Weapon.damageType];
                }
                if (target.position == 3 && lancadajustica3 == false)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Soldado"));
                    lancadajustica3 = true;
                    return user.power += power / 4 + target.defenses[user.Weapon.damageType];
                }
                return 0;

            case "Livro Curativo":
                if (team[0].hp <= team[1].hp & team[0].hp <= team[2].hp && team[0].hp >0)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Feiticeiro"));
                    Debug.Log(team[0].hp + " hp slot 1");
                    team[0].hp += user.mag / 2 + 2;                   
                    Debug.Log(team[0].hp + " hp slot 1");
                }
                if (team[1].hp <= team[0].hp & team[1].hp <= team[2].hp && team[1].hp > 0)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Feiticeiro"));
                    Debug.Log(team[1].hp + " hp slot 2");
                    team[1].hp += user.mag / 2 + 2;
                    Debug.Log(team[1].hp + " hp slot 2");

                }
                if (team[2].hp <= team[1].hp & team[2].hp <= team[0].hp && team[2].hp > 0)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Feiticeiro"));
                    Debug.Log(team[2].hp + " hp slot 3");
                    team[2].hp += user.mag / 2 + 2;
                    Debug.Log(team[2].hp + " hp slot 3");
                }

                PostHealthChange(skillName, user, target, team, enemyTeam);
                user.battleManager.HudUpdate();

                return 0;

            case "Receptaculo Amaldiçoado":

                StartCoroutine(ReceptaculoAmaldiçoado(target));
                return 0;

            case "Ídolo Manchado":

                if (Random.Range(0, 101) <= user.luck)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                    target.soul -= 15;

                }

                return 0;
            case "Arco Arcano":
                StartCoroutine(ArcoMagicoBuff(user));
                return 0;
            case "Ignorar Armadura":
                if(user.hp >= user.maxhp * 0.9)
                {
                user.armorpen += 15;
                user.magicpen += 15;
                }
                return 0;
            case "Sobrecarregar Alma":

                if (user.soul >= user.maxsoul && !AlmaSobrecarregada)
                {
                    user.sureCrit = true;
                    user.sureShot = true;
                    AlmaSobrecarregada = true;
                    StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                    user.hit -= 10;
                    user.crit -= 10;
                }

                return 0;
            case "Insurgência Abissal ":

                if (user.soul >= user.maxsoul)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                    return (int)(user.currentDamage / 2);
                }

                return 0;

            case "Poção de Foco":
                if (poçãodeforçastacks >= 1)
                {
                    poçãodeforçastacks -= 1;
                    if (poçãodeforçastacks == 0)
                    {
                        StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                        user.power -= 5;
                    }
                }

                return 0;
            case "RitmoDaCacada2":
                target.soul -= 10;
                return 0;
            case "RitmoDaCacada3":
                user.soul += 10;
                return 0;
            case "Moeda Magica":
                if (moedamagicaactive == true)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                    moedamagicaactive = false;
                    return (int)(user.power * 0.75);
                    
                }
                else
                {
                    return 0;
                }

            case "Prego Enferrujado":
                target.dex -= 1;
                target.speed -= 1;

                return 0;

          
            case "Pólen Dourado":
                AddHealToLog(user, (int)((user.maxhp - user.hp) * 0.15));
                user.hp += (int) ((user.maxhp - user.hp) * 0.15);
                return 0;

            case "Empunhadeira Dupla":
                Debug.Log("empunhadeira");
                StartCoroutine(user.battleManager.ExtraAttack(user, target, DamageMultiplier: (int) 0.25));
                return 0;
            case "Empunhadeira Dupla Masterizada":
                Debug.Log("empunhadeira");
                StartCoroutine(user.battleManager.ExtraAttack(user, target, DamageMultiplier: (int)0.5));
                return 0;
            case "A Arte da Preparação":
                user.avoid += 4;
                return 0;
            case "Critico Rampante":

                user.crit += 2;

                return 0;
            case "Lamina Dancante":
                //todo
                //mano tem texto aparecendo em cima do proprio time e ta feio pra caralho
                if (Random.Range(0, 101) <= user.dex/2)
                {
                    int i = 0;
                    while(i <2)
                    {
                        foreach (UnitBehavior ub in user.battleManager.enemyTeam)
                        {
                            user.battleManager.QueueExtraAttack(user, ub, DamageMultiplier: (int)1);
                        }
                    i++;
                    }
                return - (user.power - target.defenses[user.Weapon.damageType]) / 2;
                }
                else
                {
                    return 0;
                }


            case "Disparo Obliterador":
                if (Random.Range(0, 101) <= user.dex / 2)
                {
                    user.sureShot = true;
                    return (int)((user.power - target.defenses[user.Weapon.damageType]) * 1.5);
                }
                else
                {
                    return 0;
                }
            case "Desprezo pelos Fracos":
                if (target.hp <= target.maxhp/2) 
                {
                    return user.power / 4;
                }
                else
                {

                    return 0;
                }
            case "Despedaçar Armadura":
                target.def -= 2;

                return 0;

            case "Debilitar Velocidade":

                StartCoroutine(PoçãodeVelocidade(target));

                return 0;

            case "Ídolo da Natureza":

                if (team[0].hp >= 1 && team[0].hp < team[1].hp && team[0].hp < team[2].hp)
                {
                    team[0].hp += team[0].hp/10;

                        foreach (string skill in team[0].skills)
                        {
                            PostHealthChange(skill, team[0], target, team, enemyTeam);
                        }                  
                }
                else if (team[1].hp >= 1 && team[1].hp < team[0].hp && team[1].hp < team[2].hp)
                {
                    team[1].hp += team[1].hp / 10;

                    foreach (string skill in team[1].skills)
                    {
                        PostHealthChange(skill, team[1], target, team, enemyTeam);
                    }
                }
                else if (team[2].hp >= 1 && team[2].hp < team[1].hp && team[2].hp < team[0].hp)
                {
                    team[2].hp += team[2].hp / 10;

                    foreach (string skill in team[2].skills)
                    {
                        PostHealthChange(skill, team[2], target, team, enemyTeam);
                    }
                }
                else
                {
                    return 9999;
                }

                return 0;
            case "Diário do Calígrafo":

                int halfOfSoulName = user.equipedSoul.Length/2;

                return halfOfSoulName;
            //todo venenos diferentes
            case "Lâmina da Víbora":
                target.SkillManager.poisonStacks += 1;
                if (!target.skills.Contains("Envenenado"))
                {
                target.skills.Add("Envenenado");
                    target.SkillManager.poisonStacks += 1;
                }
                return 0;

            case "Lança da Víbora":
                target.SkillManager.poisonStacks += 1;
                if (!target.skills.Contains("Envenenado"))
                {
                    target.skills.Add("Envenenado");
                    target.SkillManager.poisonStacks += 1;

                }
                return 0;
            case "Alabarda da Víbora":
                target.SkillManager.poisonStacks += 1;
                if (!target.skills.Contains("Envenenado"))
                {
                    target.skills.Add("Envenenado");
                    target.SkillManager.poisonStacks += 1;
                }
                return 0;
            case "Arco da Víbora":
                target.SkillManager.poisonStacks += 1;
                if (!target.skills.Contains("Envenenado"))
                {
                    target.skills.Add("Envenenado");
                    target.SkillManager.poisonStacks += 3;
                }
                return 0;
            case "Espada Arcana":
                if(user.mag > target.mag)
                {
                    return 5;
                }
                return 0;
            case "Armas Arcânas":
                return 5;
            case "Vinculo de Vida":
                if(user.Weapon.weapontype == Item.Weapontype.Receptacle)
                {
                    if (team[0].hp >= 1 && team[0].hp < team[1].hp && team[0].hp < team[2].hp)
                    {
                        team[0].hp += (int)(user.currentDamage / 3);
                        foreach (string skill in team[0].skills)
                        {
                            PostHealthChange(skill, team[0], target, team, enemyTeam);
                        }
                    }
                    else if (team[1].hp >= 1 && team[1].hp < team[0].hp && team[1].hp < team[2].hp)
                    {
                        team[1].hp += (int)(user.currentDamage / 3);
                        foreach (string skill in team[1].skills)
                        {
                            PostHealthChange(skill, team[1], target, team, enemyTeam);
                        }
                    }
                    else if (team[2].hp >= 1 && team[2].hp < team[1].hp && team[2].hp < team[0].hp)
                    {
                        team[2].hp += (int)(user.currentDamage / 3);
                        foreach (string skill in team[2].skills)
                        {
                            PostHealthChange(skill, team[2], target, team, enemyTeam);
                        }
                    }
                }
                return 0;
            default: return 0;



        }

    }

    //skills que procam dps de um crit
    public int CritProc(string skillName, UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {
        switch (skillName)
        {
            case "Corta-Olhos":
                int bonus = 0;
                if (user.Weapon.damageType == 0)
                {
                    user.Weapon.power += (user.Weapon.power + user.str) /2;
                }
                else
                {
                    user.Weapon.power += (user.Weapon.power + user.mag) / 2;
                }
                return bonus;

            case "Arco do Sicário":
             int i =  (int)(target.def/4);
                return i;
            case "Bênção de luz":
                foreach (UnitBehavior ub in team)
                {
                    ub.hp += user.mag * 2;
                    foreach (string skill in ub.skills)
                    {
                        user.SkillManager.PostHealthChange(skill, ub, target, team, enemyTeam);
                    }
                }
                return 0;
            default: return 0;
        }
    }

    //pos alma
    public int PostSoulProc(string skillName, UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {
        switch (skillName)
        {
            case "Apostadora":

                if (Random.Range(0, 101) <= user.luck + 7 && apostadoraboost == false)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Guerreiro"));
                    user.hit += 77;
                    apostadoraboost = true;
                }
                return 0;

            case "Arco da Rapidez":

                StartCoroutine(IconPopup(user.Icon, "Icone_Arqueiro"));
                StartCoroutine(ArcodaRapidez(user));
                return 0;

            case "Moeda Magica":
                moedamagicaactive = true;

                return 0;
            case "Alma Humana":
                user.power = (int)(user.power * 1.1);

                return 0;
            case "Alma Humana+":
                user.power = (int)(user.power * 1.1);
                foreach (UnitBehavior ub in team)
                {
                    ub.speed += 10;
                    ub.luck += 10;
                    ub.dex += 10;
                }
                return 0;
            case "Mestre da Alma":
                StartCoroutine(MestreDaAlmaBuff(user));
                return 0;
            case "Tomo Apoteótico":
                StartCoroutine(IconPopup(user.Icon, "Icone_Feiticeiro"));
                user.power += 2;

                return 0;
            case "Ataque Defensivo":
                StartCoroutine(AtaqueDefensivoBuff2(user));
                return 0;

            default: return 0;
        }
    }
    //inicio da batalha
    public int MatchStartProc(string skillName, UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {

        switch (skillName)
        {
            case "Encantamento":

                StartCoroutine(IconPopup(user.Icon, "Encantamento"));

                if (user.position == 2)
                {

                    if ((int)(team[0].speed * 0.15) <= 1)
                    {
                        team[0].speed += 1;
                    }
                    else
                    {
                        team[0].speed += (int)(team[0].speed * 0.15);
                    }


                }
                if (user.position == 3)
                {
                    if ((int)(team[1].speed * 0.15) <= 1)
                    {
                        team[1].speed += 1;
                    }
                    else
                    {
                        team[1].speed += (int)(team[1].speed * 0.15);
                    }
                }
                return 0;

            case "Maldição":

                StartCoroutine(IconPopup(user.Icon, "Maldição"));
                if (user.position == 1)
                {
                    if ((int)(enemyTeam[0].speed * 0.15) <= 1)
                    {
                        team[0].speed += 1;
                    }
                    else
                    {
                        enemyTeam[0].speed += (int)(enemyTeam[0].speed * 0.15);
                    }
                }
                if (user.position == 2)
                {
                    if ((int)(enemyTeam[0].speed * 0.15) <= 1)
                    {
                        team[1].speed += 1;
                    }
                    else
                    {
                        enemyTeam[1].speed += (int)(enemyTeam[1].speed * 0.15);
                    }
                }
                if (user.position == 3)
                {
                    if ((int)(enemyTeam[2].speed * 0.15) <= 1)
                    {
                        team[2].speed += 1;
                    }
                    else
                    {
                        enemyTeam[2].speed += (int)(enemyTeam[2].speed * 0.15);
                    }
                }

                return 0;
            case "Alma Humana":
                user.soulgain += (int)((15 + user.soulgain)/4);

                return 0;
            case "Acrobata":
                if(user.position == 1)
                {
                    user.lifesteal += (float)0.25;
                    user.def += 10;
                    user.mdef += 10;
                    user.speed += 10;
                }

                return 0;
            case "Arco de Infantaria":
                user.armorpen += 15;
                user.target = "Arco de Infantaria";


                return 0;
            case "Afiar Sensos":
                user.avoid += 15;

                return 0;
            case "Mente Sublime":
                user.soulgain += 5;

                return 0;
            case "Besta Reforçada":
                user.armorpen += 15;

                return 0;
            case "Insurgência Abissal":
                user.maxsoul += user.maxsoul / 4;
                    return 0;
            case "Zweinhander":
                user.flatDamageSoulGain += 10;

                return 0;
            case "Lingua de porco":
                user.str += maxhp/50;

                return 0;
            case "Pé de coelho":
                user.luck += 6;

                return 0;
            case "Rompe-Cercos":
                user.def += def/5;

                return 0;
            case "Ponta vítrea":
                PontaVitreaOn = true;
                user.hit += 10;
                user.crit += 5;
                user.Weapon.power += 3;
                return 0;
            case "Potencial Irrestrito":
                PotencialIrrestritoOn = true;
                user.crit += 20;
                return 0;
            case "Presença Poderosa":
                foreach(UnitBehavior ub in team)
                {
                    ub.str += (int)(ub.str * 0.15);
                    ub.speed += (int)(ub.speed * 0.15);
                    ub.mag += (int)(ub.mag * 0.15);
                }

                return 0;
            case "Escudo Divino":
                user.damagereduction += user.luck/3;

                return 0;
            case "Contra-Feitiço":
                enemyTeam[0].SkillManager.Silenced += 20;
                enemyTeam[1].SkillManager.Silenced += 20;
                enemyTeam[2].SkillManager.Silenced += 20;

                return 0;
            case "Ascenção":
                StartCoroutine(AscençãoBuff(user));

                return 0;
            case "Fios Dourados":
                StartCoroutine(FiosDouradosTimer(user,target,team,enemyTeam));

                return 0;
            case "Sabre Divino":
                StartCoroutine(SabreDivinoTimer(user,target,team,enemyTeam));

                return 0;
            case "Arma de Renome":
                foreach(UnitBehavior ub in enemyTeam)
                {
                    ub.skills.Add("alvo arma de renome");
                }
                return 0;
            case "Suborno":
                user.str -= 3;
                user.mag -= 3;
                user.def -= 3;
                user.mdef -= 3;
                user.dex -= 3;
                user.luck -= 3;
                user.speed -= 3;
                return 0;
            case "Ritmo da Caçada":
                StartCoroutine(RitmoDaCacadaBuff(user));
                return 0;
            case "Luta Justa":
                user.avoid -= 100;
                user.damagereduction += 12;
                return 0;
            case "Abater os Porcos":
                StartCoroutine(AbaterosPorcosBuff(user));
                return 0;
            case "Perfura-Aço":
                user.armorpen += 25;
                return 0;
            case "Magia Maligna":
                if (user.position == 2)
                {
                    user.speed += (int)(team[0].speed * 0.15);
                    team[0].speed -= (int)(team[0].speed * 0.15);
                    user.mag += (int)(team[0].mag * 0.15);
                    team[0].mag -= (int)(team[0].mag * 0.15);
                }
                if (user.position == 3)
                {
                    user.speed += (int)(team[0].speed * 0.15);
                    team[0].speed -= (int)(team[0].speed * 0.15);
                    user.mag += (int)(team[0].mag * 0.15);
                    team[0].mag -= (int)(team[0].mag * 0.15);
                }
                return 0;
            case "Perverso":
                if (user.position == 2)
                {
                    user.speed += (int)(team[0].speed * 0.15);
                    team[0].speed -= (int)(team[0].speed * 0.15);
                    user.mag += (int)(team[0].mag * 0.15);
                    team[0].mag -= (int)(team[0].mag * 0.15);
                }
                if (user.position == 3)
                {
                    user.speed += (int)(team[0].speed * 0.15);
                    team[0].speed -= (int)(team[0].speed * 0.15);
                    user.mag += (int)(team[0].mag * 0.15);
                    team[0].mag -= (int)(team[0].mag * 0.15);
                }
                return 0;
            case "Sacrifício Arriscado":
                user.hp = (int)(user.hp * 0.65);
                user.mag = (int)(user.mag * 1.25);
                return 0;
            case "Potencializar Receptáculo":
                if(user.Weapon.weapontype == Item.Weapontype.Receptacle)
                {
                    user.magicpen += 25;
                }
                return 0;
            case "Conhecimento da Alma":
                user.soulgain += 5;
                return 0;
            case "Mestre da Alma":
                user.soulgain += 10;
                return 0;
            case "Poder dos Livros":
                user.maxsoul -= user.maxsoul/5;
                return 0;
            case "Leitura Rápida":
                 if (user.Weapon.weapontype == Item.Weapontype.Tome)
                {
                    user.speed += speed / 5;
                        user.crit += 10;
                }
                return 0;
            case "Espada Curta":
                if (!espadaCurtaBoost)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Espadachim"));
                    Debug.Log("boost");
                    user.avoid += 15;
                    espadaCurtaBoost = true;
                }
                return 0;
            case "Cura":
                StartCoroutine(CuraTimer(user, target, team, enemyTeam));
                return 0;
            case "Salvação":
                StartCoroutine(SalvacaoTimer(user, target, team, enemyTeam));
                return 0;
            case "Arco da Sorte":

                if (!arcodasorteboost & Random.Range(0, 101) <= user.luck)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Arqueiro"));
                    user.power += 7;
                    user.hit += 7;
                    user.crit += 7;
                    arcodasorteboost = true;
                }
                return 0;

            case "Aura De Regeneração":
                StartCoroutine(AuraDeRegeneraçãoTimer(user,target,team,enemyTeam));
                return 0;
            case "Aura Poderosa":
                foreach (UnitBehavior ub in team)
                {
                    ub.str += ub.str / 10;
                    ub.mag += ub.mag / 10;
                }
                StartCoroutine(AuraPoderosaTimer(user, target, team, enemyTeam));
                return 0;
            case "Machado Cortado":

                if (user.hp >= user.maxhp * 0.8 & machadocortadoboost == false)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Guerreiro"));
                    user.hit += 20;
                    user.crit += 10;
                    machadocortadoboost = true;
                }
                return 0;

            case "Arco da Elite":
                if(user.Weapon.weapontype == Item.Weapontype.Bow)
                {
                user.armorpen += 30;
                user.def += (int) (def *0.3);
                    user.hit += 10;
                    user.crit += 10;
                }
                return 0;
            case "Lança Sedenta":
                if (user.Weapon.weapontype == Item.Weapontype.Lance)
                {
                    user.Weapon.power += (int)((user.Weapon.power + user.str)*0.15);
                    user.def += (int)(def * 0.15);
                    user.speed += (int)(speed * 0.15);
                    user.dex += (int)(dex * 0.15);
                }
                return 0;
            case "Armas Magicas":
                user.Weapon.damageType = 2;
                return 0;
            case "Armas Arcânas":
                user.Weapon.damageType = 2;
                return 0;
            case "Iceberg":
                user.speed -= 20;
                if(user.speed >1)
                {
                    user.speed = 1;
                }
                user.maxhp += 130;
                user.def += 13;
                user.mdef += 13;
                return 0;
            case "Penetrar Defesas":
                user.armorpen += 25;
                user.magicpen += 25;
                return 0;
            case "Ignorar Armadura":
                user.armorpen += 35;
                user.magicpen += 35;
                return 0;
            case "Concentração de Feiticeiro":

                if (user.hp == user.maxhp)
                {
                    StartCoroutine(IconPopup(user.Icon, "Concentração de Feiticeiro"));
                    concentraçãodefeiticeiroboost = (int)(user.mag * 0.15);
                    user.mag += (int)(user.mag * 0.15);
;
                }
                return 0;

            case "Livro Arriscado":
                {
                    if (!livroarriscadoboost)
                    {
                        StartCoroutine(IconPopup(user.Icon, "Icone_Feiticeiro"));
                        user.soulgain += 5;
                        livroarriscadoboost = true;
                    }


                    return 0;

                }

            case "Machado de Guerra":
                {
                    if (!machadodeguerraboost)
                    {
                        StartCoroutine(IconPopup(user.Icon, "Icone_Guerreiro"));
                        user.speed -= (float)(user.speed * 0.25);
                        machadodeguerraboost = true;
                    }
                }
                return 0;
            case "Machado Sangrento":
                if (user.Weapon.weapontype == Item.Weapontype.Axe)
                {
                    user.lifesteal += (float)0.15;
                }
                return 0;
            case "Come-Carne":

                    user.lifesteal += (float)0.15;
                
                return 0;
            case "MotivaçãoForcada":
                StartCoroutine(IconPopup(user.Icon, "Icone_Guerreiro"));
                if (user.Weapon.damageType == 0)
                {
                    user.Weapon.power += (user.Weapon.power + user.str) / 5;
                }
                else
                {
                    user.Weapon.power += (user.Weapon.power + user.mag) / 5;
                }
                return 0;
            case "Foco":
                {
                    StartCoroutine(IconPopup(user.Icon, "Foco"));
                    StartCoroutine(Foco(user));
                }
                return 0;

            case "Durão":
                {
                    StartCoroutine(IconPopup(user.Icon, "Durão"));
                    user.maxhp += user.maxhp / 4;
                    user.hp += user.hp / 4;
                }
                return 0;

            case "Sabedoria Arcana":
                {
                    StartCoroutine(IconPopup(user.Icon, "Sabedoria Arcana"));
                    user.expmarkplier += (float)0.25;
                }
                return 0;
            case "Lutador Versátil":

                StartCoroutine(IconPopup(user.Icon, "Lutador Versátil"));

                if (user.position == 1 || user.position == 2)
                {
                    user.damagereduction += 3;

                }
                if (user.position == 3)
                {
                    user.Weapon.power += 3;
                }

                return 0;

            case "Técnica Improvisada":


                StartCoroutine(IconPopup(user.Icon, "Técnica Improvisada"));

                if (user.position == 1 & user.hp <= user.maxhp / 2)
                {
                    user.hit += 20;
                    user.avoid += 20;

                }

                if (user.position == 2)
                {
                    user.power += 2;
                    user.def += 2;
                    user.mdef += 2;
                }

                if (user.position == 3 & user.hp >= user.maxhp * 0.9)
                {
                    user.power += 5;
                    user.crit += 5;
                }

                return 0;
            case "Metamorfo":


                StartCoroutine(IconPopup(user.Icon, "Metamorfo"));

                if (user.position == 1)
                {
                    user.Weapon.power += (user.Weapon.power + user.str)/5;
                    user.maxhp += maxhp/5;
                    user.def -= def/5;
                    user.mdef -= mdef/5;
                }

                if (user.position == 2)
                {
                    user.maxhp += maxhp / 10;
                    user.Weapon.power += (user.Weapon.power + user.str) / 20;
                }

                if (user.position == 3)
                {
                    user.maxhp -= maxhp / 4;
                    user.speed += speed/5;
                    user.Weapon.power += (user.Weapon.power + user.str) / 4;
                }

                return 0;
            case "Técnica Melhorada":


                StartCoroutine(IconPopup(user.Icon, "Técnica Melhorada"));

              

                if (user.position == 2)
                {
                    user.str += 3;
                    user.speed += 3;
                    user.def += 3;
                    user.dex += 3;
                    user.mag += 3;
                    user.mdef += 3;
                    user.luck += 3;
                }

                if (user.position == 3 & user.hp >= user.maxhp * 0.9)
                {
                    user.crit += 25;
                }

                return 0;

            case "Indestrutível":

                StartCoroutine(IconPopup(user.Icon, "Icone_Guerreiro"));
                user.damagereduction += 3;
                StartCoroutine(Indestrutivel(user));
                return 0;

            case "Parfrit":

                StartCoroutine(IconPopup(user.Icon, "Icone_Arqueiro"));

                parfritboost = user.dex;
                if (parfritboost >= 23)
                {
                    parfritboost = 23;
                }
                user.power += parfritboost;
                return 0;

            case "Arco do Gigante":

                StartCoroutine(IconPopup(user.Icon, "Icone_Arqueiro"));
                user.maxhp += user.maxhp / 2;
                return 0;

            case "Elixir Espiritual":

                StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                user.soul += (int)(user.maxsoul * 0.15);
                ConsumeItem("Elixir Espiritual", user);
                return 0;
            case "Elixir Espiritual Maior":

                StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                user.soul += (int)(user.maxsoul * 0.25);
                ConsumeItem("Elixir Espiritual Maior", user);
                return 0;

            case "Elixir Fortificante":

                StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                user.power += 5;
                poçãodeforçastacks = 2;
                poçãodeforçause = true;
                ConsumeItem("Elixir Fortificante", user);

                return 0;

            case "Elixir da Rapidez":

                StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                StartCoroutine(PoçãodeVelocidade(user));
                poçãodevelocidadeuse = true;
                ConsumeItem("Elixir Rapidez", user);

                return 0;

            case "Anel Vampírico":

                StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                user.lifesteal += (int) 0.1;
                return 0;

            case "Anel do Pacto Real":

                StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                user.maxhp += user.maxhp / 5;
                user.luck += user.luck / 5;
                user.speed += user.speed / 5;

                return 0;

            case "Língua de Porco":

                StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));

                user.str += (int) (user.maxhp * 0.02);

                return 0;

            case "Lâmina Fulgurante":

                StartCoroutine(IconPopup(user.Icon, "Icone_Espadachim"));
                user.def += user.str / 3;
                user.mdef += user.mag / 3;

                return 0;

            case "Maestria da Posição 1":

                if (user.position == 1)
                {
                    StartCoroutine(IconPopup(user.Icon, "Maestria da Posição 1"));
                    user.damagereduction += 3;


                    
                }

                return 0;

            case "Maestria da Posição 2":

                if (user.position == 2)
                {
                    StartCoroutine(IconPopup(user.Icon, "Maestria da Posição 2"));
                    user.avoid += 15;
                    user.hit += 15;


                }

                return 0;

            case "Maestria da Posição 3":

                if (user.position == 3)
                {
                    StartCoroutine(IconPopup(user.Icon, "Maestria da Posição 3"));
                    user.power += 3;
                 


                }

                return 0;
            case "Machadinha Certeira":

                if (user.position == 3)
                {
                    StartCoroutine(IconPopup(user.Icon, "Maestria da Posição 3"));
                    user.power += 3;
                    user.hit += 15;
                    user.crit += 5;
                }

                return 0;
            case "Começo Afortunado":

                StartCoroutine(IconPopup(user.Icon, "Começo Afortunado"));
                user.soul += 15;
                StartCoroutine(ComeçoAfortunado(user));
                

                return 0;

            case "Gênio":

                StartCoroutine(IconPopup(user.Icon, "Gênio"));
                user.expmarkplier += (float) 0.25;

                user.maxhp -= user.maxhp / 5;
                user.str -= user.str / 5;
                user.mag -= user.mag / 5;
                user.dex -= user.dex / 5;
                user.speed -= user.speed / 5;
                user.def -= user.def / 5;
                user.mdef -= user.mdef / 5;
                user.luck -= user.luck / 5;

                return 0;

            case "Azar Contagiante":

                StartCoroutine(IconPopup(user.Icon, "Azar Contagiante"));
                user.luck -= 15;

                enemyTeam[0].luck -= 10;
                enemyTeam[1].luck -= 10;
                enemyTeam[2].luck -= 10;


                return 0;


            case "Ídolo Quebrado":
                StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                user.lifesteal += (int) 0.35;
                user.soulgain *= 0;

                return 0;

            case "Negar Fraqueza":
                 
                List<float> Status = new List<float>() {user.str, user.mag , user.def , user.mdef , user.dex , user.luck };
                Status.Sort();
                Status[0] += (int) (Status[0] * 0.25);

                return 0;

            case "Poder Híbrido":

                user.str += (int) (mag * 0.2);
                user.mag += (int)(str * 0.2);

                return 0;


            case "Mestre da Flecha":

                if (user.Weapon.weapontype == Item.Weapontype.Bow)
                {
                    user.crit += 10;
                    user.hit += 20;
                    user.power += 5;
                }


                return 0;
            case "Sacrifício Supremo":

                if (user.Weapon.weapontype == Item.Weapontype.Receptacle)
                {
                    user.magicpen += 25;
                }


                return 0;

            case "Estudo de Batalha":
                
                StartCoroutine(EstudodeBatalha(user));
                

                return 0;
            case "Mestre de Batalha":

                StartCoroutine(MestredeBatalha(user));


                return 0;
            case "Livro de bolso":

                user.avoid += 15;

                return 0;
            case "Coração de Dragão":

                user.lifesteal += (float)0.25;

                return 0;
            case "Capítulo Perdido":

                speed += user.speed/3;

                return 0;
            case "Finalizador":

                StartCoroutine(Finalizador(user));

                return 0;
            case "Momento Critico":
                if(!MomentoCriticoProc && user.hp <= user.maxhp / 2)
                {
                    StartCoroutine(MomentoCriticoBuff(user));
                }
                return 0;

            //Skills de preparo
            case "Golpe sujo":
                if (user.position == 1)
                {
                    user.battleManager.PlayerBar += 100;
                }
                else if(user.position == 2)
                {
                    user.battleManager.PlayerBar2 += 100;
                }
                else
                {
                    user.battleManager.PlayerBar3 += 100;
                }

                return 0;

            case "Força de Vontade Aumentada":
                user.damageSoulGain += (float)0.2;
                return 0;

            case "Reforcar Armadura":
                StartCoroutine(ReforçarArmadura(user));
                return 0;
            case "Objeto Imóvel":
                StartCoroutine(ObjetoImovel(user));
                return 0;
            case "Reforcar Dano":
                if (user.Weapon.damageType == 0)
                {
                    user.Weapon.power += (user.Weapon.power + user.str) / 5;
                }
                else
                {
                    user.Weapon.power += (user.Weapon.power + user.mag) / 5;
                }
                return 0;
            case "Hyperbole De Atributos":
                List<int> AllStats = new() {user.str, user.mag, user.dex, (int)user.speed, user.def, user.mdef, user.luck };
                AllStats.Sort();
                AllStats[0] = (int)(AllStats[0] * 0.75);
                AllStats[6] = (int)(AllStats[6] * 1.25);
                return 0;
            case "Carregar Alma":
                user.soul += user.maxsoul / 2;
                return 0;
            case "Magia Versátil":
                if (user.position == 1)
                {
                    user.lifesteal +=  (float)0.2;
                }
                if (user.position == 2)
                {
                    user.speed += speed/5;
                }
                if (user.position == 3)
                {
                    user.str += str / 5;
                    user.mag += mag / 5;
                }
                return 0;

            case "Expertise em Espadas":
                if(user.Weapon.weight == Item.WeaponWeight.Light)
                {
                    power += 6;
                }
                if (user.Weapon.weight == Item.WeaponWeight.Medium)
                {
                    user.lifesteal += (float)0.2;
                }
                if (user.Weapon.weight == Item.WeaponWeight.Heavy)
                {
                    user.crit += 20;
                    user.hit += 20;
                }
                return 0;
            case "Encantamento Benevolente":
                StartCoroutine(EncantamentoBenevolente(user));
                return 0;

            case "Encantamento Malevolente":
                StartCoroutine(EncantamentoMalevolente(user));
                return 0;

            case "Sede de Sangue":
                user.lifesteal =+ (float) 0.25;
                return 0;
            case "Lunatico":
                user.Pendure = true;
                user.lifesteal =+(float)0.4;
                return 0;
            case "Alma Inabalável":
                user.Pendure = true;
                return 0;
            case "Ataque Descuidado":
                user.str += user.str / 5;
                user.crit += 10;
                user.hit -= 15;
                user.avoid -= 15;

                return 0;

            default: return 0;

        }
    }

    //as almas
    public int SoulProc(string SoulName, UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {
        switch (SoulName)
        {
           
            case "Golpe Focado":

                StartCoroutine(IconPopup(user.Icon, "Golpe Focado"));

                //if attack = Crit {user.hp += user.power/5}

                return user.power / 2;
            case "Alma Potencializada":

                StartCoroutine(IconPopup(user.Icon, "Alma Potencializada"));

                //if attack = Crit {user.hp += user.power/5}

                return user.currentDamage / 5;

            case "Tiro Certeiro":

                StartCoroutine(IconPopup(user.Icon, "Tiro Certeiro"));
                Debug.Log("Tiro Certeirado");
                user.sureShot = true;

                return user.power / 2;


            case "Trovoada":

                StartCoroutine(IconPopup(user.Icon, "Trovoada"));
                return (int)(target.maxhp * 0.25) - power;

            case "Ataque Venenoso":

                StartCoroutine(IconPopup(user.Icon, "Placeholder, não tem veneno"));
                return 20;
            case "Corta Garganta":

                StartCoroutine(IconPopup(user.Icon, "Placeholder, não tem silencio"));
                return 20;

            case "Castigo Divino":
                user.maxhp += (int)((user.maxhp * user.luck / 2)/100) ;
                StartCoroutine(IconPopup(user.Icon, "Castigo Divino"));
                return user.power /2;
            case "Disparo de Gelo":

                StartCoroutine(IconPopup(user.Icon, "Disparo de Gelo"));
                StartCoroutine(DisparodeGelo(user, target));

                return 0;

            case "Golpe Atordoante":

                StartCoroutine(IconPopup(user.Icon, "Golpe Atordoante"));
                // todo stun
                target.soul -= 30;

                return user.power + user.power/10;

            case "Atacar com Tudo":

                StartCoroutine(IconPopup(user.Icon, "Atacar com Tudo"));

                target.soul -= 30;

                return user.power / 2;
            case "Ataque Inspirador":

                StartCoroutine(IconPopup(user.Icon, "Disparo de Gelo"));
                StartCoroutine(AtaqueInspirador(team));

                return user.power / 4;
            case "Vingança":

                StartCoroutine(IconPopup(user.Icon, "Vingança"));
                return (int)((user.maxhp - user.hp)/3);


            case "Lamina d’Alma":

                StartCoroutine(IconPopup(user.Icon, "Lamina d’Alma"));
                target.soul -= 25;
                user.soul += 25;

                return user.power / 2;
            case "Genki Dama":

                StartCoroutine(IconPopup(user.Icon, "Goku"));
                return (team[0].mag + team[1].mag + team[2].mag) * 2;
            case "Chamado da Alma":
                StartCoroutine(IconPopup(user.Icon, "Chamado da Alma"));

                int r = Random.Range(0, 7);
                switch (r)
                {
                    case 0: user.str += 3; break;
                    case 1: user.mag += 3; break;
                    case 2: user.def += 3; break;
                    case 3: user.mdef += 3; break;
                    case 4: user.speed += 3; break;
                    case 5: user.dex += 3; break;
                    case 6: user.luck += 3; break;
                    default: break;

                }
                return 0;
            case "Roubo":
                StartCoroutine(IconPopup(user.Icon, "Roubo"));

                target.str -= 4; user.str += 4;
                target.def -= 4; user.def += 4;
                target.mdef -= 4; user.mdef += 4;
                target.dex -= 4; user.dex += 4;
                target.speed -= 4; user.speed += 4;
                target.luck -= 4; user.luck += 4;
                target.mag -= 4; user.mag += 4;
                return 0;
            case "Flecha Flamejante":
                StartCoroutine(IconPopup(user.Icon, "Flecha Flamejante"));
                return user.power/2 + user.def/2;
            case "Perfurar":
                StartCoroutine(IconPopup(user.Icon, "Perfurar"));
                StartCoroutine(PerfurarDebuff(target));
                return user.power / 2;
            case "Ataque Rapido":
                StartCoroutine(IconPopup(user.Icon, "Flecha Flamejante"));
                return user.power / 4;
            default: return 0;
        }
    }

    public int MissProc(string skillName, UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {
        switch (skillName)
        {
            case "Ritmo Crítico":
                RitmoCritico = 0;
                return 0;

            default: return 0;
        }

    }

    public int PostHealthChange(string skillName, UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {
        switch (skillName)
        {
            case "Técnica Improvisada":

                if (user.position == 1 & user.hp <= user.maxhp / 2 & !TecnicaImprovisadaboost)
                {
                    StartCoroutine(IconPopup(user.Icon, "Tecnica Improvisada"));
                    user.hit += 20;
                    user.avoid += 20;
                    TecnicaImprovisadaboost = true;

                }

                if (user.position == 1 & user.hp > user.maxhp / 2 & TecnicaImprovisadaboost)
                {
                    StartCoroutine(IconPopup(user.Icon, "Tecnica Improvisada"));
                    user.hit -= 20;
                    user.avoid -= 20;
                    TecnicaImprovisadaboost = false;

                }

                if (user.position == 3 & user.hp <= user.maxhp * 0.9 & TecnicaImprovisada3)
                {
                    StartCoroutine(IconPopup(user.Icon, "Tecnica Improvisada"));
                    user.power -= 5;
                    user.crit -= 5;
                    TecnicaImprovisada3 = true;
                }
                return 0;
            case "Técnica Melhorada":

                if (user.position == 1 & user.hp <= user.maxhp / 2 & !TecnicaMelhoradasboost)
                {
                    StartCoroutine(IconPopup(user.Icon, "Tecnica Melhorada"));
                    user.lifesteal += 25;
                    user.Weapon.power += 5;
                    TecnicaMelhoradasboost = true;

                }

                if (user.position == 1 & user.hp > user.maxhp / 2 & TecnicaMelhoradasboost)
                {
                    StartCoroutine(IconPopup(user.Icon, "Tecnica Melhorada"));
                    user.lifesteal -= 25;
                    user.Weapon.power -= 5;
                    TecnicaMelhoradasboost = false;

                }

                if (user.position == 3 & user.hp <= user.maxhp * 0.9 & TecnicaImprovisada3)
                {
                    StartCoroutine(IconPopup(user.Icon, "Tecnica Melhorada"));
                    user.crit -= 25;
                    TecnicaMelhoradasboost = true;
                }
                return 0;
            case "Machado Cortado":

                if (user.hp < user.maxhp * 0.8 & machadocortadoboost == true)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Guerreiro"));
                    user.hit -= 20;
                    user.crit -= 10;
                    machadocortadoboost = false;
                }

                return 0;
            case "Ripostar":

                //todo jogar esse codigo inteiro fora e começar do 0 q não ta funcionando nem um pouco

                user.battleManager.QueueExtraAttack(user,target);
                return 0;


            case "Presença Inabalável":

                if (user.hp < user.maxhp * 0.5 & !presençainabalavel)
                {
                    StartCoroutine(IconPopup(user.Icon, "Presença Inabalável"));
                    user.def += user.def / 5;
                    user.mdef += user.mdef / 5;
                    presençainabalavel = true;

                }
                if (user.hp > user.maxhp * 0.5 & presençainabalavel)
                {
                    StartCoroutine(IconPopup(user.Icon, "Presença Inabalável"));
                    user.def -= user.def / 5;
                    user.mdef -= user.mdef / 5;
                    presençainabalavel = false;
                }

                return 0;
            case "Ponta vítrea":
                if (user.hp > user.maxhp * 0.9 & PontaVitreaOn == false)
                {
                    PontaVitreaOn = true;
                    user.hit += 10;
                    user.crit += 5;
                    user.Weapon.power += 3;
                }
                if (user.hp < user.maxhp * 0.9 & PontaVitreaOn == true)
                {
                    PontaVitreaOn = false;
                    user.hit -= 10;
                    user.crit -= 5;
                    user.Weapon.power -= 3;
                }
                return 0;
            case "Potencial Irrestrito":
                if (user.hp > user.maxhp * 0.9 & PotencialIrrestritoOn == false)
                {
                    PotencialIrrestritoOn = true;
                    user.crit += 20;
                }
                if (user.hp < user.maxhp * 0.9 & PotencialIrrestritoOn == true)
                {
                    PotencialIrrestritoOn = false;
                    user.crit -= 20;
                }
                return 0;
            case "alvo arma de renome":
                if (user.hp <= 0)
                {
                    foreach(UnitBehavior ub in enemyTeam)
                    {
                        if (ub.skills.Contains("Arma de Renome"))
                        {
                            ub.crit += 25;
                        }
                    }
                }
                return 0;
            case "Concentração de Feiticeiro":

                if (user.hp < user.maxhp)
                {
                    StartCoroutine(IconPopup(user.Icon, "Concentração de Feiticeiro"));
                    user.mag -= (concentraçãodefeiticeiroboost);

                }
                return 0;

            case "Persistência":
                StartCoroutine(IconPopup(user.Icon, "Persistência"));
                user.speed = speed + ((user.maxhp - user.hp) / 10);

                return 0;
            case "Presença Poderosa":
                if(user.hp <= 0)
                foreach (UnitBehavior ub in team)
                {
                    ub.str -= (int)(ub.str * 0.15);
                    ub.speed -= (int)(ub.speed * 0.15);
                    ub.mag -= (int)(ub.mag * 0.15);
                }
                return 0;


            case "Vendaval":


                if (user.hp <=  user.maxhp * 0.4 && vendavalboost == false)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Espadachim"));
                    user.avoid += 30;
                    vendavalboost = true;
                }

                if (user.hp >= user.maxhp * 0.4 && vendavalboost == true)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Espadachim"));
                    user.avoid -= 30;
                    vendavalboost = false;
                }
                return 0;

            case "Frigidi":
                if (user.hp <= user.maxhp/2 && frigidiboost == false)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Feiticeiro"));
                    user.def += user.def / 2;
                    user.mdef += user.mdef / 2;
                    frigidistatsdef = user.def += user.def / 2;
                    frigidistatsmdef = user.mdef += user.mdef / 2;

                    frigidiboost = true;
                }
                if (user.hp >= user.maxhp / 2 && frigidiboost == true)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Feiticeiro"));
                    user.def += frigidistatsdef;
                    user.mdef += frigidistatsmdef;
                    frigidiboost = true;
                }
                return 0;

            case "Arco da Elite":
                if (user.Weapon.weapontype == Item.Weapontype.Bow && !ArcoDeEliteProc)
                {
                    ArcoDeEliteProc = true;
                    user.armorpen -= 30;
                    user.def -= (int)(def * 0.3);
                    user.hit -= 10;
                    user.crit -= 10;
                }
                return 0;
            case "Elixir Revigorante":
                if (user.hp <= user.maxhp * 0.15 && elixirevigoranteuse == false)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                    AddHealToLog(user, (int)(user.maxhp * 0.2));

                    user.hp += (int)(user.maxhp * 0.2);
                    user.soul += (int)(user.maxsoul * 0.15);

                    elixirevigoranteuse = true;
                    ConsumeItem("Elixir Revigorante", user);
                }

                return 0;
            case "Elixir de Cura":
                if (user.hp <= user.maxhp * 0.3 && poçãodevidause == false)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                    AddHealToLog(user, (int)(user.maxhp * 0.2));

                    user.hp += (int)(user.maxhp * 0.2);

                    poçãodevidause = true;
                    ConsumeItem("Elixir de Cura", user);
                }

                return 0;   
            case "Elixir de Cura Maior":
                if (user.hp <= user.maxhp * 0.3 && poçãodevidamaioruse == false)
                {
                    StartCoroutine(IconPopup(user.Icon, "Icone_Mistico"));
                    AddHealToLog(user, (int)(user.maxhp * 0.35));

                    user.hp += (int)(user.maxhp * 0.35);

                    poçãodevidamaioruse = true;
                    ConsumeItem("Elixir de Cura Maior", user);
                }
                return 0;

            case "Envenenado":
                if (isPoisoned) { StartCoroutine(Poison(skillName, user, target, team, enemyTeam)); }
                    return 0;
                    default: return 0;
        } 
    }

    IEnumerator EstudodeBatalha(UnitBehavior user)
    {
        yield return new WaitForSeconds(20);
        user.speed += (int)(speed / 5);
        yield return new WaitForSeconds(20);
        user.speed += (int)(speed / 5);
        yield return new WaitForSeconds(20);
        user.speed += (int)(speed / 5);
        yield return new WaitForSeconds(20);
        user.speed += (int)(speed / 5);
        yield return new WaitForSeconds(20);
        user.speed += (int)(speed / 5);

    }
    IEnumerator MestreDaAlmaBuff(UnitBehavior user)
    {
        StartCoroutine(IconPopup(user.Icon, "Aura de Regeneração"));
        user.speed += (int)(speed * 0.15);
        yield return new WaitForSeconds(10);
        user.speed -= (int)(speed * 0.15);

    }
    IEnumerator MestredeBatalha(UnitBehavior user)
    {
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);
        yield return new WaitForSeconds(10);
        user.speed += (int)(speed / 10);

    }

    IEnumerator AuraDeRegeneraçãoTimer(UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {
        while (true)
        {
            yield return new WaitForSeconds(15);
            StartCoroutine(IconPopup(user.Icon, "Aura de Regeneração"));
            foreach (UnitBehavior ub in team)
            {
                ub.hp += (int)user.luck / 2;
                foreach(string skill in ub.skills)
                {
                PostHealthChange(skill, ub, target, team, enemyTeam);
                }
            }
        }
    }
    IEnumerator AuraPoderosaTimer(UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {
        while (true)
        {
            yield return new WaitForSeconds(10);
            StartCoroutine(IconPopup(user.Icon, "Aura de Regeneração"));
            foreach (UnitBehavior ub in team)
            {
                ub.hp += (int)user.luck / 2;
                foreach (string skill in ub.skills)
                {
                    PostHealthChange(skill, ub, target, team, enemyTeam);
                }
            }
        }
    }
    IEnumerator CuraTimer(UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {
        while (true)
        {
            UnitBehavior lowestHpUb = user;
            yield return new WaitForSeconds(10);
            StartCoroutine(IconPopup(user.Icon, "Cura"));
            foreach (UnitBehavior ub in team)
            {
                if (ub.hp < lowestHpUb.hp)
                {
                    lowestHpUb = ub;
                }

            }
            lowestHpUb.hp += (int)user.mag / 2;
            foreach (string skill in lowestHpUb.skills)
            {
            PostHealthChange(skill, lowestHpUb, target, team, enemyTeam);
            }
        }
    }
    IEnumerator SabreDivinoTimer(UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {
        while (true)
        {
            yield return new WaitForSeconds(6);
            StartCoroutine(IconPopup(user.Icon, "Cura"));

            user.hp += (int)user.hp / 10;
            foreach (string skill in user.skills)
            {
                PostHealthChange(skill, user, target, team, enemyTeam);
            }
        }
    }
    IEnumerator SalvacaoTimer(UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {
        while (true)
        {
            UnitBehavior lowestHpUb = user;
            yield return new WaitForSeconds(9);
            StartCoroutine(IconPopup(user.Icon, "Cura"));
            foreach (UnitBehavior ub in team)
            {
                if (ub.hp < lowestHpUb.hp)
                {
                    lowestHpUb = ub;
                }

            }
            lowestHpUb.hp += (int)user.mag / 2;
            lowestHpUb.speed += 4;
            foreach (string skill in lowestHpUb.skills)
            {
                PostHealthChange(skill, lowestHpUb, target, team, enemyTeam);
            }
        }
    }
    IEnumerator FiosDouradosTimer(UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {
        while (true)
        {
            UnitBehavior lowestHpUb = user;
            yield return new WaitForSeconds(18);
            StartCoroutine(IconPopup(user.Icon, "Cura"));
            foreach (UnitBehavior ub in team)
            {
                if (ub.hp < lowestHpUb.hp)
                {
                    lowestHpUb = ub;
                }
            }
            lowestHpUb.hp += (int)user.mag * 2;
            foreach (string skill in lowestHpUb.skills)
            {
                PostHealthChange(skill, lowestHpUb, target, team, enemyTeam);
            }
        }
    }
    IEnumerator Finalizador(UnitBehavior user)
    {
        yield return new WaitForSeconds(60);

        user.crit += 50;
    }
    IEnumerator RitmoCriticoBuff(UnitBehavior user) 
    {
        user.crit += 30;
        yield return new WaitForSeconds(1);
        user.crit -= 30;
    }

    IEnumerator ReforçarArmadura(UnitBehavior user)
    {
        user.def += (int)(def / 5);
        yield return new WaitForSeconds(20);
        user.def -= (int)(def / 5);
    }
    IEnumerator EncantamentoBenevolente(UnitBehavior user)
    {
        user.speed += (int)(speed / 6.66);
        user.hit += 10;
        user.avoid += 10;
        yield return new WaitForSeconds(10);
        user.hit -= 10;
        user.avoid -= 10;
        user.speed -= (int)(speed / 6.66);
    }
    IEnumerator EscudoMagicobuff(UnitBehavior user, List<UnitBehavior> team)
    {
        team[0].mdef += 15;
        team[1].mdef += 15;
        team[2].mdef += 15;
        yield return new WaitForSeconds(20);
        team[0].mdef -= 15;
        team[1].mdef -= 15;
        team[2].mdef -= 15;
    }
    IEnumerator ErupçãoDeFogoDebuff(UnitBehavior user,UnitBehavior target, int damage, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {
        int timer = 10;
        while(timer >= 0)
        {
            target.hp -= damage;
            foreach (string skill in target.skills)
            {
                PostHealthChange(skill, user, target, enemyTeam, team);
            }
            yield return new WaitForSeconds(1);
            timer--;
        }
       

    }
    IEnumerator ChuvaRegenerativaBuff(UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {
        int timer = 5;
        while (timer >= 0)
        {
            team[0].hp += user.mag / 4;
            team[1].hp += user.mag / 4;
            team[2].hp += user.mag / 4;
            foreach (string skill in team[0].skills)
            {
                PostHealthChange(skill, user, target, team, enemyTeam);
            }
            foreach (string skill in team[1].skills)
            {
                PostHealthChange(skill, user, target, team, enemyTeam);
            }
            foreach (string skill in team[2].skills)
            {
                PostHealthChange(skill, user, target, team, enemyTeam);
            }
            yield return new WaitForSeconds(1);
            timer--;
        }


    }
    IEnumerator EncantamentoMalevolente(UnitBehavior user)
    {
        user.speed -= (int)(speed / 10);
        user.hit -= 10;
        user.avoid -= 10;
        yield return new WaitForSeconds(20);
        user.hit += 10;
        user.avoid += 10;
        user.speed -= (int)(speed / 10);
    }
    IEnumerator Foco(UnitBehavior user)
    {
        user.hit += 20;
        user.avoid += 20;
        yield return new WaitForSeconds(15);
        user.hit -= 20;
        user.avoid -= 20;
    }
    IEnumerator Ripostar(UnitBehavior user)
    {
        user.skills.Add("Ripostar");
        yield return new WaitForSeconds(15);
        user.skills.Remove("Ripostar");
    }
    IEnumerator AtaqueDefensivoBuff(UnitBehavior user)
    {
        user.def += (int)(def * 0.2);
        yield return new WaitForSeconds(10);
        user.def -= (int)(def * 0.2);
    }
    IEnumerator AtaqueDefensivoBuff2(UnitBehavior user)
    {
        user.def += (int) (def * 0.4);
        yield return new WaitForSeconds(10);
        user.def -= (int)(def * 0.4);
    }
    IEnumerator ComeçoAfortunado(UnitBehavior user)
    {
        user.hit += 12;
        user.avoid += 12;
        yield return new WaitForSeconds(16);
        user.hit -= 12;
        user.avoid -= 12;
    }
    IEnumerator Poison(string skillName, UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam) 
    {
        yield return new WaitForSeconds(1);
        user.hp -= poisonStacks;
        PostHealthChange(skillName,user,target,team,enemyTeam);
    }
    IEnumerator DisparodeGelo(UnitBehavior user, UnitBehavior target)
    {
        DisparodeGelohit = target.hit / 10 + user.mag / 10;
        DisparodeGeloavoid = target.avoid / 10 + user.mag / 10;
        target.hit -= target.hit / 10 + user.mag / 10;
        target.avoid -= target.avoid / 10 + user.mag / 10;

        yield return new WaitForSeconds(15);
        target.hit += DisparodeGelohit;
        target.avoid += DisparodeGeloavoid;
    }
    IEnumerator AtaqueInspirador (List <UnitBehavior> team)
    {
        Ataqueinspiradorpower1 = team[0].power / 5;
        Ataqueinspiradorspeed1 = (int) team[0].speed / 5;
        Ataqueinspiradorpower2 = team[1].power / 5;
        Ataqueinspiradorspeed2 = (int) team[1].speed / 5;
        Ataqueinspiradorpower3 = team[2].power / 5;
        Ataqueinspiradorspeed3 = (int) team[2].speed / 5;
        team[0].power += team[0].power / 5;
        team[0].speed += team[0].speed / 5;
        team[1].power += team[1].power / 5;
        team[1].speed += team[1].speed / 5;
        team[2].power += team[2].power / 5;
        team[2].speed += team[2].speed / 5;
        yield return new WaitForSeconds(10);
        team[0].power -= Ataqueinspiradorpower1;
        team[0].speed -= Ataqueinspiradorspeed1;
        team[1].power -= Ataqueinspiradorpower2;
        team[1].speed -= Ataqueinspiradorspeed2;
        team[2].power -= Ataqueinspiradorpower3;
        team[2].speed -= Ataqueinspiradorspeed3;

    }
    IEnumerator Indestrutivel(UnitBehavior user)
    {
        user.damagereduction += 25;
        yield return new WaitForSeconds(12);
        user.damagereduction += 25;

    }
    IEnumerator ArcodaRapidez(UnitBehavior user)
    {
        user.speed += user.speed/5;
        arcodarapidezboost = (int) (user.speed += user.speed / 5);
        yield return new WaitForSeconds(10);
        user.speed -= arcodarapidezboost;

    }
    IEnumerator ArcoMagicoBuff(UnitBehavior user)
    {
        user.mdef += 6;
        yield return new WaitForSeconds(7);
        user.mdef += 6;
    }
    IEnumerator ReceptaculoAmaldiçoado(UnitBehavior target)
    {
        Receptaculoamaldiçoadospeed = (int)target.speed / 10;
        if (target.Weapon.damageType == 0)
        {
            Receptaculoamaldiçoadopower = (target.Weapon.power + target.str) / 10;
        }
        else
        {
            Receptaculoamaldiçoadopower = (target.Weapon.power + target.mag) / 10;
        }
        Debug.Log(target.speed + " speed antes");
        Debug.Log(target.power + " power antes");
        target.speed -= target.speed / 10;
        if (target.Weapon.damageType == 0)
        {
            target.str -= Receptaculoamaldiçoadopower;
        }
        else
        {
            target.mag -= Receptaculoamaldiçoadopower;
        }

        Debug.Log(target.speed + " speed nerfada");
        Debug.Log(target.power + " power nerfado");


        yield return new WaitForSeconds(15);
        target.speed += Receptaculoamaldiçoadospeed;
        if (target.Weapon.damageType == 0)
        {
            target.str += Receptaculoamaldiçoadopower;
        }
        else
        {
            target.mag += Receptaculoamaldiçoadopower;
        }
        Debug.Log(target.speed + " speed voltando");
        Debug.Log(target.power + " power voltando");
    }
    IEnumerator PoçãodeVelocidade(UnitBehavior user)
    {
        user.speed += 7;
        yield return new WaitForSeconds(10);
        user.speed -= 7;
    }
    IEnumerator EscudoDeGelo(UnitBehavior user)
    {
        user.def += 15;
        user.mdef += 15;
        yield return new WaitForSeconds(10);
        user.def -= 15;
        user.mdef -= 15;
    }
    IEnumerator MiraPerfeita(UnitBehavior user, int boost)
    {
        user.hit += 7;
        yield return new WaitForSeconds(10);
        user.hit -= 7;

    }
    IEnumerator ArieteDebuff(UnitBehavior target)
    {
        target.def -= target.SkillManager.def / 4;
        yield return new WaitForSeconds(10);
        target.def += target.SkillManager.def / 4;
    }
    IEnumerator ObjetoImovel(UnitBehavior user)
    {
        while (true) { 
        user.def += 4;
        yield return new WaitForSeconds(2);
        }

    }
    IEnumerator PerfurarDebuff(UnitBehavior target)
    {
        target.def -= target.SkillManager.def /5;
        yield return new WaitForSeconds(10);
        target.def += target.SkillManager.def / 5;
    }
    IEnumerator MomentoCriticoBuff(UnitBehavior user)
    {
        user.avoid += 45;
        yield return new WaitForSeconds(20);
        user.avoid -= 45;
    }
    IEnumerator RitmoDaCacadaBuff(UnitBehavior user)
    {
        yield return new WaitForSeconds(15);
        user.lifesteal += (float)0.15;
        yield return new WaitForSeconds(15);
        user.skills.Add("RitmoDaCacada2");
        yield return new WaitForSeconds(15);
        user.str += str/10;
        user.def += def / 10;
        user.mag += mag/10;
        user.dex += dex / 10;
        user.luck += luck / 10;
        user.speed += speed / 10;
        user.mdef += mdef / 10;
        yield return new WaitForSeconds(15);
        user.skills.Add("RitmoDaCacada3");
    }

    IEnumerator AscençãoBuff(UnitBehavior user)
    {
        yield return new WaitForSeconds(15);
        user.str += str;
        user.mag += mag;
        user.dex += dex;
        user.def += def;
        user.speed += speed;
        user.luck += luck;
        user.mdef += mdef;
        user.soulgain += user.soulgain/2 + 8;

    }
    IEnumerator AbaterosPorcosBuff(UnitBehavior user)
    {
        yield return new WaitForSeconds(50);
        user.str += str * 2;
        user.mag += mag * 2;
        user.speed += speed * 2;
    }
    IEnumerator JogarLancaDebuff(UnitBehavior target)
    {
        target.def -= target.SkillManager.def / 4;
        target.mdef -= target.SkillManager.mdef / 4;
        yield return new WaitForSeconds(15);
        target.def += target.SkillManager.def / 4;
        target.mdef += target.SkillManager.mdef / 4;
    }

    IEnumerator Debilitarvelocidade(UnitBehavior target)
    {
        target.speed -= 5;
        yield return new WaitForSeconds(10);
        target.speed += 5;

    }


    //almas que não atacam (geralmente)

    public IEnumerator NaSoulproc(string SoulName, UnitBehavior user, UnitBehavior target, List<UnitBehavior> team, List<UnitBehavior> enemyTeam)
    {

        switch (SoulName)
        {

            case "Poder Oculto":

                StartCoroutine(IconPopup(user.Icon, "Poder Oculto"));
                StartCoroutine(user.battleManager.ExtraAttack(user, target, (float)0.75,lifeSteal: 0.5f));
                user.battleManager.QueueExtraAttack(user, target, (float)0.75);

                target.soul -= 30;

                break;


            case "Revigoramento":

                StartCoroutine(IconPopup(user.Icon, "Revigoramento"));

                if (user.hp == user.maxhp)
                {
                    user.power += (int)(user.maxhp * 0.15);
                    StartCoroutine(user.battleManager.ExtraAttack(user, target));
                    yield return new WaitForSeconds(1);
                    user.power -= (int)(user.maxhp * 0.15);

                }
                else
                {
                    AddHealToLog(user, (int)(user.maxhp * 0.3));

                    user.hp += (int)(user.maxhp * 0.3);
                    foreach (string skill in user.skills)
                    {
                            PostHealthChange(skill, user, target, team, enemyTeam);
                    }
                    user.battleManager.HudUpdate();

                }

                break;


                //Golpe poderoso tem q estar que porque o hit precisa voltar para o usuario depois

            case "Golpe Poderoso":

                StartCoroutine(IconPopup(user.Icon, "Golpe Poderoso"));

                Debug.Log("Golpe Poderosado");

                user.battleManager.QueueExtraAttack(user, target,2, skill: "Golpe Poderoso");
                Debug.Log(user.power + "poder");
                Debug.Log(user.hit + "hit");

                break;

            case "Levantar Escudo":
                //placeholder
                StartCoroutine(IconPopup(user.Icon, "Levantar Escudo"));
                user.def += 5; user.mdef += 3;
                break;
            case "Escudo Magico":
                StartCoroutine(EscudoMagicobuff(user, team));
                break;
            case "Escudo de Gelo":
                if (team[0].hp > 0)
                {
                    StartCoroutine(EscudoDeGelo(team[0]));
                }
                else if (team[1].hp > 0)
                {
                    StartCoroutine(EscudoDeGelo(team[1]));
                }
                else
                {
                    StartCoroutine(EscudoDeGelo(team[2]));
                }
                break;
            case "Erupção de Fogo":
                if(user.Weapon.damageType == 1)
                {
                int damage = user.mag + user.Weapon.power - target.mdef;
                StartCoroutine(ErupçãoDeFogoDebuff(user,target, damage, team,enemyTeam));
                }
                break;
            case "Raio Paralisante":
                //todo stun
                if (user.Weapon.damageType == 1)
                {
                    target.hp -= (int)((target.maxhp * 7)/20);
                }
                break;
            case "Raio Lunar":
                //placeholder
                StartCoroutine(IconPopup(user.Icon, "Raio LUnar placeholder"));
                if (user.Weapon.damageType == 1)
                {
                    target.hp -= (int)((target.maxhp * 7) / 20);
                }
                break;
            case "Chuva Regenerativa":
                StartCoroutine(IconPopup(user.Icon, "Chuva Regenerativa"));
                StartCoroutine(ChuvaRegenerativaBuff(user,target,team,enemyTeam));
                break;
            case "Remover Maldição":
                //placeholder
                StartCoroutine(IconPopup(user.Icon, "Remover Maldição Placeholder"));
                user.luck += 4;
                user.mag += 4;
                user.str += 4;
                break;
            case "A Melhor Defesa...":
                StartCoroutine(IconPopup(user.Icon, "A Melhor Defesa..."));
                user.str += user.def / 4;
                user.speed += user.def / 4;
                user.def -= user.def / 4;
                break;
            //Mesma coisa do Golpe Poderoso

            case "Rajada de Flechas":

                StartCoroutine(IconPopup(user.Icon, "Rajada de Flechas"));
                user.battleManager.QueueExtraAttack(user, enemyTeam[0], (float)0.6);
                user.battleManager.QueueExtraAttack(user, enemyTeam[1], (float)0.6);
                user.battleManager.QueueExtraAttack(user, enemyTeam[2], (float)0.6);
                break;

            case "Golpe Triplo":

                StartCoroutine(IconPopup(user.Icon, "Golpe Triplo"));
                user.battleManager.QueueExtraAttack(user, target, (float)0.5);
                user.battleManager.QueueExtraAttack(user, target, (float)0.5);
                user.battleManager.QueueExtraAttack(user, target, (float)0.5);
                break;
            case "Corte Curativo":

                StartCoroutine(IconPopup(user.Icon, "Corte Curativo"));
                user.battleManager.QueueExtraAttack(user, target, (float)1.25, lifeSteal: (float)0.25);
                user.battleManager.QueueExtraAttack(user, target, (float)1.25, lifeSteal: (float)0.25);
                user.battleManager.QueueExtraAttack(user, target, (float)1.25, lifeSteal: (float)0.25);
                break;
            case "Golpe Destruidor":

                StartCoroutine(IconPopup(user.Icon, "Golpe Triplo"));
                user.battleManager.QueueExtraAttack(user, target, (float)1);
                user.battleManager.QueueExtraAttack(user, target, (float)1);
                user.battleManager.QueueExtraAttack(user, target, (float)1.25);
                break;
            case "Ataque Magno":

                StartCoroutine(IconPopup(user.Icon, "Ataque Magno"));
                user.battleManager.QueueExtraAttack(user, target, (float)0.5);
                user.battleManager.QueueExtraAttack(user, target, (float)0.5);
                user.battleManager.QueueExtraAttack(user, target, (float)0.5);
                user.battleManager.QueueExtraAttack(user, target, (float)0.5);
                user.battleManager.QueueExtraAttack(user, target, (float)0.5);
                break;
            case "Jogar lança":
                user.battleManager.QueueExtraAttack(user, enemyTeam[0], (float)1.5);
                user.battleManager.QueueExtraAttack(user, enemyTeam[1], (float)1.5);
                user.battleManager.QueueExtraAttack(user, enemyTeam[2], (float)1.5);
                StartCoroutine(IconPopup(user.Icon, "Jogar Lança"));
                StartCoroutine(JogarLancaDebuff(enemyTeam[0]));
                StartCoroutine(JogarLancaDebuff(enemyTeam[1]));
                StartCoroutine(JogarLancaDebuff(enemyTeam[2]));
                break;
            case "Furia Descontrolada":
                string tempTargetFuria = user.target;
                user.target = "random";
                StartCoroutine(IconPopup(user.Icon, "Furia Descontrolada"));
                user.battleManager.QueueExtraAttack(user, target);
                user.battleManager.QueueExtraAttack(user, target);
                user.battleManager.QueueExtraAttack(user, target);
                user.battleManager.QueueExtraAttack(user, target);
                user.battleManager.QueueExtraAttack(user, target);
                user.target =  tempTargetFuria;
                break;

            case "Fortificar":

                StartCoroutine(IconPopup(user.Icon, "Fortalecimento"));

                user.def += (int)(def * 0.15);

                break;

            case "Restauração Espiritual":

                StartCoroutine(IconPopup(user.Icon, "Restauração Espiritual"));

                if (team[0].hp <= team[1].hp & team[0].hp <= team[2].hp && team[0].hp > 0)
                {
                    team[0].hp += 10 + user.mag / 5;
                }
                if (team[1].hp <= team[0].hp & team[1].hp <= team[2].hp && team[1].hp > 0)
                {
                    team[1].hp += 10 + user.mag / 5;
                }
                if (team[2].hp <= team[1].hp & team[2].hp <= team[0].hp && team[2].hp > 0)
                {
                    team[2].hp += 10 + user.mag / 5;
                }
                break;

            case "Benção dos Ventos":

                StartCoroutine(IconPopup(user.Icon, "Benção dos Ventos"));

                team[0].avoid += team[0].avoid / 10 + user.mag / 5;
                team[1].avoid += team[1].avoid / 10 + user.mag / 5;
                team[2].avoid += team[2].avoid / 10 + user.mag / 5;
                yield return new WaitForSeconds(20);
                team[0].avoid -= team[0].avoid / 10 + user.mag / 5;
                team[1].avoid -= team[1].avoid / 10 + user.mag / 5;
                team[2].avoid -= team[2].avoid / 10 + user.mag / 5;

                break;

            default: break;

        }
        yield return new WaitForSeconds(0);
    }
    public void ConsumeItem(string item, UnitBehavior ub)
    {
        GameManager gm = GameObject.FindGameObjectWithTag("game manager").GetComponent<GameManager>();
        if (!ub.enemy)
        {
        gm.Inventory.Remove(gm.Inventory.First(n => n.ItemName == item));
        }
    }
    public void AddHealToLog(UnitBehavior ub, int value)
    {
        switch (ub.position)
        {
            case 1: ub.battleManager.cl1.damageHeal += value; break;
            case 2: ub.battleManager.cl2.damageHeal += value; break;
            default: ub.battleManager.cl3.damageHeal += value; break;
        }
    }
    public IEnumerator IconPopup(GameObject IconGOOG, string SkillName)
    {

       GameObject IconGO = Instantiate(IconGOOG, IconGOOG.transform);
        IconGO.transform.localPosition = Vector3.zero;
        IconGO.transform.localScale = Vector3.one;
        SpriteRenderer icon = IconGO.GetComponent<SpriteRenderer>();
        SpriteRenderer square = IconGO.transform.GetChild(0).GetComponent<SpriteRenderer>();
        Vector3 originalPosition = icon.transform.position;
        icon.sprite = Icones.Where(obj => obj.name == SkillName).SingleOrDefault();
        TextMeshProUGUI tmp = IconGO.GetComponent<TextMeshProUGUI>();
        tmp.text = SkillName;
        IconGO.SetActive(true);
        icon.color = new Color(255, 255, 255, 255);
        square.color = new Color(255, 255, 255, 255);
        tmp.color = new Color(255, 255, 255, 255);
        StartCoroutine(FadeOut(icon, tmp, square));

        yield return new WaitForSeconds((float)2);
        IconGO.SetActive(false);
        Destroy(IconGO);
        icon.transform.position = originalPosition;

    }
    public IEnumerator FadeOut(SpriteRenderer sr, TextMeshProUGUI tmp, SpriteRenderer square)
    {
        for (float f = 1f; f >= -0.05; f -= 0.05f)
        {
            sr.transform.position += new Vector3(0,0.07f,0);
            Color c = sr.material.color;
            c.a = f;
            sr.material.color = c;
            square.material.color = c;
            tmp.color = c;
            yield return new WaitForSeconds(0.05f);
        }
    }
    public void GetBaseStats()
    {
      UnitBehavior ub =   GetComponentInParent<UnitBehavior>();
        maxhp = ub.maxhp; hp = ub.hp; str = ub.str; mag = ub.mag; dex = ub.dex;
        def = ub.def; mdef = ub.mdef; defenses = ub.defenses; luck = ub.luck; speed = ub.speed;
        power = ub.Weapon.power + ub.str;
        if(ub.Weapon.damageType == 1)
        {
            power = ub.Weapon.power + ub.mag;
        }
    }
    public void FixedUpdate()
    {
        if(Silenced > 0)
        {
             Silenced -= Time.deltaTime;
        }
    }
}
