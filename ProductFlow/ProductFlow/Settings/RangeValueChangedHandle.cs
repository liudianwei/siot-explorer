using System;

namespace ProductFlow.Settings;

public delegate void RangeValueChangedHandle<TValue>(RangeValue<TValue> source, TValue oldValue, TValue newValue) where TValue : IComparable;
