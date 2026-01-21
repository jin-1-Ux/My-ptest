using System;
using System.Collections.Generic;
using UnityEngine;

namespace FSM
{


    /// <summary>
    /// 逻辑实体
    /// </summary>
    public class PlayerActor : MonoBehaviour
    {
        // 核心状态机引用
        public PlayerFSM FSM { get; private set; }
        //更多Unity字段，实现逻辑功能

        #region Unity生命周期
        private void Awake()
        {


        }

        private void Start()
        {

        }

        private void Update()
        {

        }
        #endregion



        #region 公共逻辑方法供状态机调用
        // 状态机只调用这些方法，不关心内部实现
        //自己补充逻辑
        public void AnimationPlay(string stateName, float fadeTime = 0.1f)
        {

        }
        #endregion


    }


    public partial class PlayerFSM
    {
        public PlayerFSM(PlayerActor owner)
        {
            m_owner = owner;
        }

        public void Initialize()
        {
            // 在这里实例化所有状态
            // 由于状态类是 protected 内部类，只有 FSM 自己能创建，外界无法访问，保证封装性
            m_stateDict = new Dictionary<PlayerState, PlayerStateBase>
            {
                { PlayerState.Idle, new StateIdle(this) },

            };
        }

        /// <summary>
        /// 状态机开始函数
        /// </summary>
        public void FSMStart()
        {
        }


        public void Tick()
        {

        }

        /// <summary>
        ///强制状态跳转
        /// </summary>
        public void StateGoto(PlayerState nextState)
        {

        }

        public enum PlayerState
        {
            Idle
        }
        // 事件通知
        public event Action<PlayerState> EventOnStateChanged;

        protected PlayerActor m_owner;
        protected Dictionary<PlayerState, PlayerStateBase> m_stateDict;
        protected PlayerStateBase m_currentState;

    }


    public partial class PlayerFSM
    {
        /// <summary>
        /// 嵌套类，状态机状态基类 
        /// </summary>
        public abstract class PlayerStateBase
        {

            /// <summary>
            /// 构造器
            /// </summary>
            /// <param name="fsm"></param>
            protected PlayerStateBase(PlayerFSM fsm)
            {

            }
            #region 外部供状态机调用
            public virtual void Enter() { }
            public virtual void Exit() { }
            public virtual void Tick() { }
            public virtual PlayerState? CheckInputInterrupt() { return null; }
            #endregion

            #region 状态内部逻辑
            protected virtual void OnEnter() { }
            protected virtual void OnExit() { }
            protected virtual void OnTick() { }
            #endregion
            protected PlayerFSM m_fsm;
            protected PlayerActor m_actor; // 快捷引用

            //提供进入 离开事件
            public event Action EventOnStateEnter;

            public event Action EventOnStateExit;
            //获取当前状态枚举
            public abstract PlayerState StateEnum { get; }
        }
    }
}