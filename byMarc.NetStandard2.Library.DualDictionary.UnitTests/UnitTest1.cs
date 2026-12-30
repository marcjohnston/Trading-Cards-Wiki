using Microsoft.VisualStudio.TestTools.UnitTesting;
using byMarc.NetStandard2.Library;
using System;
using System.Linq;

namespace byMarc.NetStandard2.Library.DualDictionary
{
  [TestClass]
  public class UnitTests
  {
    [TestMethod]
    public void AddMethod()
    {
      DualDictionary<int, int, int> dictionary = new DualDictionary<int, int, int>();
      dictionary.Add(1, 2, 3);
      Assert.IsTrue(dictionary.TryGetValue(1, 2, out int three));
      Assert.AreEqual(3, three);
      Assert.IsTrue(dictionary.Contains(1, 2));
      Assert.IsFalse(dictionary.Contains(2, 1));
    }

    [TestMethod]
    public void TryGetValueMethod()
    {
      DualDictionary<int, int, int> dictionary = new DualDictionary<int, int, int>();
      dictionary.Add(1, 2, 3);
      Assert.IsTrue(dictionary.TryGetValue(1, 2, out int three));
      Assert.AreEqual(3, three);
      Assert.IsFalse(dictionary.TryGetValue(1, 1, out int notUsed));
      Assert.AreEqual(default, notUsed);
    }

    [TestMethod]
    public void ContainsMethod()
    {
      DualDictionary<int, int, int> dictionary = new DualDictionary<int, int, int>();
      dictionary.Add(1, 2, 3);
      Assert.IsTrue(dictionary.Contains(1, 2));
      Assert.IsFalse(dictionary.Contains(2, 1));
    }

    [TestMethod]
    public void CountMethod()
    {
      DualDictionary<int, int, int> dictionary = new DualDictionary<int, int, int>();
      Assert.AreEqual(0, dictionary.Count);
      dictionary.Add(1, 2, 3);
      Assert.AreEqual(1, dictionary.Count);
      dictionary.Add(1, 3, 4);
      Assert.AreEqual(2, dictionary.Count);
    }

    [TestMethod]
    public void ClearMethod()
    {
      DualDictionary<int, int, int> dictionary = new DualDictionary<int, int, int>();
      dictionary.Add(1, 2, 3);
      dictionary.Clear();
      Assert.AreEqual(0, dictionary.Count);
    }

    [TestMethod]
    public void RemoveMethod()
    {
      DualDictionary<int, int, int> dictionary = new DualDictionary<int, int, int>();
      dictionary.Add(1, 2, 3);
      dictionary.Add(2, 3, 3);
      dictionary.Remove(1, 2);
      Assert.AreEqual(1, dictionary.Count);
      Assert.IsFalse(dictionary.Contains(1, 2));
      Assert.IsTrue(dictionary.Contains(2, 3));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NoDuplicatesMethod()
    {
      DualDictionary<int, int, int> dictionary = new DualDictionary<int, int, int>();
      dictionary.Add(1, 2, 3);
      dictionary.Add(1, 2, 3);
    }

    [TestMethod]
    public void ValuesMethod()
    {
      DualDictionary<int, int, int> dictionary = new DualDictionary<int, int, int>();
      dictionary.Add(1, 1, 1);
      dictionary.Add(2, 2, 2);
      dictionary.Add(3, 3, 3);
      dictionary.Add(4, 4, 4);
      Assert.IsTrue(dictionary.Values().SequenceEqual(new int[] { 1, 2, 3, 4}));
    }
  }
}
