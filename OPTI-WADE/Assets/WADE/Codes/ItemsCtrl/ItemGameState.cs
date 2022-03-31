namespace WADE.Codes.ItemsCtrl
{
    public enum ItemGameState 
    {
        Normal,
        Return,
        Dragging,
        Dead,
        Crushing,
      
        // Anger Item State
        B_Dead,
        B_InWater,
        B_Damped,
        
        // Bargain Item State
        C_InWater,
        C_Drag,
        C_OnHand,
        C_Falling,
        C_Animating,
        C_Respawning,
        
        // Depression Item State
        D_WAKEUP,
        D_Idle,
        D_FloatingUp,
    }
}
