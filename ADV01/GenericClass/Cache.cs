using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV01.GenericClass
{
    internal class Cache<TKey,TValue>
    {
        public List<CacheItem<TKey , TValue>> _cashList =new List<CacheItem<TKey , TValue>>();
        public void Add(TKey key, TValue value)
        {
            if(key != null && value != null)
            {
                _cashList.Add(new CacheItem<TKey, TValue>
                {
                    
                    Key = key,
                    Value=value
                });
            } 
        }

        public void Remove(TKey key)
        {
            if(key != null)
            {
                var item = _cashList.FirstOrDefault(x => x.Key.Equals(key));
                if(item != null)
                _cashList.Remove(item);
            }

        }
        public TValue Get(TKey key)
        {
            var item = _cashList.FirstOrDefault(x => x.Key.Equals(key));

            if (item != null)
            {
                    _cashList.Remove(item);
                
            }

            return default(TValue);
        }
        public bool Contains(TKey key)
        {
            var item = _cashList.FirstOrDefault(x => x.Key.Equals(key));

            if (item != null)
                return true;
        else
            return false;
        }
    }

    public class CacheItem<TKey , TValue>{
        public TKey Key { get; set; }
        public TValue Value { get; set; }
    }

}
