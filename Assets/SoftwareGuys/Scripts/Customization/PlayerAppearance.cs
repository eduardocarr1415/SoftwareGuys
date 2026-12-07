using UnityEngine;
namespace SoftwareGuys
{
    public class PlayerAppearance : MonoBehaviour
    {
        public int previewCharacter,previewOutfit,previewAccessory,previewPaint=-1,previewPattern;
        PlayerNetworkController player;int last=-1;MaterialPropertyBlock block;
        void Awake(){player=GetComponent<PlayerNetworkController>();block=new MaterialPropertyBlock();}
        void Update()
        {
            int character=Mathf.Clamp(player!=null?player.character:previewCharacter,0,3);
            int outfit=Mathf.Clamp(player!=null?player.outfit:previewOutfit,0,GameRules.OutfitNames.Length-1);
            int accessory=Mathf.Clamp(player!=null?player.accessory:previewAccessory,0,GameRules.AccessoryCount-1);
            int paint=player!=null?player.paint:previewPaint;if(paint<0)paint=character;paint=Mathf.Clamp(paint,0,GameRules.PaintColors.Length-1);
            int pattern=Mathf.Clamp(player!=null?player.pattern:previewPattern,0,3);
            int key=((((character*7+outfit)*12+accessory)*12+paint)*4+pattern);if(key==last)return;last=key;
            block.SetColor("_Color",GameRules.PaintColors[paint]);block.SetFloat("_Pattern",pattern);
            foreach(var renderer in GetComponentsInChildren<MeshRenderer>(true))
            {var m=renderer.sharedMaterial;if(m!=null&&(m.name.Contains("PlayerPaint")||m.name.Contains("Nova_Cyan")||m.name is "MAT_NOVA" or "MAT_PIXEL" or "MAT_BYTE" or "MAT_ECHO"))renderer.SetPropertyBlock(block);}
            void Toggle(string path,bool active){var t=transform.Find(path);if(t!=null)t.gameObject.SetActive(active);}
            Toggle("AccessorySockets/HeadSocket",accessory==1);Toggle("AccessorySockets/BackSocket",accessory==2);Toggle("AccessorySockets/Crown",accessory==3);
            for(int i=4;i<GameRules.AccessoryCount;i++)Toggle("AccessorySockets/PartyHats/Hat_"+i,accessory==i);
            string[] clothes={"EngineerVest","ProgrammerHoodie","Sport","Hero","Ninja","Rainbow"};for(int i=0;i<clothes.Length;i++)Toggle("Clothing/"+clothes[i],outfit==i+1);
            for(int i=0;i<4;i++)Toggle("ChestSymbol/Symbol_"+GameRules.CharacterNames[i],character==i&&outfit==0);
        }
    }
}
