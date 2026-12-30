/// <summary>
/// Implements a dual dictionary for fast two dimension lookup.  A.k.a. a BINGO table.
/// </summary>
/// <remarks></remarks>
using System.Collections;
using System.Collections.Generic;

namespace byMarc.NetStandard2.Library
{
  public class DualDictionary<Key1, Key2, Value> : IEnumerable
  {
    private readonly Dictionary<Key1, Dictionary<Key2, Value>> valueDictionary = new Dictionary<Key1, Dictionary<Key2, Value>>();
    private readonly List<Value> valueList = new List<Value>();

    public Value[] Values()
    {
      return valueList.ToArray();
    }

    public int Count
    {
      get
      {
        return valueList.Count;
      }
    }

    public bool Contains(Key1 key1, Key2 key2)
    {
      return TryGetValue(key1, key2, out Value value);
    }

    /// <summary>
    /// Returns the specified point from the dictionary.  If the point isn't found, nothing is returned.
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
    public bool TryGetValue(Key1 key1, Key2 key2, out Value value)
    {
      if (!valueDictionary.TryGetValue(key1, out Dictionary<Key2, Value> secondDimensionDictionary))
      {
        value = default;
        return false;
      }

      if (!secondDimensionDictionary.TryGetValue(key2, out value))
      {
        return false;
      }

      return true;
    }

    public void Clear()
    {
      valueList.Clear();
      valueDictionary.Clear();
    }

    public void Add(Key1 key1, Key2 key2, Value value)
    {
      if (!valueDictionary.TryGetValue(key1, out Dictionary<Key2, Value> secondDimensionDictionary))
      {
        secondDimensionDictionary = new Dictionary<Key2, Value>();
        valueDictionary.Add(key1, secondDimensionDictionary);
      }

      secondDimensionDictionary.Add(key2, value);
      valueList.Add(value);
    }

    public void Remove(Key1 key1, Key2 key2)
    {
      var value = valueDictionary[key1][key2];
      valueDictionary[key1].Remove(key2);
      if (valueDictionary[key1].Count == 0)
      {
        valueDictionary.Remove(key1);
      }

      valueList.Remove(value);
    }

    public Dictionary<Key1, Dictionary<Key2, Value>>.Enumerator GetEnumerator()
    {
      return valueDictionary.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
      return GetEnumerator();
    }
  }
}