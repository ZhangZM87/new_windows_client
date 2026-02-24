using System;
using System.Collections.Generic;
using System.Windows.Input;

namespace PrinterUtility.Listener;

public class KeysListener
{
    private IEnumerator<Key> _keys;

    public event Action Trigger;

    public bool Register(List<Key> keys)
    {
        _keys = keys.GetEnumerator();
        InitKey();
        return true;
    }

    public bool Press(Key key)
    {
        var keysCurrent = _keys.Current;
        if (keysCurrent == key)
        {
            var moveNext = _keys.MoveNext();
            if (moveNext) return true;
            OnTrigger();
            InitKey();
            return true;
        }

        InitKey();
        return false;
    }

    private void InitKey()
    {
        _keys.Reset();
        _keys.MoveNext();
    }

    protected virtual void OnTrigger()
    {
        Trigger?.Invoke();
    }
}