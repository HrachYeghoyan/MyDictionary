using System.Collections;
using System.ComponentModel;

namespace MyDictionary
{
    class MyDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
    {
        private TKey[] keys;
        private TValue[] values;
        public int Count { get; private set; }
        private int capacity;

        public MyDictionary()
        {
            this.capacity = 4;
            this.Count = 0;
            this.keys = new TKey[capacity];
            this.values = new TValue[capacity];
        }

        public TValue this[TKey key]
        {
            get
            {
                for (int i = 0; i < Count; ++i)
                {
                    if (key?.Equals(keys[i]) == true)
                    {
                        return values[i];
                    }
                }
                throw new KeyNotFoundException("Key Not Existed;");
            }
            set
            {
                for (int i = 0; i < Count; ++i)
                {
                    if (key?.Equals(keys[i]) == true)
                    {
                        values[i] = value;
                        return;
                    }
                }
                Add(key, value);
            }

        }

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            for (int i = 0; i < Count; ++i)
            {
                yield return new KeyValuePair<TKey, TValue>(keys[i], values[i]);
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Add(TKey key, TValue value)
        {
            if (keys.Contains(key) == true)
            {
                throw new KeyNotFoundException("The Key does exist");
            }

            int newcapacity;
            TKey[] newkeys;
            TValue[] newvalues;

            if (Count == capacity)
            {
                newcapacity = capacity * 2;
                newkeys = new TKey[newcapacity];
                newvalues = new TValue[newcapacity];
                Array.Copy(keys, 0, newkeys, 0, Count);
                Array.Copy(values, 0, newvalues, 0, Count);
                keys = newkeys;
                values = newvalues;
            }

            keys[Count] = key;
            values[Count] = value;
            Count++;
        }

        public bool TryAdd(TKey key, TValue value)
        {
            if (keys.Contains(key) == true)
            {
                return false;
            }
            Add(key, value);
            return true;
        }
        


    }
    
}   
