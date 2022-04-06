using System.Collections.Generic;
using Forrest.Codes.Util.MessageManager;
using WADE.Codes.Core;

namespace WADE.Codes_wade.ItemsCtrl_wade
{
    public class AngerSpawn : MonoBehaviourSingleton<AngerSpawn>,IFogRemover
    {
       private List<AngerItemBaseCtrl> _obstacles = new List<AngerItemBaseCtrl>();
       private int showCount = 6;
       
       private void Awake()
       {
           FogEventName =  $"REMOVE_FOG_B";
       }
       
        public void CollectItem(AngerItemBaseCtrl item)
        {
            _obstacles.Add(item);
        }

        public void RemoveItem(AngerItemBaseCtrl item)
        {
            if (_obstacles.Contains(item))
            {
                _obstacles.Remove(item);
                showCount--;
            }
         
            if (IsAllCleared())
            {
                MessageManager.SendMessage(FogEventName);
            }
        }
       

        public bool IsAllCleared()
        {
            if (showCount > 0) return false;
            if (_obstacles.Count == 0) return true;
            var item = _obstacles.Find(a => !a.IsDead());
            return item == null;
        }

        public string FogEventName { get; set; }
    }
}
