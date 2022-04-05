namespace WADE.Codes.ItemsCtrl
{
    public enum ItemGameState 
    {
        Normal,
        Return,
        Dead,
      
        // Anger Item State
        B_Dead,
        
        // Bargain Item State
        C_FISH,
        C_OnHand,
        C_NotOnHand,
        C_Falling,
        C_Animating,
        C_Respawning,
        
        // Depression Item State
        D_WAKEUP,
        D_Idle,
        D_FloatingUp,
    }
}
