/*****************************************************************************

MIT License

Copyright (c) 2025 bbbirder(labbbirder)

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

*****************************************************************************/
using System;
using System.Collections.Generic;
using UnityEngine;

namespace BBBirder
{
    public abstract class DelegateListBase
    {
        public ExceptionMode exceptionMode;

        public abstract Type ActionType { get; }
        public abstract Type StateActionType { get; }
        public abstract int Count { get; }

        public enum ExceptionMode
        {
            ErrorLog,
            Throw,
        }
    }

    public abstract class DelegateListBase<TAction, TStateAction> : DelegateListBase
    {
        protected DenseLink<TAction> actions;
        protected DenseLink<(bool hasState, object state, TStateAction act)> stateActions;

        public override sealed Type ActionType => typeof(TAction);
        public override sealed Type StateActionType => typeof(TStateAction);
        public override sealed int Count => (actions?.Count ?? 0) + (stateActions?.Count ?? 0);

        private int IndexOfStateAction(TStateAction action)
        {
            if (stateActions is null) return -1;

            int i = 0;
            foreach (var (hasState, state, act) in stateActions)
            {
                if (ReferenceEquals(act, action))
                {
                    return i;
                }

                i++;
            }

            return -1;
        }

        public void AddNew(TAction action)
        {
            if (action is null) return;

            actions ??= new();
            actions.Add(action);
        }

        public void AddNew(TStateAction action)
        {
            if (action is null) return;

            stateActions ??= new();
            stateActions.Add((false, null, action));
        }

        public void AddNew(TStateAction action, object state)
        {
            if (action is null) return;

            stateActions ??= new();
            stateActions.Add((true, state, action));
        }

        public bool Contains(TAction action)
        {
            if (actions is null) return false;

            return actions.Contains(action);
        }

        public bool Contains(TStateAction action)
        {
            if (stateActions is null) return false;

            return IndexOfStateAction(action) != -1;
        }

        public void Remove(TAction action)
        {
            if (actions is not null)
            {
                actions.Remove(action);
            }
        }

        public void Remove(TStateAction action)
        {
            if (stateActions is null) return;

            var idx = IndexOfStateAction(action);
            if (idx != -1)
            {
                stateActions.RemoveAt(idx);
            }
        }

        public void AddIfNotExists(TAction action)
        {
            if (action is null) return;

            actions ??= new();
            if (!Contains(action))
            {
                actions.Add(action);
            }
        }

        public void AddIfNotExists(TStateAction action)
        {
            if (action is null) return;

            stateActions ??= new();
            if (!Contains(action))
            {
                stateActions.Add((false, null, action));
            }
        }

        public void AddIfNotExists(TStateAction action, object state)
        {
            if (action is null) return;

            stateActions ??= new();
            if (!Contains(action))
            {
                stateActions.Add((true, state, action));
            }
        }

        public void Clear()
        {
            actions?.Clear();
            stateActions?.Clear();
        }

        protected CollectionPool.RentScope<List<TAction>> GetActionsCopy(out List<TAction> _actions)
        {
            var scp = CollectionPool.Get(out _actions);
            if (actions != null)
            {
                _actions.AddRange(actions);
            }

            return scp;
        }

        protected CollectionPool.RentScope<List<(bool hasState, object state, TStateAction act)>>
            GetStateActionsCopy(out List<(bool hasState, object state, TStateAction act)> _stateActions)
        {
            var scp = CollectionPool.Get(out _stateActions);
            if (stateActions != null)
            {
                _stateActions.AddRange(stateActions);
            }

            return scp;
        }

        protected void LogExceptionInCallback(Exception e)
        {
            Debug.LogException(e);
        }
    }

    public sealed class DelegateList : DelegateListBase<Action, Action<object>>
    {
        public void Invoke(object state = null)
        {
            if (actions != null)
            {
                using (GetActionsCopy(out var tempActions))
                {
                    if (exceptionMode is ExceptionMode.Throw)
                    {
                        foreach (var action in tempActions)
                            action.Invoke();
                    }
                    else
                    {
                        foreach (var action in tempActions)
                        {
                            try
                            {
                                action.Invoke();
                            }
                            catch (Exception e)
                            {
                                LogExceptionInCallback(e);
                            }
                        }
                    }
                }
            }

            if (stateActions != null)
            {
                using (GetStateActionsCopy(out var tempActions))
                {
                    if (exceptionMode is ExceptionMode.Throw)
                    {
                        foreach (var (hasState, st, action) in tempActions)
                            action.Invoke(hasState ? st : state);
                    }
                    else
                    {
                        foreach (var (hasState, st, action) in tempActions)
                        {
                            try
                            {
                                action.Invoke(hasState ? st : state);
                            }
                            catch (Exception e)
                            {
                                LogExceptionInCallback(e);
                            }
                        }
                    }
                }
            }
        }

        public void InvokeAndClear(object state = null)
        {
            Invoke(state);
            Clear();
        }
    }

    public sealed class DelegateList<T1> : DelegateListBase<Action<T1>, Action<T1, object>>
    {
        public void Invoke(T1 arg1, object state = null)
        {
            if (actions != null)
            {
                using (GetActionsCopy(out var tempActions))
                {
                    if (exceptionMode is ExceptionMode.Throw)
                    {
                        foreach (var action in tempActions)
                            action.Invoke(arg1);
                    }
                    else
                    {
                        foreach (var action in tempActions)
                        {
                            try
                            {
                                action.Invoke(arg1);
                            }
                            catch (Exception e)
                            {
                                LogExceptionInCallback(e);
                            }
                        }
                    }
                }
            }

            if (stateActions != null)
            {
                using (GetStateActionsCopy(out var tempActions))
                {
                    if (exceptionMode is ExceptionMode.Throw)
                    {
                        foreach (var (hasState, st, action) in tempActions)
                            action.Invoke(arg1, hasState ? st : state);
                    }
                    else
                    {
                        foreach (var (hasState, st, action) in tempActions)
                        {
                            try
                            {
                                action.Invoke(arg1, hasState ? st : state);
                            }
                            catch (Exception e)
                            {
                                LogExceptionInCallback(e);
                            }
                        }
                    }
                }
            }
        }

        public void InvokeAndClear(T1 arg1, object state = null)
        {
            Invoke(arg1, state);
            Clear();
        }
    }

    public sealed class DelegateList<T1, T2> : DelegateListBase<Action<T1, T2>, Action<T1, T2, object>>
    {
        public void Invoke(T1 arg1, T2 arg2, object state = null)
        {
            if (actions != null)
            {
                using (GetActionsCopy(out var tempActions))
                {
                    if (exceptionMode is ExceptionMode.Throw)
                    {
                        foreach (var action in tempActions)
                            action.Invoke(arg1, arg2);
                    }
                    else
                    {
                        foreach (var action in tempActions)
                        {
                            try
                            {
                                action.Invoke(arg1, arg2);
                            }
                            catch (Exception e)
                            {
                                LogExceptionInCallback(e);
                            }
                        }
                    }
                }
            }

            if (stateActions != null)
            {
                using (GetStateActionsCopy(out var tempActions))
                {
                    if (exceptionMode is ExceptionMode.Throw)
                    {
                        foreach (var (hasState, st, action) in tempActions)
                            action.Invoke(arg1, arg2, hasState ? st : state);
                    }
                    else
                    {
                        foreach (var (hasState, st, action) in tempActions)
                        {
                            try
                            {
                                action.Invoke(arg1, arg2, hasState ? st : state);
                            }
                            catch (Exception e)
                            {
                                LogExceptionInCallback(e);
                            }
                        }
                    }
                }
            }
        }

        public void InvokeAndClear(T1 arg1, T2 arg2, object state = null)
        {
            Invoke(arg1, arg2, state);
            Clear();
        }
    }


    public sealed class DelegateList<T1, T2, T3> : DelegateListBase<Action<T1, T2, T3>, Action<T1, T2, T3, object>>
    {
        public void Invoke(T1 arg1, T2 arg2, T3 arg3, object state = null)
        {
            if (actions != null)
            {
                using (GetActionsCopy(out var tempActions))
                {
                    if (exceptionMode is ExceptionMode.Throw)
                    {
                        foreach (var action in tempActions)
                            action.Invoke(arg1, arg2, arg3);
                    }
                    else
                    {
                        foreach (var action in tempActions)
                        {
                            try
                            {
                                action.Invoke(arg1, arg2, arg3);
                            }
                            catch (Exception e)
                            {
                                LogExceptionInCallback(e);
                            }
                        }
                    }
                }
            }

            if (stateActions != null)
            {
                using (GetStateActionsCopy(out var tempActions))
                {
                    if (exceptionMode is ExceptionMode.Throw)
                    {
                        foreach (var (hasState, st, action) in tempActions)
                            action.Invoke(arg1, arg2, arg3, hasState ? st : state);
                    }
                    else
                    {
                        foreach (var (hasState, st, action) in tempActions)
                        {
                            try
                            {
                                action.Invoke(arg1, arg2, arg3, hasState ? st : state);
                            }
                            catch (Exception e)
                            {
                                LogExceptionInCallback(e);
                            }
                        }
                    }
                }
            }
        }

        public void InvokeAndClear(T1 arg1, T2 arg2, T3 arg3, object state = null)
        {
            Invoke(arg1, arg2, arg3, state);
            Clear();
        }
    }
}
