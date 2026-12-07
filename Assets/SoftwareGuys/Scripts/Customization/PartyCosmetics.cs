using UnityEngine;
namespace SoftwareGuys
{
    public static class PartyCosmetics
    {
        public static void Ensure(Transform root)
        {
            var sockets=root.Find("AccessorySockets");if(sockets==null||sockets.Find("PartyHats")!=null)return;
            var hats=SoftwaritoModel.Group(sockets,"PartyHats",Vector3.zero);
            var red=SoftwaritoModel.Material("Party_Red",new Color(.97f,.18f,.33f));
            var blue=SoftwaritoModel.Material("Party_Blue",new Color(.12f,.4f,.9f));
            var gold=SoftwaritoModel.Material("Party_Gold",new Color(1,.76f,.12f));
            var white=SoftwaritoModel.Material("Party_White",new Color(.97f,.98f,1));
            var dark=SoftwaritoModel.Material("Party_Dark",new Color(.055f,.07f,.13f));
            var pink=SoftwaritoModel.Material("Party_Pink",new Color(1,.5f,.75f));
            Transform Hat(int i)=>SoftwaritoModel.Group(hats,"Hat_"+i,new Vector3(0,2,0));
            void Part(Transform p,string n,Vector3 v,Vector3 s,Material m)=>SoftwaritoModel.Part(p,n,v,s,m);
            var cap=Hat(4);Part(cap,"Cap",new Vector3(0,.08f,-.02f),new Vector3(1.17f,.38f,.9f),red);Part(cap,"Brim",new Vector3(0,-.04f,.52f),new Vector3(.9f,.09f,.62f),red);Part(cap,"Badge",new Vector3(0,.12f,.44f),new Vector3(.19f,.16f,.035f),gold);
            var wool=Hat(5);Part(wool,"Beanie",new Vector3(0,.12f,0),new Vector3(1.13f,.5f,.87f),blue);Part(wool,"Band",Vector3.zero,new Vector3(1.2f,.16f,.92f),white);HazardGeometry.Piece(wool,"PomPom",HazardGeometry.Sphere,new Vector3(0,.43f,0),Vector3.one*.27f,pink);
            var cowboy=Hat(6);Part(cowboy,"WideBrim",Vector3.zero,new Vector3(1.7f,.12f,1.3f),gold);Part(cowboy,"CowboyTop",new Vector3(0,.28f,0),new Vector3(.95f,.55f,.75f),gold);Part(cowboy,"Ribbon",new Vector3(0,.1f,0),new Vector3(1,.13f,.8f),dark);
            var wizard=Hat(7);Part(wizard,"WizardBrim",Vector3.zero,new Vector3(1.5f,.1f,1.2f),blue);HazardGeometry.Piece(wizard,"WizardCone",HazardGeometry.Spike,Vector3.zero,new Vector3(1,1,.85f),blue);for(int i=0;i<3;i++)Part(wizard,"MagicStar",new Vector3((i-1)*.17f,.15f+i*.16f,.32f-i*.07f),Vector3.one*.1f,gold);
            var rabbit=Hat(8);Part(rabbit,"RabbitBand",Vector3.zero,new Vector3(1.17f,.16f,.8f),white);for(int side=-1;side<=1;side+=2){Part(rabbit,"Ear",new Vector3(side*.32f,.52f,0),new Vector3(.27f,1.05f,.22f),white);Part(rabbit,"EarInside",new Vector3(side*.32f,.52f,.12f),new Vector3(.13f,.78f,.035f),pink);}
            var pirate=Hat(9);Part(pirate,"PirateTop",new Vector3(0,.18f,0),new Vector3(1.45f,.5f,.55f),dark);Part(pirate,"PirateBand",Vector3.zero,new Vector3(1.2f,.12f,.8f),red);Part(pirate,"Badge",new Vector3(0,.22f,.3f),new Vector3(.23f,.22f,.04f),white);
            var visor=Hat(10);Part(visor,"VisorBand",Vector3.zero,new Vector3(1.2f,.16f,.9f),pink);Part(visor,"Visor",new Vector3(0,-.06f,.5f),new Vector3(1.15f,.09f,.6f),blue);
            var flower=Hat(11);Part(flower,"Headband",Vector3.zero,new Vector3(1.18f,.11f,.9f),green());for(int i=0;i<7;i++){float a=i*Mathf.PI*2/7;HazardGeometry.Piece(flower,"Petal",HazardGeometry.Sphere,new Vector3(.45f+Mathf.Cos(a)*.2f,.16f+Mathf.Sin(a)*.2f,.22f),new Vector3(.22f,.22f,.1f),pink);}HazardGeometry.Piece(flower,"Center",HazardGeometry.Sphere,new Vector3(.45f,.16f,.27f),Vector3.one*.2f,gold);
            var clothing=root.Find("Clothing");
            var sport=SoftwaritoModel.Group(clothing,"Sport",Vector3.zero);Part(sport,"Jersey",new Vector3(0,.84f,0),new Vector3(.81f,.66f,.59f),blue);Part(sport,"Stripe",new Vector3(0,.9f,.31f),new Vector3(.65f,.13f,.025f),white);
            var hero=SoftwaritoModel.Group(clothing,"Hero",Vector3.zero);Part(hero,"HeroSuit",new Vector3(0,.84f,0),new Vector3(.81f,.66f,.59f),blue);Part(hero,"Cape",new Vector3(0,.8f,-.39f),new Vector3(.91f,.95f,.07f),red);Part(hero,"HeroBadge",new Vector3(0,1,.32f),new Vector3(.24f,.24f,.03f),gold);
            var ninja=SoftwaritoModel.Group(clothing,"Ninja",Vector3.zero);Part(ninja,"NinjaSuit",new Vector3(0,.84f,0),new Vector3(.81f,.69f,.59f),dark);Part(ninja,"Belt",new Vector3(0,.67f,.02f),new Vector3(.84f,.13f,.62f),red);
            var rainbow=SoftwaritoModel.Group(clothing,"Rainbow",Vector3.zero);for(int i=0;i<5;i++)Part(rainbow,"RainbowBand",new Vector3(0,.58f+i*.13f,0),new Vector3(.82f,.145f,.6f),SoftwaritoModel.Material("Rainbow_"+i,Color.HSVToRGB(i*.16f,.75f,1)));
        }
        static Material green()=>SoftwaritoModel.Material("Party_Leaf",new Color(.2f,.8f,.35f));
    }
}
