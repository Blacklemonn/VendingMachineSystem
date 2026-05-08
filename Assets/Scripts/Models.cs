using System;
using System.Collections.Generic;

namespace VendingMachine
{
    [Serializable]
    public class MachineData
    {
        public string machineid;
        public string status;
        public List<ProductData> products;
    }

    [Serializable]
    public class ProductData
    {
        public string name;
        public string price;
        public string quantity;
    }
}
