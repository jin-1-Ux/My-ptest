namespace FSM
{
    public partial class PlayerFSM
    {
        class StateIdle : PlayerStateBase
        {
            public override PlayerState StateEnum => PlayerState.Idle;
            public StateIdle(PlayerFSM fsm) : base(fsm) { }

            
            protected override void OnEnter()
            {
                
            }


            protected override void OnExit()
            {
                
            }

            protected override void OnTick()
            {
               

            }
            
        }
    }

    
}
