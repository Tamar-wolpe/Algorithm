using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Screening_test
{
    public class SmartArray
    {
        private struct Entry
        {
            public int Value;
            public int Timestamp;
        }

        private Entry[] data;
        private int globalValue;
        private int globalTimestamp;
        private int timer;

        public SmartArray(int size)
        {
            data = new Entry[size];
            globalTimestamp = -1;
            timer = 0;
        }

        public void Set(int key, int val)
        {
            data[key].Value = val;
            data[key].Timestamp = timer++;
        }

        public void SetAll(int val)
        {
            globalValue = val;
            globalTimestamp = timer++;
        }

        public int Get(int key)
        {
            if (data[key].Timestamp > globalTimestamp)
            {
                return data[key].Value;
            }
            return globalValue;
        }
    }
}